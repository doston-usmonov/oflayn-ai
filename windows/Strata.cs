using System;
using System.Diagnostics;
using System.IO;
using Microsoft.Win32;

// Strata (github.com/Niko1221/Strata): alohida dastur. Rasmiy o'rnatuvchisi yuklanadi, xeshi tekshiriladi
// va ochiladi; qolganini uning o'zi so'raydi. Administrator ruxsati kerak emas.
public static class Strata
{
    static readonly Item Setup = new Item("https://github.com/Niko1221/Strata/releases/download/v0.2.33/Strata-0.2.33-windows-x64-setup.exe",
        104637935, "fcbc6924f6ae786aef53d9fc398abc31dad40c3b3571aeaf46fdf5585ec4db17");

    // O'rnatilgan bo'lsa, dastur fayli
    public static string Find()
    {
        foreach (RegistryKey root in new[] { Registry.CurrentUser, Registry.LocalMachine })
            try
            {
                using (RegistryKey u = root.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall"))
                    foreach (string n in u.GetSubKeyNames())
                        using (RegistryKey k = u.OpenSubKey(n))
                        {
                            if (!string.Equals((k.GetValue("DisplayName") ?? "").ToString(), "Strata", StringComparison.OrdinalIgnoreCase)) continue;
                            string dir = (k.GetValue("InstallLocation") ?? "").ToString().Trim('"');
                            string icon = (k.GetValue("DisplayIcon") ?? "").ToString().Split(',')[0].Trim('"');
                            foreach (string f in new[] { dir == "" ? "" : Path.Combine(dir, "Strata.exe"), icon })
                                if (f.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && File.Exists(f)) return f;
                        }
            }
            catch { }
        return null;
    }

    public static void Open(string exe)
    {
        ProcessStartInfo i = new ProcessStartInfo(exe);
        i.UseShellExecute = false; i.WorkingDirectory = Path.GetDirectoryName(exe);
        Process.Start(i).Dispose();
    }

    public static void Install(Progress report)
    {
        string dir = Path.Combine(Path.GetTempPath(), "QwenBoshqaruv");
        Directory.CreateDirectory(dir);
        string f = Path.Combine(dir, Setup.Name);
        Downloader.Fetch(Setup, f, report);
        // ".ok" belgisiga ishonmasdan, ochishdan oldin har safar qayta tekshiriladi
        if (!Downloader.HashOk(f, Setup.Sha, Lang.T("Tekshirilmoqda: Strata"), report))
        {
            File.Delete(f); File.Delete(f + ".ok");
            throw new Exception(Lang.T("Strata o'rnatuvchisi buzilgan va o'chirildi. Qayta urinib ko'ring."));
        }
        Process.Start(f).Dispose();
    }
}
