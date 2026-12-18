using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

// Yuklanadigan fayl: manzil, hajm va SHA-256 oldindan qotirilgan, boshqa narsa o'rnatilmaydi.
public class Item
{
    public string Url, Name, Sha;
    public long Size;
    public Item(string url, long size, string sha) { Url = url; Size = size; Sha = sha; Name = url.Substring(url.LastIndexOf('/') + 1); }
}

public class Variant
{
    public string Title, Note;
    public double Need;      // kerakli bo'sh xotira (RAM + videokarta), GB, taxminiy
    public int Context;
    public Item[] Files;     // birinchisi serverga beriladi
    public Item Mm;          // rasm ko'rish qismi
    public string Alias;     // serverdagi nomi
    public long Total { get { return Bytes + Mm.Size; } }
    public long Bytes { get { long n = 0; foreach (Item i in Files) n += i.Size; return n; } }
}

public static class Catalog
{
    const string Gh = "https://github.com/ggml-org/llama.cpp/releases/download/b13368/";
    const string Lm = "https://huggingface.co/lmstudio-community/Qwen4-35B-A3B-GGUF/resolve/bfb8d610311d828f233e15a756c7e99210ec1bf2/";
    const string Un = "https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/resolve/3260a77d6f04ad2a5b227b1915b6a1d148140fad/";
    const string Shard2 = "419b93856e79a6f2338160d98d3b6b75042c57786af92c3010405b7b808dc4b4";

    public static readonly Item Mmproj = new Item(Lm + "mmproj-Qwen4-35B-A3B-BF16.gguf", 902821984, "af28c20c2a8a0f2f1779f0bef109178724cac9c6c257e17d2e178c217c55e26a");

    const string Hf = "https://huggingface.co/lmstudio-community/";
    const string Q = "qwen4-35b-a3b";

    static Variant Gemma(string size, string title, string note, double need, string rev, long bytes, string sha, long mmBytes, string mmSha)
    {
        string b = Hf + "gemma-4-" + size + "-it-GGUF/resolve/" + rev + "/";
        return new Variant { Title = title, Note = note, Need = need, Context = 32768, Alias = "gemma-4-" + size.ToLowerInvariant(),
            Files = new[] { new Item(b + "gemma-4-" + size + "-it-Q4_K_M.gguf", bytes, sha) }, Mm = new Item(b + "mmproj-gemma-4-" + size + "-it-BF16.gguf", mmBytes, mmSha) };
    }

    public static readonly Variant[] Models =
    {
        new Variant { Title = "Qwen4 35B - Q4, 36 GB", Note = Lang.T("Eng yaxshi javob sifati"), Need = 25, Context = 65536, Alias = Q, Mm = Mmproj, Files = new[] {
            new Item(Lm + "Qwen4-35B-A3B-Q4_K_M.gguf", 36078191840, "f471cd0986419792f35f7f8459f710490375c91eec7960a3a72bbde8fd50b88b") } },
        new Variant { Title = "Qwen4 35B - Q3, 29 GB", Note = Lang.T("Sifati biroz pastroq, xotira kamroq kerak"), Need = 19, Context = 32768, Alias = Q, Mm = Mmproj, Files = new[] {
            new Item(Un + "UD-IQ3_XXS/Qwen4-35B-A3B-UD-IQ3_XXS-00001-of-00002.gguf", 17214963808, "baf836c679dd4613b4a91948a70e9aa7ca7ce4f5195083f9e46b60b6c0cd9f30"),
            new Item(Un + "UD-IQ3_XXS/Qwen4-35B-A3B-UD-IQ3_XXS-00002-of-00002.gguf", 11520258240, Shard2) } },
        new Variant { Title = "Qwen4 35B - Q2, 23 GB", Note = Lang.T("Kuchsizroq kompyuterlar uchun, xatosi ko'proq"), Need = 14, Context = 32768, Alias = Q, Mm = Mmproj, Files = new[] {
            new Item(Un + "UD-IQ2_XXS/Qwen4-35B-A3B-UD-IQ2_XXS-00001-of-00002.gguf", 11876524128, "a3279790ac5ed52479275f9d7877f473f98261620541184d51a46d4414e2cc3b"),
            new Item(Un + "UD-IQ2_XXS/Qwen4-35B-A3B-UD-IQ2_XXS-00002-of-00002.gguf", 11520258240, Shard2) } },
        Gemma("31B", "Gemma 4 31B - Q4, 20 GB", Lang.T("Google modeli, eng kattasi"), 22, "67a72ce462184ca84e9531dfe657ee73b4ecc89d",
            18687063904, "8f3479643461601703f717931e399cc440dbd5ada598c025d6296c8165d94be9", 1200725984, "5e32614a9cdeaf6e30c2f316f0ded1b8edfad1aed1150611fd0b7e0ce36d56af"),
        Gemma("26B-A4B", "Gemma 4 26B-A4B - Q4, 18 GB", Lang.T("Google modeli, tez ishlaydigan turi"), 20, "f6e6747823b2912661935db7e0009287c4838073",
            16796017248, "e19514d9541344001cb7c8eaf88704b8bf2e5d8f4e9aac12402eed360cffdfc4", 1194827744, "85f81a6a844d2f63c0fa64fa0899758429df791adb3886cdf09974d7429d0a3e"),
        Gemma("12B", "Gemma 4 12B - Q4, 7.6 GB", Lang.T("Google modeli, o'rtacha kompyuterlar uchun"), 10, "40b870babe39398ce917bbf4b4ff9b5a1f12710e",
            7381382944, "95d83ba36642b1f385fb906b5962a71763361be3bac930a709945f72d97473f8", 175115296, "7fd884a5f7d9ee60f6b88e5b51287151e547454b2b60a4a6270bb5434310ad0e"),
        Gemma("E4B", "Gemma 4 E4B - Q4, 6.3 GB", Lang.T("Google modeli, eng yengili"), 7, "99210a71094c6aa8559f764e0cadedd7d89de94d",
            5335291936, "0ffb122c8b6921f13cbc34186e052524d0b5803b17f4867b7197a561400b3770", 991551840, "bdfc4935857658dfdc8d1adebfa3897c2fec8b3323410f4f73ade36d6efa02be")
    };

    // Fayl bu kompyuterda bormi: dastur papkasida (tekshirilgan) yoki LM Studio yuklagan joyda
    public static string Locate(Item i, string dir)
    {
        string f = Path.Combine(dir, "models", i.Name);
        if (File.Exists(f) && File.Exists(f + ".ok") && new FileInfo(f).Length == i.Size) return f;
        f = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), @".lmstudio\models\lmstudio-community\Qwen4-35B-A3B-GGUF", i.Name);
        return File.Exists(f) && new FileInfo(f).Length == i.Size ? f : null;
    }

    public static List<Item> All(Variant v) { List<Item> l = new List<Item>(v.Files); l.Add(v.Mm); return l; }

    public static bool Have(Variant v, string dir)
    {
        foreach (Item i in All(v)) if (Locate(i, dir) == null) return false;
        return true;
    }

    public static long Missing(Variant v, string dir)
    {
        long n = 0;
        foreach (Item i in All(v))
        {
            if (Locate(i, dir) != null) continue;
            string p = Path.Combine(dir, "models", i.Name + ".part");
            n += Math.Max(0, i.Size - (File.Exists(p) ? new FileInfo(p).Length : 0));
        }
        return n;
    }

    // Hozir ishlatilayotgan model katalogdagi qaysi biri (eski o'rnatishda bo'sh: birinchisi)
    public static int IndexOf(string modelFile)
    {
        if (string.IsNullOrEmpty(modelFile)) return 0;
        for (int i = 0; i < Models.Length; i++)
            if (string.Equals(Models[i].Files[0].Name, Path.GetFileName(modelFile), StringComparison.OrdinalIgnoreCase)) return i;
        return -1;
    }

    public static Item[] Engine(string kind)
    {
        if (kind == "cuda13") return new[] {
            new Item(Gh + "cudart-llama-bin-win-cuda-13.5-x64.zip", 426314199, "c2bf4cc202bfbaaa7a0b75f5082457c3811326947bb216059b72839d844e9cba"),
            new Item(Gh + "llama-b13368-bin-win-cuda-13.5-x64.zip", 229711961, "587ec596e095bfdfa796197e47a8cd7116e580bf654d853f46fa5dd6e4efe70e") };
        if (kind == "cuda12") return new[] {
            new Item(Gh + "cudart-llama-bin-win-cuda-12.4-x64.zip", 391443627, "8c79a9b226de4b3cacfd1f83d24f962d0773be79f1e7b75c6af4ded7e32ae1d6"),
            new Item(Gh + "llama-b13368-bin-win-cuda-12.4-x64.zip", 389543210, "3295675782a69300436556f588fc56c3bd09200c6c9a259aca1114c0bcd56654") };
        if (kind == "vulkan") return new[] {
            new Item(Gh + "llama-b13368-bin-win-vulkan-x64.zip", 30696248, "77549767d85ad0fa04d8c5823394baad7b24ee032e2f444b065c65d51e125a07") };
        return new[] {
            new Item(Gh + "llama-b13368-bin-win-cpu-x64.zip", 27446602, "6ddc1b22f4d41c191097cb1474e6ccc64d76f006c2b178cb04c61e64cddc103f") };
    }
}

public class Hardware
{
    public string Gpu = Lang.T("topilmadi (protsessorda ishlaydi)"), Engine = "cpu";
    public double Vram, Ram;
    public bool X64 = true;

    // Modelga qolishi mumkin bo'lgan xotira: Windows va boshqa dasturlarga 7 GB, videokartada 1.5 GB qoldiriladi.
    public double Usable { get { return Math.Max(0, Ram - 7) + Math.Max(0, Vram - 1.5); } }

    public static Hardware Detect()
    {
        Hardware h = new Hardware();
        h.X64 = (Environment.GetEnvironmentVariable("PROCESSOR_ARCHITECTURE", EnvironmentVariableTarget.Machine) ?? "").ToUpperInvariant() == "AMD64";
        h.Ram = Server.TotalRamGb();
        try
        {
            ProcessStartInfo i = new ProcessStartInfo("nvidia-smi", "--query-gpu=name,memory.total,driver_version,compute_cap --format=csv,noheader,nounits");
            i.UseShellExecute = false; i.CreateNoWindow = true; i.RedirectStandardOutput = true;
            using (Process p = Process.Start(i))
            {
                string[] a = (p.StandardOutput.ReadLine() ?? "").Split(',');
                p.WaitForExit(5000);
                if (a.Length >= 4)
                {
                    h.Gpu = a[0].Trim();
                    h.Vram = Num(a[1]) / 1024;
                    double driver = Num(a[2].Trim().Split('.')[0]), cap = Num(a[3]);
                    h.Engine = Pick(driver, cap);
                    return h;
                }
            }
        }
        catch { }
        try
        {
            using (RegistryKey k = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}"))
                foreach (string n in k.GetSubKeyNames())
                {
                    if (n.Length != 4) continue;
                    using (RegistryKey g = k.OpenSubKey(n))
                    {
                        object m = g.GetValue("HardwareInformation.qwMemorySize");
                        if (m == null) continue;
                        double gb = Convert.ToInt64(m) / 1073741824.0;
                        if (gb < 3.5 || gb <= h.Vram) continue;       // ichki (integratsiyalangan) videokartalar hisobga olinmaydi
                        h.Vram = gb; h.Gpu = (g.GetValue("DriverDesc") ?? Lang.T("Videokarta")).ToString(); h.Engine = "vulkan";
                    }
                }
        }
        catch { }
        return h;
    }

    public static string Pick(double driver, double cap)
    {
        if (driver >= 580 && cap >= 7.5) return "cuda13";
        if (driver >= 552 && cap >= 5.0) return "cuda12";
        return "vulkan";
    }
    static double Num(string s) { double v; double.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v); return v; }
}

public delegate void Progress(string what, long done, long total);

public static class Downloader
{
    public static volatile bool Cancel;

    static void Check() { if (Cancel) throw new OperationCanceledException(); }

    public static bool HashOk(string file, string sha, string label, Progress report)
    {
        using (SHA256 h = SHA256.Create())
        using (FileStream f = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 20, FileOptions.SequentialScan))
        {
            byte[] buf = new byte[4 << 20];
            long done = 0; int n;
            while ((n = f.Read(buf, 0, buf.Length)) > 0)
            {
                Check();
                h.TransformBlock(buf, 0, n, null, 0);
                done += n;
                report(label, done, f.Length);
            }
            h.TransformFinalBlock(buf, 0, 0);
            return BitConverter.ToString(h.Hash).Replace("-", "").Equals(sha, StringComparison.OrdinalIgnoreCase);
        }
    }

    // Uzilsa davom ettiradi, oxirida xeshni tekshiradi. Tekshirilgan faylga ".ok" belgisi qo'yiladi.
    public static void Fetch(Item it, string dest, Progress report)
    {
        if (File.Exists(dest) && File.Exists(dest + ".ok") && new FileInfo(dest).Length == it.Size) return;
        string part = dest + ".part";
        if (File.Exists(dest) && !File.Exists(part)) File.Move(dest, part);
        int fails = 0;
        while (true)
        {
            Check();
            long have = File.Exists(part) ? new FileInfo(part).Length : 0;
            if (have == it.Size) break;
            if (have > it.Size) { File.Delete(part); have = 0; }
            long before = have;
            try
            {
                HttpWebRequest q = (HttpWebRequest)WebRequest.Create(it.Url);
                q.UserAgent = "OflaynAI"; q.Timeout = 30000; q.ReadWriteTimeout = 60000;
                if (have > 0) q.AddRange(have);
                using (HttpWebResponse r = (HttpWebResponse)q.GetResponse())
                using (Stream s = r.GetResponseStream())
                using (FileStream f = new FileStream(part, r.StatusCode == HttpStatusCode.PartialContent ? FileMode.Append : FileMode.Create, FileAccess.Write))
                {
                    if (r.StatusCode != HttpStatusCode.PartialContent) have = 0;
                    byte[] buf = new byte[1 << 18]; int n;
                    while ((n = s.Read(buf, 0, buf.Length)) > 0)
                    {
                        f.Write(buf, 0, n);
                        have += n;
                        report(Lang.T("Yuklanmoqda: ") + it.Name, have, it.Size);
                        if (Cancel) break;
                    }
                }
            }
            catch (WebException e)
            {
                HttpWebResponse r = e.Response as HttpWebResponse;
                int code = r == null ? 0 : (int)r.StatusCode;
                if (code >= 400 && code < 500 && code != 408 && code != 429) throw new Exception(string.Format(Lang.T("Server faylni bermadi ({0}): {1}"), code, it.Name));
            }
            catch (IOException e)
            {
                if ((e.HResult & 0xFFFF) == 112 || (e.HResult & 0xFFFF) == 39) throw new Exception(Lang.T("Diskda joy tugadi."));
            }
            Check();
            long now = File.Exists(part) ? new FileInfo(part).Length : 0;
            if (now == it.Size) continue;
            fails = now > before ? 1 : fails + 1;
            if (fails > 40) throw new Exception(Lang.T("Internetga ulanib bo'lmadi. Aloqani tekshirib, \"Davom ettirish\"ni bosing."));
            report(Lang.T("Aloqa uzildi, qayta ulanmoqda"), now, it.Size);
            for (int i = 0; i < Math.Min(30, 2 * fails) * 5; i++) { Check(); Thread.Sleep(200); }
        }
        if (!HashOk(part, it.Sha, Lang.T("Tekshirilmoqda: ") + it.Name, report))
        {
            File.Delete(part);
            throw new Exception(string.Format(Lang.T("Fayl buzilib tushdi va o'chirildi: {0}. Qayta urinib ko'ring."), it.Name));
        }
        if (File.Exists(dest)) File.Delete(dest);
        File.Move(part, dest);
        File.WriteAllText(dest + ".ok", it.Sha);
    }
}

public class SetupForm : DarkForm
{
    readonly Hardware hw = Hardware.Detect();
    readonly Label lNote, lDir, lSpace, lStep, lEta;
    readonly ComboBox cModel;
    readonly CheckBox kStrata;
    readonly Panel bar;
    readonly FlatBtn bGo, bDir;
    readonly string exeDir = Path.GetDirectoryName(Application.ExecutablePath);
    string dir;
    double part;
    bool working, withStrata;
    int lastUi;
    // tezlikni hisoblash
    string rateKey = ""; long rateBytes; DateTime rateTime; double rate;

    static string RegPath { get { return @"Software\QwenBoshqaruv" + Server.Suffix; } }

    public SetupForm()
    {
        SuspendLayout();
        Text = Lang.T("Oflayn AI - o'rnatish");
        ClientSize = new Size(480, 534);

        Panel a = Card(16, 122);
        L(a, Lang.T("Lokal modelni o'rnatish"), 18, 12, 306, 30, 14f, Ui.Text, true);
        ComboBox cLang = C(a, 330, 12, 100, Lang.T("Til"), Lang.Names);
        cLang.SelectedIndex = Lang.Index;
        cLang.SelectedIndexChanged += delegate
        {
            if (cLang.SelectedIndex == Lang.Index) return;
            if (working) { cLang.SelectedIndex = Lang.Index; return; }
            Program.Relaunch(Lang.Codes[cLang.SelectedIndex]);   // oyna tanlangan tilda qayta ochiladi
            Close();
        };
        L(a, Lang.T("Server va modelni shu kompyuterga yuklaydi va ulaydi"), 19, 42, 410, 20, 9f, Ui.Muted, false);
        L(a, Lang.T("Videokarta:  ") + hw.Gpu + (hw.Vram > 0 ? ", " + hw.Vram.ToString("0") + " GB" : ""), 18, 70, 412, 20, 9.5f, Ui.Text, false);
        L(a, Lang.T("RAM:  ") + hw.Ram.ToString("0") + " GB", 18, 92, 412, 20, 9.5f, Ui.Text, false);

        Panel b = Card(150, 200);
        L(b, Lang.T("Model"), 18, 14, 80, 22, 9.5f, Ui.Text, false);
        int best = -1;
        List<string> names = new List<string>();
        for (int i = 0; i < Catalog.Models.Length; i++)
        {
            if (best < 0 && hw.Usable >= Catalog.Models[i].Need) best = i;
            names.Add(Catalog.Models[i].Title + (best == i ? Lang.T(" (tavsiya)") : ""));
        }
        cModel = C(b, 110, 10, 320, Lang.T("Model"), names.ToArray());
        lNote = L(b, "", 110, 42, 320, 20, 9f, Ui.Muted, false);
        L(b, Lang.T("Papka"), 18, 78, 80, 22, 9.5f, Ui.Text, false);
        lDir = L(b, "", 110, 78, 224, 20, 9.5f, Ui.Text, false);
        bDir = B(b, Lang.T("Tanlash"), 350, 73, 80, 28, Ui.Btn, PickDir);
        lSpace = L(b, "", 110, 104, 320, 20, 9f, Ui.Muted, false);
        L(b, Lang.T("Yuklashni istalgan payt to'xtatib, keyin davom ettirsa bo'ladi"), 18, 140, 412, 20, 9f, Ui.Muted, false);

        kStrata = K(b, Lang.T("Strata dasturini ham o'rnatish (105 MB, alohida dastur)"), 18, 166, 412);

        Panel p = Card(362, 156);
        lStep = L(p, Lang.T("Tayyor"), 18, 14, 412, 22, 10f, Ui.Text, true);
        bar = new Panel();
        bar.SetBounds(18, 44, 412, 10); bar.BackColor = Ui.Btn;
        bar.Paint += delegate(object o, PaintEventArgs e) { using (SolidBrush s = new SolidBrush(Ui.Green)) e.Graphics.FillRectangle(s, 0, 0, (int)(bar.Width * part), bar.Height); };
        p.Controls.Add(bar);
        lEta = L(p, "", 18, 62, 412, 20, 9f, Ui.Muted, false);
        bGo = B(p, Lang.T("O'rnatish"), 18, 98, 412, 40, Ui.Green, Go);

        Finish();

        dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "OflaynAI" + Server.Suffix);
        int sel = best < 0 ? Catalog.Models.Length - 1 : best;
        try
        {
            using (RegistryKey k = Registry.CurrentUser.OpenSubKey(RegPath))
                if (k != null)
                {
                    dir = (string)k.GetValue("Dir", dir);
                    sel = Math.Max(0, Math.Min(Catalog.Models.Length - 1, (int)k.GetValue("Model", sel)));
                    if (Directory.Exists(dir)) { bGo.Text = Lang.T("Davom ettirish"); lStep.Text = Lang.T("Yuklash yarim qolgan"); }
                }
        }
        catch { }
        cModel.SelectedIndexChanged += delegate { UpdateInfo(); };
        cModel.SelectedIndex = sel;
        if (!hw.X64) { bGo.Enabled = false; lStep.Text = Lang.T("Bu kompyuter protsessori (ARM) qo'llanmaydi"); }
    }

    Variant V { get { return Catalog.Models[cModel.SelectedIndex]; } }

    long Missing()
    {
        long n = 0;
        foreach (Item i in Catalog.Engine(hw.Engine)) n += i.Size * 3;      // arxiv + ochilgani
        List<Item> l = Catalog.All(V);
        if (!Browser.Installed(dir)) n += 130L << 20;
        foreach (Item i in l)
        {
            if (InPlace(i) != null) continue;
            string f = Path.Combine(dir, "models", i.Name);
            long have = File.Exists(f) ? new FileInfo(f).Length : File.Exists(f + ".part") ? new FileInfo(f + ".part").Length : 0;
            n += Math.Max(0, i.Size - have);
        }
        return n;
    }

    long Free() { try { return new DriveInfo(Path.GetPathRoot(dir)).AvailableFreeSpace; } catch { return 0; } }

    void UpdateInfo()
    {
        bool ok = hw.Usable >= V.Need;
        lNote.Text = ok ? V.Note : Lang.T("Xotira kam: juda sekin ishlashi mumkin");
        lNote.ForeColor = ok ? Ui.Muted : Ui.Amber;
        lDir.Text = dir;
        long need = Missing(), free = Free();
        lSpace.Text = string.Format(Lang.T("Kerak: {0}, diskda bo'sh: {1}"), Gb(need), Gb(free));
        lSpace.ForeColor = free > need + (2L << 30) ? Ui.Muted : Ui.Red;
    }
    static string Gb(long n) { return (n / 1073741824.0).ToString("0.0") + " GB"; }

    void PickDir()
    {
        using (FolderBrowserDialog f = new FolderBrowserDialog())
        {
            f.Description = Lang.T("Qaysi papkaga o'rnatilsin? Ichida OflaynAI papkasi yaratiladi.");
            if (f.ShowDialog(this) != DialogResult.OK) return;
            string name = "OflaynAI" + Server.Suffix;
            dir = string.Equals(Path.GetFileName(f.SelectedPath), name, StringComparison.OrdinalIgnoreCase) ? f.SelectedPath : Path.Combine(f.SelectedPath, name);
            UpdateInfo();
        }
    }

    void Go()
    {
        if (working) { Downloader.Cancel = true; bGo.Enabled = false; lStep.Text = Lang.T("To'xtatilmoqda"); return; }
        if (Free() < Missing() + (2L << 30)) { Msg(Lang.T("Diskda joy yetmaydi. Boshqa disk yoki yengilroq modelni tanlang."), MessageBoxIcon.Warning); return; }
        if (hw.Usable < V.Need && MessageBox.Show(this, Lang.T("Bu kompyuter xotirasi tanlangan model uchun kam. U juda sekin ishlashi yoki yonmasligi mumkin.\n\nBaribir o'rnatilsinmi?"),
            Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        Downloader.Cancel = false;
        working = true;
        bGo.Text = Lang.T("To'xtatib turish");
        cModel.Enabled = bDir.Enabled = false;
        Variant v = V;
        int index = cModel.SelectedIndex;
        withStrata = kStrata.Checked;
        kStrata.Enabled = false;
        Thread t = new Thread(delegate()
        {
            Exception err = null;
            try { Install(v, index); } catch (Exception e) { err = e; }
            SetThreadExecutionState(0x80000000);
            BeginInvoke((MethodInvoker)delegate { Done(err); });
        });
        t.IsBackground = true;
        t.Start();
    }

    void Done(Exception err)
    {
        working = false;
        if (err == null)
        {
            ProcessStartInfo i = new ProcessStartInfo(Path.Combine(dir, Server.ExeName));
            i.UseShellExecute = false; i.WorkingDirectory = dir;
            Process.Start(i).Dispose();
            Close();
            return;
        }
        bGo.Text = Lang.T("Davom ettirish");
        bGo.Enabled = cModel.Enabled = bDir.Enabled = kStrata.Enabled = true;
        lEta.Text = "";
        if (err is OperationCanceledException) { lStep.Text = Lang.T("To'xtatib turildi"); lEta.Text = Lang.T("Yuklangan qismi saqlandi"); }
        else { lStep.Text = Lang.T("O'rnatish tugamadi"); Msg(err.Message, MessageBoxIcon.Error); }
        UpdateInfo();
    }

    void Msg(string s, MessageBoxIcon icon) { MessageBox.Show(this, s, Text, MessageBoxButtons.OK, icon); }

    void Step(string what, long done, long total)
    {
        int now = Environment.TickCount;
        if (done < total && done > 0 && now - lastUi < 250) return;
        lastUi = now;
        DateTime t = DateTime.UtcNow;
        if (rateKey != what || done < rateBytes) { rateKey = what; rateBytes = done; rateTime = t; rate = 0; }
        else if ((t - rateTime).TotalSeconds >= 2)
        {
            double r = (done - rateBytes) / (t - rateTime).TotalSeconds;
            rate = rate <= 0 ? r : rate * 0.7 + r * 0.3;
            rateBytes = done; rateTime = t;
        }
        string eta = "";
        if (total > 0)
        {
            eta = Size2(done) + " / " + Size2(total);
            if (rate > 0)
            {
                TimeSpan left = TimeSpan.FromSeconds((total - done) / rate);
                eta += ",  " + (rate / 1048576).ToString("0.0") + Lang.T(" MB/s,  qoldi: ") + (left.TotalHours >= 1 ? string.Format(Lang.T("{0} soat {1} daq"), (int)left.TotalHours, left.Minutes) : left.TotalMinutes >= 1 ? string.Format(Lang.T("{0} daq"), (int)left.TotalMinutes) : Lang.T("1 daqiqadan kam"));
            }
        }
        BeginInvoke((MethodInvoker)delegate
        {
            if (!working || Downloader.Cancel) return;
            lStep.Text = what; lEta.Text = eta;
            part = total > 0 ? (double)done / total : 0;
            bar.Invalidate();
        });
    }
    static string Size2(long n) { return n >= 1L << 30 ? Gb(n) : (n / 1048576.0).ToString("0") + " MB"; }

    [DllImport("kernel32.dll")]
    static extern uint SetThreadExecutionState(uint f);

    // LM Studio yuklagan fayl bo'lsa, nusxa olinmaydi, o'sha joyidan ishlatiladi
    static string InPlace(Item i)
    {
        string f = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), @".lmstudio\models\lmstudio-community\Qwen4-35B-A3B-GGUF", i.Name);
        return File.Exists(f) && new FileInfo(f).Length == i.Size ? f : null;
    }

    // Avval o'rnatuvchi yonidan (masalan, fleshkadan), bo'lmasa internetdan olinadi
    string Obtain(Item i, string folder, bool allowInPlace)
    {
        string f = allowInPlace ? InPlace(i) : null;
        if (f != null && Downloader.HashOk(f, i.Sha, Lang.T("Mavjud model tekshirilmoqda"), Step)) return f;
        string dest = Path.Combine(folder, i.Name);
        foreach (string src in new[] { Path.Combine(exeDir, i.Name), Path.Combine(exeDir, "models", i.Name) })
            if (!File.Exists(dest) && File.Exists(src) && !string.Equals(src, dest, StringComparison.OrdinalIgnoreCase) && new FileInfo(src).Length == i.Size)
                Copy(src, dest + ".part", Lang.T("Nusxalanmoqda: ") + i.Name);
        Downloader.Fetch(i, dest, Step);
        return dest;
    }

    void Copy(string src, string dest, string label)
    {
        using (FileStream a = File.OpenRead(src))
        using (FileStream b = File.Create(dest))
        {
            byte[] buf = new byte[4 << 20]; int n; long done = 0;
            while ((n = a.Read(buf, 0, buf.Length)) > 0)
            {
                if (Downloader.Cancel) throw new OperationCanceledException();
                b.Write(buf, 0, n); done += n;
                Step(label, done, a.Length);
            }
        }
    }

    static void Extract(string zip, string to)
    {
        string root = Path.GetFullPath(to) + Path.DirectorySeparatorChar;
        using (ZipArchive z = ZipFile.OpenRead(zip))
            foreach (ZipArchiveEntry e in z.Entries)
            {
                string f = Path.GetFullPath(Path.Combine(root, e.FullName));
                if (!f.StartsWith(root, StringComparison.OrdinalIgnoreCase)) throw new Exception(Lang.T("Arxivda noto'g'ri yo'l bor."));
                if (e.Name == "") { Directory.CreateDirectory(f); continue; }
                Directory.CreateDirectory(Path.GetDirectoryName(f));
                e.ExtractToFile(f, true);
            }
    }

    static bool HasRuntime()
    {
        string s = Environment.GetFolderPath(Environment.SpecialFolder.System);
        foreach (string n in new[] { "vcruntime140.dll", "vcruntime140_1.dll", "msvcp140.dll" }) if (!File.Exists(Path.Combine(s, n))) return false;
        return true;
    }

    // Microsoft Visual C++ kutubxonasi: imzosi tekshirilib, Microsoft o'rnatuvchisi ochiladi (Windows ruxsat so'raydi)
    void InstallRuntime(string folder)
    {
        Step(Lang.T("Microsoft Visual C++ kutubxonasi o'rnatilmoqda"), 0, 0);
        string f = Path.Combine(folder, "vc_redist.x64.exe");
        using (WebClient w = new WebClient()) w.DownloadFile("https://aka.ms/vs/17/release/vc_redist.x64.exe", f);
        ProcessStartInfo c = new ProcessStartInfo("powershell.exe", "-NoProfile -Command \"$s = Get-AuthenticodeSignature -LiteralPath $env:QWEN_VC; if ($s.Status -eq 'Valid' -and $s.SignerCertificate.Subject -match 'O=Microsoft Corporation') { exit 0 } else { exit 1 }\"");
        c.UseShellExecute = false; c.CreateNoWindow = true; c.EnvironmentVariables["QWEN_VC"] = f;
        using (Process p = Process.Start(c)) { p.WaitForExit(); if (p.ExitCode != 0) throw new Exception(Lang.T("Microsoft kutubxonasi imzosi tasdiqlanmadi.")); }
        using (Process p = Process.Start(f, "/install /passive /norestart")) p.WaitForExit();
        if (!HasRuntime()) throw new Exception(Lang.T("Microsoft Visual C++ kutubxonasi o'rnatilmadi. Windows ruxsat so'raganda \"Ha\"ni bosing."));
    }

    static int FreePort()
    {
        List<int> used = new List<int>();
        foreach (IPEndPoint e in IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners()) used.Add(e.Port);
        for (int p = 1234; p < 1300; p++) if (!used.Contains(p)) return p;
        throw new Exception(Lang.T("Bo'sh port topilmadi."));
    }

    void Install(Variant v, int index)
    {
        SetThreadExecutionState(0x80000001);        // yuklash paytida kompyuter uxlab qolmasin
        string models = Path.Combine(dir, "models"), tmp = Path.Combine(dir, "yuklash");
        Directory.CreateDirectory(models); Directory.CreateDirectory(tmp);
        using (RegistryKey k = Registry.CurrentUser.CreateSubKey(RegPath)) { k.SetValue("Dir", dir); k.SetValue("Model", index); }

        if (!HasRuntime()) InstallRuntime(tmp);
        List<string> zips = new List<string>();
        foreach (Item i in Catalog.Engine(hw.Engine)) zips.Add(Obtain(i, tmp, false));
        string model = null;
        foreach (Item i in v.Files) { string f = Obtain(i, models, true); if (model == null) model = f; }
        string mm = Obtain(v.Mm, models, true);

        Step(Lang.T("Server o'rnatilmoqda"), 0, 0);
        foreach (string z in zips) Extract(z, dir);
        if (!File.Exists(Path.Combine(dir, "llama-server.exe"))) throw new Exception(Lang.T("Arxivdan server chiqmadi."));
        File.Copy(Application.ExecutablePath, Path.Combine(dir, Server.ExeName), true);
        Server.WriteRunner(dir);
        Settings s = new Settings();
        // Brauzer vositasi qo'shimcha: yuklanmasa ham model o'rnatilaveradi, keyin paneldan yoqsa bo'ladi
        try { Browser.Install(dir, Step); s.browser = Browser.Clean; }
        catch (OperationCanceledException) { throw; }
        catch { }
        s.lang = Lang.Code; s.context = v.Context; s.alias = v.Alias; s.modelFile = model; s.mmprojFile = mm; s.port = FreePort();
        s.SaveTo(Path.Combine(dir, "settings.json"));

        Server.CreateServerTask(dir);
        dynamic sh = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        dynamic l = sh.CreateShortcut(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Oflayn AI" + Server.Suffix + ".lnk"));
        l.TargetPath = Path.Combine(dir, Server.ExeName); l.WorkingDirectory = dir; l.Save();
        try { Directory.Delete(tmp, true); } catch { }
        Registry.CurrentUser.DeleteSubKey(RegPath, false);
        // Strata qo'shimcha: yuklanmasa ham asosiy o'rnatish tugagan hisoblanadi, keyin paneldan o'rnatsa bo'ladi
        if (withStrata && Strata.Find() == null)
            try { Strata.Install(Step); }
            catch (OperationCanceledException) { }
            catch { }
        Server.Start();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (working && e.CloseReason == CloseReason.UserClosing)
        {
            if (MessageBox.Show(this, Lang.T("Yuklash to'xtatilsinmi? Yuklangan qismi saqlanadi, keyin davom ettirasiz."), Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) { e.Cancel = true; return; }
            Downloader.Cancel = true;
        }
        base.OnFormClosing(e);
    }
}
