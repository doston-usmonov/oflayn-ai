using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;

public class Settings
{
    public int context = 65536;
    public int sleepMinutes = 30;
    public bool thinking = true;
    public string lastFolder = "";
    public bool continueChat = false;
    public string pausedUntil = "";   // "", "manual" yoki ISO vaqt
    public int port = 1234;
    public string modelFile = "";
    public string mmprojFile = "";
    public bool startMenuDone = false;
    public bool trayHintShown = false;
    public string alias = "";            // bo'sh bo'lsa qwen4-35b-a3b
    public string browser = "";          // "", "clean" yoki "own"
    public string lang = "";             // "uz", "en" yoki "ru"; bo'sh bo'lsa o'zbekcha

    public static Settings Load()
    {
        try
        {
            if (File.Exists(Server.SettingsFile))
                return new JavaScriptSerializer().Deserialize<Settings>(File.ReadAllText(Server.SettingsFile, Encoding.UTF8)) ?? new Settings();
        }
        catch { }
        return new Settings();
    }

    public void Save() { SaveTo(Server.SettingsFile); }

    public void SaveTo(string file)
    {
        string tmp = file + ".tmp";
        File.WriteAllText(tmp, new JavaScriptSerializer().Serialize(this), new UTF8Encoding(false));
        if (File.Exists(file)) File.Replace(tmp, file, null);
        else File.Move(tmp, file);
    }
}

public enum St { Unknown, Stopped, Paused, Loading, Ready, Busy, Sleeping, Retrying, PortTaken }

public class Snapshot
{
    public St State = St.Unknown;
    public double Speed;
    public string Vram = "-";
    public string Ram = "-";
}

public static class Server
{
    // Sinov uchun: alohida nomlar bilan ikkinchi nusxani o'rnatish imkonini beradi
    public static readonly string Suffix = Environment.GetEnvironmentVariable("QWEN_TEST_SUFFIX") ?? "";
    public static readonly string TaskName = "Oflayn AI Server" + Suffix, OldTaskName = "Qwen4 Local Server" + Suffix;   // eski nom: 1.5 gacha

    // Hozir mavjud vazifa: yangi nomdagisi bo'lmasa, eski nomdagisi
    static string CurTask { get { return FindTask(TaskName) == null && FindTask(OldTaskName) != null ? OldTaskName : TaskName; } }

    // Eski nomdagi vazifani yangi nomga ko'chiradi. Faqat server to'xtab turganda: ishlab turgan modelni uzmaslik uchun.
    public static void MigrateTask()
    {
        try
        {
            dynamic svc;
            dynamic root = Root(out svc);
            dynamic old;
            try { old = root.GetTask(OldTaskName); } catch { return; }
            if ((int)old.State == 4 || IsAlive()) return;
            root.RegisterTaskDefinition(TaskName, old.Definition, 6, null, null, 3, null);
            root.DeleteTask(OldTaskName, 0);
        }
        catch { }
    }
    public const string ExeName = "OflaynAI.exe", OldExe = "QwenPanel.exe", OldName = "Qwen" + " Boshqaruv";   // eski nom: 1.4 gacha
    public static readonly string PanelTask = "Oflayn AI" + Suffix;

    // Qaysi nomdagi dastur fayli bor (yangi nom ustun)
    public static string PanelExe(string dir)
    {
        string f = Path.Combine(dir, ExeName);
        return File.Exists(f) ? f : Path.Combine(dir, OldExe);
    }

    // Eski nomdagi fayl, yorliqlar va avtomatik yonish vazifasini yangi nomga o'tkazadi. Faqat yangi nomli dasturdan chaqiriladi.
    public static void Migrate()
    {
        if (!string.Equals(Path.GetFileName(Application.ExecutablePath), ExeName, StringComparison.OrdinalIgnoreCase)) return;
        MigrateTask();
        try { File.Delete(Path.Combine(Dir, OldExe)); } catch { }
        foreach (Environment.SpecialFolder f in new[] { Environment.SpecialFolder.DesktopDirectory, Environment.SpecialFolder.Programs })
            try
            {
                string old = Path.Combine(Environment.GetFolderPath(f), OldName + Suffix + ".lnk");
                if (!File.Exists(old)) continue;
                File.Delete(old);
                dynamic sh = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
                dynamic l = sh.CreateShortcut(Path.Combine(Environment.GetFolderPath(f), "Oflayn AI" + Suffix + ".lnk"));
                l.TargetPath = Application.ExecutablePath; l.WorkingDirectory = Dir; l.Save();
            }
            catch { }
        try
        {
            if (FindTask(OldName + Suffix) == null) return;
            dynamic svc;
            Root(out svc).DeleteTask(OldName + Suffix, 0);
            SetPanelAutostart(true);
        }
        catch { }
    }
    public static string Alias(Settings s) { return string.IsNullOrEmpty(s.alias) ? "qwen4-35b-a3b" : s.alias; }
    public static readonly string Dir = Path.GetDirectoryName(Application.ExecutablePath);
    public static readonly string Exe = Path.Combine(Dir, "llama-server.exe");
    public static readonly string LogFile = Path.Combine(Dir, "server.log");
    public static readonly string SettingsFile = Path.Combine(Dir, "settings.json");

    public static readonly int Port = Settings.Load().port;
    public static readonly string Url = "http://127.0.0.1:" + Port;

    // ---- jarayonlar: faqat shu papkadagi llama-server ----
    static List<Process> Processes()
    {
        List<Process> r = new List<Process>();
        foreach (Process p in Process.GetProcessesByName("llama-server"))
        {
            bool mine = false;
            try { mine = string.Equals(p.MainModule.FileName, Exe, StringComparison.OrdinalIgnoreCase); } catch { }
            if (mine) r.Add(p); else p.Dispose();
        }
        return r;
    }

    static bool IsAlive()
    {
        List<Process> l = Processes();
        foreach (Process p in l) p.Dispose();
        return l.Count > 0;
    }

    // ---- Windows vazifalari ----
    static dynamic Root(out dynamic svc)
    {
        svc = Activator.CreateInstance(Type.GetTypeFromProgID("Schedule.Service"));
        svc.Connect();
        return svc.GetFolder("\\");
    }

    static dynamic FindTask(string name)
    {
        dynamic svc;
        dynamic root = Root(out svc);
        try { return root.GetTask(name); } catch { return null; }
    }

    static bool TaskRunning()
    {
        dynamic t = FindTask(CurTask);
        return t != null && (int)t.State == 4;
    }

    public static void Start()
    {
        MigrateTask();
        dynamic t = FindTask(CurTask);
        if (t == null) throw new Exception(string.Format(Lang.T("\"{0}\" vazifasi Windows'da topilmadi."), CurTask));
        if ((int)t.State != 4) t.Run(null);
    }

    // Avval qayta yoqib turuvchi vazifa, keyin serverning o'zi to'xtatiladi.
    public static void Stop()
    {
        for (int i = 0; i < 20; i++)
        {
            dynamic t = FindTask(CurTask);
            bool running = t != null && (int)t.State == 4;
            if (running) t.Stop(0);
            List<Process> l = Processes();
            foreach (Process p in l)
            {
                try { p.Kill(); p.WaitForExit(5000); } catch { }
                p.Dispose();
            }
            if (!running && l.Count == 0) return;
            Thread.Sleep(400);
        }
        throw new Exception(Lang.T("Server to'xtamadi. Kompyuterni qayta yoqib ko'ring."));
    }

    public static bool GetServerAutostart()
    {
        dynamic t = FindTask(CurTask);
        if (t == null) return false;
        foreach (dynamic tr in t.Definition.Triggers) if ((bool)tr.Enabled) return true;
        return false;
    }

    public static void SetServerAutostart(bool on)
    {
        dynamic svc;
        dynamic root = Root(out svc);
        dynamic def = root.GetTask(CurTask).Definition;
        foreach (dynamic tr in def.Triggers) tr.Enabled = on;
        root.RegisterTaskDefinition(CurTask, def, 4, null, null, 3, null);
    }

    static string Me { get { return Environment.UserDomainName + "\\" + Environment.UserName; } }

    // conhost --headless: terminal oynasi umuman ochilmaydi (Windows Terminal "Hidden"ni hisobga olmaydi)
    static void SetAction(dynamic a, string dir)
    {
        a.Path = Path.Combine(Environment.SystemDirectory, "conhost.exe");
        a.Arguments = "--headless powershell.exe -NoProfile -ExecutionPolicy Bypass -File \"" + Path.Combine(dir, "start-server.ps1") + "\"";
    }

    // Eski versiya yaratgan vazifani oynasiz usulga o'tkazadi, keyingi yoqishdan kuchga kiradi
    public static void UpgradeTask()
    {
        try
        {
            dynamic svc;
            dynamic root = Root(out svc);
            dynamic def = root.GetTask(CurTask).Definition;
            bool changed = false;
            foreach (dynamic a in def.Actions)
                if (!((string)a.Path).EndsWith("conhost.exe", StringComparison.OrdinalIgnoreCase)) { SetAction(a, Dir); changed = true; }
            if (changed) root.RegisterTaskDefinition(CurTask, def, 4, null, null, 3, null);
        }
        catch { }
    }

    public static void CreateServerTask(string dir)
    {
        dynamic svc;
        dynamic root = Root(out svc);
        dynamic def = svc.NewTask(0);
        dynamic tr = def.Triggers.Create(9);
        tr.UserId = Me;
        dynamic a = def.Actions.Create(0);
        SetAction(a, dir);
        def.Settings.DisallowStartIfOnBatteries = false;
        def.Settings.StopIfGoingOnBatteries = false;
        def.Settings.ExecutionTimeLimit = "PT0S";
        root.RegisterTaskDefinition(TaskName, def, 6, null, null, 3, null);
    }

    public static void WriteRunner(string dir)
    {
        using (Stream s = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("runner"))
        using (FileStream f = File.Create(Path.Combine(dir, "start-server.ps1"))) s.CopyTo(f);
    }

    // Avval o'rnatilgan bo'lsa, papkasini qaytaradi
    public static string InstalledDir()
    {
        try
        {
            dynamic t = FindTask(CurTask);
            if (t == null) return null;
            foreach (dynamic a in t.Definition.Actions)
            {
                string[] q = ((string)a.Arguments).Split('"');
                if (q.Length < 2) continue;
                string d = Path.GetDirectoryName(q[1]);
                if (File.Exists(PanelExe(d)) && File.Exists(Path.Combine(d, "llama-server.exe"))) return d;
            }
        }
        catch { }
        return null;
    }

    public static string FindClaude()
    {
        string path = Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.Machine) + ";" + Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.User);
        foreach (string p in path.Split(';'))
            foreach (string n in new[] { "claude.exe", "claude.cmd" })
                try { string f = Path.Combine(p.Trim().Trim('"'), n); if (p.Trim() != "" && File.Exists(f)) return f; } catch { }
        return null;
    }

    public static bool GetPanelAutostart() { return FindTask(PanelTask) != null; }

    public static void SetPanelAutostart(bool on)
    {
        dynamic svc;
        dynamic root = Root(out svc);
        if (!on) { root.DeleteTask(PanelTask, 0); return; }
        dynamic def = svc.NewTask(0);
        dynamic tr = def.Triggers.Create(9);
        tr.UserId = Me;
        dynamic a = def.Actions.Create(0);
        a.Path = Application.ExecutablePath;
        a.Arguments = "--tray";
        def.Settings.DisallowStartIfOnBatteries = false;
        def.Settings.StopIfGoingOnBatteries = false;
        def.Settings.ExecutionTimeLimit = "PT0S";
        root.RegisterTaskDefinition(PanelTask, def, 6, null, null, 3, null);
    }

    // ---- holat (bu manzillar modelni uyg'otmaydi) ----
    static string Get(string path, int timeout, out int code)
    {
        code = 0;
        try
        {
            HttpWebRequest q = (HttpWebRequest)WebRequest.Create(Url + path);
            q.Timeout = timeout; q.ReadWriteTimeout = timeout; q.Proxy = null; q.KeepAlive = false;
            using (HttpWebResponse r = (HttpWebResponse)q.GetResponse())
            using (StreamReader s = new StreamReader(r.GetResponseStream()))
            {
                code = (int)r.StatusCode;
                return s.ReadToEnd();
            }
        }
        catch (WebException e)
        {
            HttpWebResponse r = e.Response as HttpWebResponse;
            if (r != null) { code = (int)r.StatusCode; r.Close(); }
            return null;
        }
        catch { return null; }
    }

    static bool PortOpen()
    {
        try
        {
            using (TcpClient c = new TcpClient())
            {
                IAsyncResult a = c.BeginConnect("127.0.0.1", Port, null, null);
                if (!a.AsyncWaitHandle.WaitOne(500)) return false;
                c.EndConnect(a);
                return true;
            }
        }
        catch { return false; }
    }

    static double Metric(string text, string name)
    {
        foreach (string line in text.Split('\n'))
        {
            double v;
            if (line.StartsWith(name + " ") && double.TryParse(line.Substring(name.Length + 1).Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v)) return v;
        }
        return 0;
    }

    static double lastSpeed;

    public static Snapshot Read(bool paused, bool details)
    {
        Snapshot s = new Snapshot();
        if (!IsAlive())
        {
            lastSpeed = 0;
            if (PortOpen()) s.State = St.PortTaken;
            else if (TaskRunning()) s.State = St.Retrying;
            else s.State = paused ? St.Paused : St.Stopped;
        }
        else
        {
            int code;
            Get("/health", 3000, out code);
            if (code == 503) s.State = St.Loading;
            else if (code != 200) s.State = PortOpen() ? St.Busy : St.Loading;
            else
            {
                string props = Get("/props", 3000, out code);
                if (props != null && props.Replace(" ", "").Contains("\"is_sleeping\":true")) s.State = St.Sleeping;
                else
                {
                    string m = Get("/metrics", 3000, out code);
                    if (m == null) s.State = code == 0 ? St.Busy : St.Ready;
                    else
                    {
                        s.State = Metric(m, "llamacpp:requests_processing") > 0 ? St.Busy : St.Ready;
                        double v = Metric(m, "llamacpp:predicted_tokens_seconds");
                        if (v > 0) lastSpeed = v;
                    }
                }
            }
        }
        s.Speed = lastSpeed;
        if (details) { s.Vram = ReadVram(); s.Ram = ReadRam(); }
        return s;
    }

    static string ReadVram()
    {
        try
        {
            ProcessStartInfo i = new ProcessStartInfo("nvidia-smi", "--query-gpu=memory.used,memory.total --format=csv,noheader,nounits");
            i.UseShellExecute = false; i.CreateNoWindow = true; i.RedirectStandardOutput = true;
            using (Process p = Process.Start(i))
            {
                string[] a = (p.StandardOutput.ReadLine() ?? "").Split(',');
                p.WaitForExit(3000);
                double u = double.Parse(a[0].Trim(), CultureInfo.InvariantCulture) / 1024;
                double t = double.Parse(a[1].Trim(), CultureInfo.InvariantCulture) / 1024;
                return u.ToString("0.0") + " / " + t.ToString("0") + " GB";
            }
        }
        catch { return "-"; }
    }

    [StructLayout(LayoutKind.Sequential)]
    class MemStatus
    {
        public uint len = 64;
        public uint load;
        public ulong total, avail, totalPage, availPage, totalVirtual, availVirtual, availExtended;
    }
    [DllImport("kernel32.dll")]
    static extern bool GlobalMemoryStatusEx([In, Out] MemStatus m);

    public static double TotalRamGb()
    {
        MemStatus m = new MemStatus();
        return GlobalMemoryStatusEx(m) ? m.total / (1024.0 * 1024 * 1024) : 0;
    }

    static string ReadRam()
    {
        MemStatus m = new MemStatus();
        if (!GlobalMemoryStatusEx(m)) return "-";
        double g = 1024.0 * 1024 * 1024;
        return (m.avail / g).ToString("0.0") + " / " + (m.total / g).ToString("0") + " GB";
    }

    // ---- Claude Code: sozlama faqat ochiladigan oynaga beriladi ----
    // Faqat asosiy vositalar: hammasi berilsa, har so'rov 32 ming token oladi, shundayi esa brauzer bilan 13 ming atrofida
    const string Tools = "Bash,PowerShell,Read,Edit,Write,Glob,Grep,WebFetch,AskUserQuestion,EnterPlanMode,ExitPlanMode";

    public static string ClaudeCommand(string model, bool cont, string mcpFile)
    {
        return "claude --model " + model + (cont ? " --continue" : "") + " --tools '" + Tools + "'" + (mcpFile == null ? "" : " --mcp-config '" + mcpFile.Replace("'", "''") + "'");
    }

    public static void OpenClaude(string model, string folder, bool cont, int context, string mcpFile)
    {
        ProcessStartInfo i = new ProcessStartInfo("powershell.exe", "-NoExit -Command \"" + ClaudeCommand(model, cont, mcpFile) + "\"");
        i.UseShellExecute = false;
        i.WorkingDirectory = folder;
        List<string> drop = new List<string>();
        foreach (string k in i.EnvironmentVariables.Keys)
            if (k.StartsWith("claude", StringComparison.OrdinalIgnoreCase) || k.StartsWith("anthropic", StringComparison.OrdinalIgnoreCase)) drop.Add(k);
        foreach (string k in drop) i.EnvironmentVariables.Remove(k);
        i.EnvironmentVariables["ANTHROPIC_BASE_URL"] = "http://localhost:" + Port;
        i.EnvironmentVariables["ANTHROPIC_AUTH_TOKEN"] = "local";
        i.EnvironmentVariables["CLAUDE_CODE_ATTRIBUTION_HEADER"] = "0";
        i.EnvironmentVariables["ENABLE_TOOL_SEARCH"] = "false";     // llama.cpp "tool_reference" blokini tushunmaydi, 500 xato beradi
        i.EnvironmentVariables["CLAUDE_CODE_MAX_CONTEXT_TOKENS"] = context.ToString();
        i.EnvironmentVariables["PATH"] = Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.Machine) + ";" + Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.User);
        Process.Start(i).Dispose();
    }
}
