using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using Microsoft.Win32;

// Brauzerni boshqarish vositasi (Playwright MCP). Hammasi dasturning "browser" papkasida turadi:
// Windows'ga hech narsa o'rnatilmaydi, administrator ruxsati va internetdagi "latest" versiya kerak emas.
public static class Browser
{
    public const string Off = "", Clean = "clean", Own = "own";
    const string Npm = "https://registry.npmjs.org/";
    const string V = "1.66.0-alpha-2026-12-10";

    static readonly Item Node = new Item("https://nodejs.org/dist/v26.15.0/win-x64/node.exe", 99895112, "833569f1bb586ea2e7547383f02b5f1fc3fb70fd9204399c40625603c3794588");
    static readonly Item[] Packages =
    {
        new Item(Npm + "playwright-core/-/playwright-core-" + V + ".tgz", 3275941, "fed0d4e44b6381507d35b68212f3de445c8b1a2d764de83337c8a01404e13075"),
        new Item(Npm + "playwright/-/playwright-" + V + ".tgz", 922900, "8d783bbf329087a36d56608bdc9271e0b78ea9816569f88af3cbf145a7153e0c"),
        new Item(Npm + "@playwright/mcp/-/mcp-0.0.87.tgz", 26708, "f5edce9e8ec1bc03bf6450f2923fba1749e4ce9681969a3426a721fcb7fa3033")
    };
    static readonly string[] Folders = { "playwright-core", "playwright", @"@playwright\mcp" };

    static string Root(string dir) { return Path.Combine(dir, "browser"); }
    static string NodeExe(string dir) { return Path.Combine(Root(dir), Node.Name); }
    static string Cli(string dir) { return Path.Combine(Root(dir), @"node_modules\@playwright\mcp\cli.js"); }
    static string Stamp(string dir) { return Path.Combine(Root(dir), "tayyor.txt"); }

    // Belgi faqat o'rnatish oxirigacha yetganda yoziladi, versiya o'zgarsa qayta o'rnatiladi
    public static bool Installed(string dir)
    {
        try { return File.Exists(NodeExe(dir)) && File.Exists(Cli(dir)) && File.ReadAllText(Stamp(dir)) == Packages[2].Sha; }
        catch { return false; }
    }

    public static void Install(string dir, Progress report)
    {
        if (Installed(dir)) return;
        string root = Root(dir), tmp = Path.Combine(root, "yuklash"), mods = Path.Combine(root, "node_modules");
        Directory.CreateDirectory(tmp);
        Downloader.Fetch(Node, NodeExe(dir), report);
        foreach (Item i in Packages) Downloader.Fetch(i, Path.Combine(tmp, i.Name), report);
        report(Lang.T("Brauzer vositasi o'rnatilmoqda"), 0, 0);
        if (Directory.Exists(mods)) Directory.Delete(mods, true);
        for (int i = 0; i < Packages.Length; i++)
        {
            string to = Path.Combine(mods, Folders[i]);
            Directory.CreateDirectory(to);
            string e;
            if (Exec(Path.Combine(Environment.SystemDirectory, "tar.exe"), "-xzf \"" + Path.Combine(tmp, Packages[i].Name) + "\" -C \"" + to + "\" --strip-components=1", out e) != 0)
                throw new Exception(Lang.T("Brauzer vositasini ochib bo'lmadi. ") + e);
        }
        string err;
        if (Exec(NodeExe(dir), "\"" + Cli(dir) + "\" --version", out err) != 0) throw new Exception(Lang.T("Brauzer vositasi ishga tushmadi. ") + err);
        File.WriteAllText(Stamp(dir), Packages[2].Sha);
        try { Directory.Delete(tmp, true); } catch { }
    }

    static int Exec(string exe, string args, out string err)
    {
        ProcessStartInfo i = new ProcessStartInfo(exe, args);
        i.UseShellExecute = false; i.CreateNoWindow = true; i.RedirectStandardError = true;
        using (Process p = Process.Start(i))
        {
            err = p.StandardError.ReadToEnd().Trim();
            p.WaitForExit();
            return p.ExitCode;
        }
    }

    // Chrome bo'lsa Chrome, bo'lmasa Windows'dagi Edge
    static string Find(string exe)
    {
        foreach (RegistryKey r in new[] { Registry.CurrentUser, Registry.LocalMachine })
            try
            {
                using (RegistryKey k = r.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\" + exe))
                {
                    string f = k == null ? null : ((string)k.GetValue("") ?? "").Trim('"');
                    if (!string.IsNullOrEmpty(f) && File.Exists(f)) return f;
                }
            }
            catch { }
        return null;
    }
    static bool HasChrome { get { return Find("chrome.exe") != null; } }
    public static string Name { get { return HasChrome ? "Chrome" : "Edge"; } }

    // Claude Code'ga faqat shu paneldan ochilgan oynada beriladigan sozlama fayli
    public static string WriteConfig(string dir, string mode)
    {
        List<string> a = new List<string> { Cli(dir), "--browser", HasChrome ? "chrome" : "msedge", mode == Own ? "--extension" : "--isolated" };
        Dictionary<string, object> server = new Dictionary<string, object> { { "type", "stdio" }, { "command", NodeExe(dir) }, { "args", a }, { "env", new Dictionary<string, object>() } };
        Dictionary<string, object> all = new Dictionary<string, object> { { "mcpServers", new Dictionary<string, object> { { "playwright", server } } } };
        string f = Path.Combine(Root(dir), "mcp.json");
        File.WriteAllText(f, new JavaScriptSerializer().Serialize(all), new UTF8Encoding(false));
        return f;
    }

    public static void OpenExtensionPage()
    {
        string exe = Find(HasChrome ? "chrome.exe" : "msedge.exe");
        if (exe == null) Process.Start(ExtensionUrl); else Process.Start(exe, ExtensionUrl);
    }
    const string ExtensionUrl = "https://chromewebstore.google.com/detail/playwright-extension/mmlmfjhmonkocbjadbfplnigmagldckm";
}
