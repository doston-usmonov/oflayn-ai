using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("Oflayn AI")]
[assembly: AssemblyProduct("Oflayn AI")]
[assembly: AssemblyVersion("1.7.0.0")]

public static class Ui
{
    public static readonly Color Bg = Color.FromArgb(22, 24, 29), Card = Color.FromArgb(32, 35, 42), Btn = Color.FromArgb(50, 54, 64);
    public static readonly Color Off = Color.FromArgb(38, 41, 48), OffText = Color.FromArgb(104, 110, 122);
    public static readonly Color Text = Color.FromArgb(234, 236, 240), Muted = Color.FromArgb(160, 167, 179);
    public static readonly Color Green = Color.FromArgb(30, 138, 98), Blue = Color.FromArgb(86, 156, 255), Amber = Color.FromArgb(240, 178, 62);
    public static readonly Color Red = Color.FromArgb(232, 92, 92), Grey = Color.FromArgb(120, 126, 138);
}

public class FlatBtn : Button
{
    public FlatBtn(string text, Color back)
    {
        Text = text; BackColor = back; ForeColor = Color.White;
        FlatStyle = FlatStyle.Flat; FlatAppearance.BorderSize = 0;
        FlatAppearance.MouseOverBackColor = ControlPaint.Light(back, 0.15f);
        FlatAppearance.MouseDownBackColor = ControlPaint.Dark(back, 0.02f);
        Font = new Font("Segoe UI Semibold", 9.5f);
        Cursor = Cursors.Hand;
        UseVisualStyleBackColor = false;
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Enabled) return;
        using (SolidBrush b = new SolidBrush(Ui.Off)) e.Graphics.FillRectangle(b, ClientRectangle);
        TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, Ui.OffText, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}

public class DarkForm : Form
{
    public DarkForm()
    {
        BackColor = Ui.Bg; ForeColor = Ui.Text;
        FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false; StartPosition = FormStartPosition.CenterScreen;
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
    }
    protected void Finish()
    {
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ResumeLayout(false);
        PerformLayout();
    }
    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int value, int size);
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        int on = 1;
        try { DwmSetWindowAttribute(Handle, 20, ref on, 4); } catch { }   // qora sarlavha
    }
    protected Label L(Control p, string t, int x, int y, int w, int h, float size, Color c, bool bold)
    {
        Label l = new Label();
        l.Text = t; l.SetBounds(x, y, w, h); l.ForeColor = c; l.AutoEllipsis = true; l.UseMnemonic = false;
        l.Font = new Font(bold ? "Segoe UI Semibold" : "Segoe UI", size);
        p.Controls.Add(l);
        return l;
    }
    protected Panel Card(int y, int h)
    {
        Panel p = new Panel();
        p.SetBounds(16, y, 448, h); p.BackColor = Ui.Card;
        Controls.Add(p);
        return p;
    }
    protected FlatBtn B(Control p, string t, int x, int y, int w, int h, Color back, Action click)
    {
        FlatBtn b = new FlatBtn(t, back);
        b.SetBounds(x, y, w, h); b.Click += delegate { click(); };
        p.Controls.Add(b);
        return b;
    }
    protected CheckBox K(Control p, string t, int x, int y, int w)
    {
        CheckBox k = new CheckBox();
        k.Text = t; k.SetBounds(x, y, w, 24); k.ForeColor = Ui.Text; k.Font = new Font("Segoe UI", 9.5f);
        p.Controls.Add(k);
        return k;
    }
    protected ComboBox C(Control p, int x, int y, int w, string name, params string[] items)
    {
        ComboBox c = new ComboBox();
        c.DropDownStyle = ComboBoxStyle.DropDownList; c.FlatStyle = FlatStyle.Flat;
        c.BackColor = Ui.Btn; c.ForeColor = Ui.Text; c.Font = new Font("Segoe UI", 9.5f);
        c.SetBounds(x, y, w, 26); c.AccessibleName = name;
        c.Items.AddRange(items);
        p.Controls.Add(c);
        return c;
    }
}

public class MainForm : DarkForm
{
    static readonly int[] CtxVals = { 32768, 65536, 98304 };
    static readonly int[] SleepVals = { 10, 30, 60, 120, 0 };

    readonly Settings cfg = Settings.Load();
    Snapshot snap = new Snapshot();
    volatile bool paused, showDetails = true, closing;
    static readonly string[] BrowserVals = { Browser.Off, Browser.Clean, Browser.Own };
    volatile string op;          // bajarilayotgan amal matni
    volatile int gen;            // amal boshlanganda va tugaganda oshadi: eski holatni tashlab yuborish uchun
    bool reallyExit, filling;
    DateTime notReadySince = DateTime.MinValue;
    readonly AutoResetEvent wake = new AutoResetEvent(false);
    readonly NotifyIcon tray = new NotifyIcon();
    readonly Dictionary<int, Icon> icons = new Dictionary<int, Icon>();

    Label lState, lDetail, lSpeed, lVram, lRam, lFolder, lBrowser;
    Panel dot;
    Color dotColor = Ui.Grey;
    FlatBtn bStart, bPause, bStop, bRestart, bClaude, bChat, bSave, bExt, bStrata;
    ComboBox cCtx, cSleep, cBrowser, cModel;
    int curModel;
    volatile bool downloading;
    CheckBox kThink, kCont, kAutoServer, kAutoPanel;
    ContextMenuStrip pauseMenu;
    ToolStripMenuItem tStart, tPause, tStop, tClaude;

    public MainForm()
    {
        SuspendLayout();
        Text = "Oflayn AI";
        ClientSize = new Size(480, 798);

        // holat
        Panel a = Card(16, 194);
        dot = new Panel();
        dot.SetBounds(18, 21, 16, 16);
        dot.Paint += delegate(object o, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush b = new SolidBrush(dotColor)) e.Graphics.FillEllipse(b, 0, 0, dot.Width - 1, dot.Height - 1);
        };
        a.Controls.Add(dot);
        lState = L(a, Lang.T("Tekshirilmoqda"), 42, 12, 390, 32, 15f, Ui.Text, true);
        lDetail = L(a, "", 43, 44, 390, 22, 9.5f, Ui.Muted, false);
        L(a, Lang.T("O'rtacha tezlik"), 18, 78, 135, 18, 8.5f, Ui.Muted, false);
        L(a, Lang.T("Videokarta xotirasi"), 160, 78, 145, 18, 8.5f, Ui.Muted, false);
        L(a, Lang.T("Bo'sh RAM"), 310, 78, 130, 18, 8.5f, Ui.Muted, false);
        lSpeed = L(a, "-", 18, 96, 138, 24, 11f, Ui.Text, true);
        lVram = L(a, "-", 160, 96, 148, 24, 11f, Ui.Text, true);
        lRam = L(a, "-", 310, 96, 135, 24, 11f, Ui.Text, true);
        bStart = B(a, Lang.T("Yoqish"), 18, 138, 98, 38, Ui.Green, DoStart);
        bPause = B(a, Lang.T("Pauza"), 122, 138, 98, 38, Ui.Btn, delegate { pauseMenu.Show(bPause, new Point(0, bPause.Height)); });
        bStop = B(a, Lang.T("To'xtatish"), 226, 138, 98, 38, Ui.Btn, DoStop);
        bRestart = B(a, Lang.T("Qayta yoqish"), 330, 138, 100, 38, Ui.Btn, DoRestart);

        // ishlatish
        Panel u = Card(222, 146);
        L(u, Lang.T("Ishlatish"), 18, 10, 200, 22, 10.5f, Ui.Text, true);
        bClaude = B(u, Lang.T("Claude Code'ni ochish"), 18, 40, 203, 38, Ui.Green, DoClaude);
        bChat = B(u, Lang.T("Brauzerda chat"), 227, 40, 203, 38, Ui.Btn, DoChat);
        lFolder = L(u, "", 18, 91, 320, 20, 9f, Ui.Muted, false);
        B(u, Lang.T("Papka"), 350, 86, 80, 28, Ui.Btn, PickFolder);
        kCont = K(u, Lang.T("Oldingi suhbatni davom ettirish"), 18, 114, 300);

        // brauzer vositasi: keyingi ochiladigan Claude Code oynasidan kuchga kiradi
        Panel r = Card(380, 76);
        L(r, Lang.T("Brauzerni boshqarish"), 18, 14, 190, 22, 9.5f, Ui.Text, false);
        cBrowser = C(r, 218, 10, 212, Lang.T("Brauzerni boshqarish"), Lang.T("O'chiq"), Lang.T("Alohida toza oyna (tavsiya)"), Lang.T("O'z brauzerim"));
        lBrowser = L(r, "", 18, 47, 412, 20, 8.5f, Ui.Muted, false);
        bExt = B(r, Lang.T("Kengaytma"), 330, 41, 100, 28, Ui.Btn, delegate { try { Browser.OpenExtensionPage(); } catch (Exception e) { Error(Lang.T("Sahifa ochilmadi."), e); } });

        // model sozlamalari: saqlash tugmasi bilan
        Panel s = Card(468, 188);
        L(s, Lang.T("Model sozlamalari"), 18, 10, 250, 22, 10.5f, Ui.Text, true);
        L(s, Lang.T("Model"), 18, 44, 90, 22, 9.5f, Ui.Text, false);
        cModel = C(s, 118, 40, 312, Lang.T("Model"));
        L(s, Lang.T("Kontekst hajmi"), 18, 78, 190, 22, 9.5f, Ui.Text, false);
        cCtx = C(s, 218, 74, 212, Lang.T("Kontekst hajmi"), Lang.T("32 ming token"), Lang.T("64 ming token (tavsiya)"), Lang.T("96 ming token (sekinroq)"));
        L(s, Lang.T("Ishlatilmasa, uxlasin"), 18, 112, 190, 22, 9.5f, Ui.Text, false);
        cSleep = C(s, 218, 108, 212, Lang.T("Uxlash vaqti"), Lang.T("10 daqiqadan keyin"), Lang.T("30 daqiqadan keyin"), Lang.T("1 soatdan keyin"), Lang.T("2 soatdan keyin"), Lang.T("Hech qachon"));
        kThink = K(s, Lang.T("Javobdan oldin o'ylasin (sekinroq)"), 18, 147, 290);
        bSave = B(s, Lang.T("Saqlash"), 330, 144, 100, 30, Ui.Btn, DoSave);

        // avtomatik yonish: darhol kuchga kiradi
        Panel w = Card(668, 74);
        kAutoServer = K(w, Lang.T("Model Windows bilan birga yonsin"), 18, 10, 410);
        kAutoPanel = K(w, Lang.T("Bu dastur Windows bilan birga yonsin"), 18, 38, 410);

        B(this, Lang.T("Server jurnali"), 16, 754, 120, 30, Ui.Btn, OpenLog);
        bStrata = B(this, "Strata", 142, 754, 86, 30, Ui.Btn, DoStrata);
        ComboBox cLang = C(this, 364, 756, 100, Lang.T("Til"), Lang.Names);
        cLang.SelectedIndex = Lang.Index;
        cLang.SelectedIndexChanged += delegate
        {
            if (cLang.SelectedIndex == Lang.Index) return;
            if (op != null) { cLang.SelectedIndex = Lang.Index; return; }
            cfg.lang = Lang.Codes[cLang.SelectedIndex];
            try { cfg.Save(); } catch (Exception e) { cLang.SelectedIndex = Lang.Index; Error(Lang.T("Sozlama saqlanmadi."), e); return; }
            Program.Relaunch(null);                              // dastur yangi tilda qayta ochiladi, modelga tegilmaydi
            reallyExit = true; closing = true;
            tray.Visible = false;
            Application.Exit();
        };

        BuildMenus();
        Finish();

        filling = true;
        FillSettings();
        try { kAutoServer.Checked = Server.GetServerAutostart(); kAutoPanel.Checked = Server.GetPanelAutostart(); } catch { }
        filling = false;
        EventHandler changed = delegate { if (!filling) UpdateSave(); };
        cCtx.SelectedIndexChanged += changed;
        cSleep.SelectedIndexChanged += changed;
        cModel.SelectedIndexChanged += changed;
        cBrowser.SelectedIndexChanged += delegate { if (!filling) PickBrowser(); };
        kThink.CheckedChanged += changed;
        kCont.CheckedChanged += delegate { if (!filling) { cfg.continueChat = kCont.Checked; TrySave(); } };
        kAutoServer.CheckedChanged += delegate { ToggleAuto(kAutoServer, Server.SetServerAutostart); };
        kAutoPanel.CheckedChanged += delegate { ToggleAuto(kAutoPanel, Server.SetPanelAutostart); };

        paused = !string.IsNullOrEmpty(cfg.pausedUntil);
        tray.Icon = StateIcon(Ui.Grey);
        tray.Visible = true;
        tray.MouseClick += delegate(object o, MouseEventArgs e) { if (e.Button == MouseButtons.Left) ShowPanel(); };
        IntPtr force = Handle;   // oyna yashirin bo'lsa ham BeginInvoke ishlashi uchun
        Render();
        Thread th = new Thread(Poll);
        th.IsBackground = true;
        th.Start();
    }

    void BuildMenus()
    {
        pauseMenu = new ContextMenuStrip();
        tPause = new ToolStripMenuItem(Lang.T("Pauza"));
        string[] names = { Lang.T("30 daqiqaga"), Lang.T("1 soatga"), Lang.T("2 soatga"), Lang.T("O'zim davom ettirguncha") };
        int[] mins = { 30, 60, 120, 0 };
        for (int i = 0; i < names.Length; i++)
        {
            int m = mins[i];
            pauseMenu.Items.Add(names[i], null, delegate { DoPause(m); });
            tPause.DropDownItems.Add(names[i], null, delegate { DoPause(m); });
        }
        tStart = new ToolStripMenuItem(Lang.T("Yoqish"), null, delegate { DoStart(); });
        tStop = new ToolStripMenuItem(Lang.T("To'xtatish"), null, delegate { DoStop(); });
        tClaude = new ToolStripMenuItem(Lang.T("Claude Code'ni ochish"), null, delegate { DoClaude(); });
        ContextMenuStrip t = new ContextMenuStrip();
        t.Items.Add(Lang.T("Oynani ochish"), null, delegate { ShowPanel(); });
        t.Items.AddRange(new ToolStripItem[] { new ToolStripSeparator(), tStart, tPause, tStop, new ToolStripSeparator(), tClaude, new ToolStripSeparator() });
        t.Items.Add(Lang.T("Dasturdan chiqish (model o'z holicha qoladi)"), null, delegate { ExitApp(); });
        tray.ContextMenuStrip = t;
    }

    void FillSettings()
    {
        int ci = Array.IndexOf(CtxVals, cfg.context), si = Array.IndexOf(SleepVals, cfg.sleepMinutes);
        cCtx.SelectedIndex = ci < 0 ? 1 : ci;
        cSleep.SelectedIndex = si < 0 ? 1 : si;
        kThink.Checked = cfg.thinking;
        kCont.Checked = cfg.continueChat;
        curModel = Catalog.IndexOf(cfg.modelFile);
        FillModels(curModel);
        if (Array.IndexOf(BrowserVals, cfg.browser) < 0 || !Browser.Installed(Server.Dir)) cfg.browser = Browser.Off;
        ShowBrowser();
        if (string.IsNullOrEmpty(cfg.lastFolder) || !Directory.Exists(cfg.lastFolder))
            cfg.lastFolder = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        lFolder.Text = Lang.T("Papka: ") + cfg.lastFolder;
    }

    // Ro'yxatda yuklanmagan modellar belgilab ko'rsatiladi
    void FillModels(int select)
    {
        bool old = filling;
        filling = true;
        cModel.Items.Clear();
        foreach (Variant v in Catalog.Models) cModel.Items.Add(v.Title + (Catalog.Have(v, Server.Dir) ? "" : Lang.T("  (yuklanadi)")));
        cModel.SelectedIndex = select;
        filling = old;
    }

    Progress Meter(string name)
    {
        int last = 0;
        return delegate(string what, long n, long total)
        {
            int now = Environment.TickCount;
            if (total <= 0 || now - last < 500) return;
            last = now;
            op = name + ": " + (total >= 1L << 30 ? (n / 1073741824.0).ToString("0.0") + " / " + (total / 1073741824.0).ToString("0.0") + " GB" : (100 * n / total) + "%");
            BeginInvoke((MethodInvoker)delegate { if (op != null) Render(); });
        };
    }

    void DoStrata()
    {
        if (op != null) return;
        string exe = Strata.Find();
        if (exe != null) { try { Strata.Open(exe); } catch (Exception e) { Error(Lang.T("Strata ochilmadi."), e); } return; }
        if (MessageBox.Show(this, Lang.T("Strata bu kompyuterda yo'q. Rasmiy manbadan (GitHub, 105 MB) yuklanib, uning o'z o'rnatuvchisi ochiladi.\n\nStrata alohida dastur: modellarini o'zi yuklaydi va videokartani o'zi band qiladi. Shu sababli uni bu yerdagi model bilan bir vaqtda ishlatmang.\n\nYuklansinmi?"),
            "Oflayn AI", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        Downloader.Cancel = false;
        Run(Lang.T("Strata yuklanmoqda"), delegate { Strata.Install(Meter("Strata")); }, null);
    }

    void ShowBrowser()
    {
        bool old = filling;
        filling = true;
        cBrowser.SelectedIndex = Array.IndexOf(BrowserVals, cfg.browser);
        filling = old;
        bExt.Visible = cfg.browser == Browser.Own;
        lBrowser.Width = cfg.browser == Browser.Own ? bExt.Left - lBrowser.Left - 6 : bExt.Right - lBrowser.Left;
        lBrowser.Text = cfg.browser == Browser.Clean ? string.Format(Lang.T("{0}'ning toza oynasi ochiladi, akkauntlaringizga kirilmaydi"), Browser.Name)
            : cfg.browser == Browser.Own ? string.Format(Lang.T("{0}'dagi akkauntlaringiz bilan ishlaydi"), Browser.Name)
            : Lang.T("Claude Code sayt ocha olishi uchun yoqing");
    }

    void PickBrowser()
    {
        string want = BrowserVals[cBrowser.SelectedIndex];
        if (want == cfg.browser) return;
        if (op != null) { ShowBrowser(); return; }
        string ask = want == Browser.Own
            ? string.Format(Lang.T("Model {0}'da siz kirgan akkauntlar (pochta, bank) nomidan harakat qila oladi. Claude Code so'ragan har bir ruxsatni o'qib, keyin tasdiqlang.\n\nBuning uchun brauzerga Microsoft'ning \"Playwright Extension\" kengaytmasini o'zingiz o'rnatasiz, hozir uning sahifasi ochiladi."), Browser.Name)
            : "";
        if (want != Browser.Off && !Browser.Installed(Server.Dir)) ask += (ask == "" ? "" : "\n\n") + Lang.T("Brauzer vositasi bu kompyuterda yo'q. Internetdan 100 MB yuklanadi.");
        if (ask != "" && MessageBox.Show(this, ask + Lang.T("\n\nDavom etilsinmi?"), "Oflayn AI", MessageBoxButtons.YesNo, want == Browser.Own ? MessageBoxIcon.Warning : MessageBoxIcon.Question) != DialogResult.Yes) { ShowBrowser(); return; }
        Action done = delegate
        {
            cfg.browser = want;
            TrySave();
            ShowBrowser();
            if (want == Browser.Own) try { Browser.OpenExtensionPage(); } catch (Exception e) { Error(Lang.T("Sahifa ochilmadi."), e); }
        };
        if (want == Browser.Off || Browser.Installed(Server.Dir)) { done(); return; }
        ShowBrowser();
        int last = 0;
        Run(Lang.T("Brauzer vositasi yuklanmoqda"), delegate
        {
            Browser.Install(Server.Dir, delegate(string what, long n, long total)
            {
                int now = Environment.TickCount;
                if (total <= 0 || now - last < 500) return;
                last = now;
                op = Lang.T("Brauzer vositasi: ") + (100 * n / total) + "%";
                BeginInvoke((MethodInvoker)delegate { if (op != null) Render(); });
            });
        }, done);
    }

    void UpdateSave()
    {
        bSave.Text = downloading ? Lang.T("Bekor qilish") : Lang.T("Saqlash");
        bSave.Enabled = downloading || op == null && (cModel.SelectedIndex != curModel || CtxVals[cCtx.SelectedIndex] != cfg.context || SleepVals[cSleep.SelectedIndex] != cfg.sleepMinutes || kThink.Checked != cfg.thinking);
    }
    void TrySave() { try { cfg.Save(); } catch (Exception e) { Error(Lang.T("Sozlama saqlanmadi."), e); } }
    void SetPause(string v) { cfg.pausedUntil = v; paused = v != ""; TrySave(); }

    // ---- fon kuzatuvi ----
    void Poll()
    {
        int n = 0;
        while (!closing)
        {
            try
            {
                int g = gen;
                if (op == null)
                {
                    Snapshot s = Server.Read(paused, showDetails && n++ % 2 == 0);
                    if (!closing) BeginInvoke((MethodInvoker)delegate { if (g == gen) Apply(s); });
                }
            }
            catch { }
            wake.WaitOne(showDetails ? 2000 : 5000);
        }
    }

    bool PauseEnd(out DateTime until)
    {
        until = DateTime.MinValue;
        return cfg.pausedUntil != "manual" && DateTime.TryParse(cfg.pausedUntil, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out until);
    }

    void Apply(Snapshot s)
    {
        if (s.Vram == "-") { s.Vram = snap.Vram; s.Ram = snap.Ram; }
        snap = s;
        bool up = s.State == St.Ready || s.State == St.Busy || s.State == St.Sleeping || s.State == St.Loading;
        if (paused && up) SetPause("");        // server boshqa yo'l bilan yoqilgan
        DateTime until;
        if (paused && PauseEnd(out until) && DateTime.Now >= until) { DoStart(); return; }
        if (s.State == St.Loading || s.State == St.Retrying) { if (notReadySince == DateTime.MinValue) notReadySince = DateTime.Now; }
        else notReadySince = DateTime.MinValue;
        Render();
    }

    void Render()
    {
        string t, d;
        Color c;
        switch (snap.State)
        {
            case St.Ready: t = Lang.T("Tayyor"); d = Lang.T("Model xotirada, so'rov kutyapti"); c = Ui.Green; break;
            case St.Busy: t = Lang.T("Javob beryapti"); d = Lang.T("Model hozir so'rov ustida ishlayapti"); c = Ui.Blue; break;
            case St.Sleeping: t = Lang.T("Uxlayapti"); d = Lang.T("Xotira bo'sh. Birinchi so'rovda o'zi uyg'onadi"); c = Ui.Amber; break;
            case St.Loading: t = Lang.T("Yuklanmoqda"); d = Lang.T("Odatda 10-30 soniya oladi"); c = Ui.Amber; break;
            case St.Retrying: t = Lang.T("Yoqilmoqda"); d = Lang.T("Server ko'tarilmoqda"); c = Ui.Amber; break;
            case St.Stopped: t = Lang.T("To'xtatilgan"); d = Lang.T("Ishlatish uchun \"Yoqish\"ni bosing"); c = Ui.Grey; break;
            case St.Paused: t = Lang.T("Pauzada"); d = PauseText(); c = Ui.Grey; break;
            case St.PortTaken: t = string.Format(Lang.T("{0}-port band"), Server.Port); d = Lang.T("Boshqa dastur egallagan, masalan LM Studio"); c = Ui.Red; break;
            default: t = Lang.T("Tekshirilmoqda"); d = ""; c = Ui.Grey; break;
        }
        if (notReadySince != DateTime.MinValue && (DateTime.Now - notReadySince).TotalSeconds > 120)
        { t = Lang.T("Server yonmayapti"); d = Lang.T("Sababini \"Server jurnali\"dan ko'ring"); c = Ui.Red; }
        if (op != null) { t = op; d = Lang.T("Biroz kuting"); c = Ui.Amber; }
        lState.Text = t;
        lDetail.Text = d;
        if (dotColor != c) { dotColor = c; dot.Invalidate(); tray.Icon = StateIcon(c); }
        tray.Text = "Oflayn AI: " + t;
        lSpeed.Text = snap.Speed > 0 ? snap.Speed.ToString("0") + " token/s" : "-";
        lVram.Text = snap.Vram;
        lRam.Text = snap.Ram;

        bool idle = op == null, known = snap.State != St.Unknown, port = snap.State == St.PortTaken, off = IsOff();
        bool active = known && !off && !port;
        bStart.Text = tStart.Text = snap.State == St.Paused ? Lang.T("Davom etish") : Lang.T("Yoqish");
        bStart.Enabled = tStart.Enabled = idle && off;
        bPause.Enabled = tPause.Enabled = idle && active;
        bStop.Enabled = tStop.Enabled = idle && known && snap.State != St.Stopped;
        bRestart.Enabled = idle && active;
        cBrowser.Enabled = cModel.Enabled = bStrata.Enabled = idle;
        bClaude.Enabled = bChat.Enabled = tClaude.Enabled = idle && known && !port;
        UpdateSave();
    }

    bool IsOff() { return snap.State == St.Stopped || snap.State == St.Paused; }

    string PauseText()
    {
        DateTime u;
        return PauseEnd(out u) ? string.Format(Lang.T("Xotira bo'sh. Soat {0} da o'zi yonadi"), u.ToString("HH:mm")) : Lang.T("Xotira bo'sh. \"Davom etish\"ni kutyapti");
    }

    // ---- amallar ----
    void Run(string title, Action work, Action done)
    {
        if (op != null) return;
        gen++;
        op = title;
        Render();
        ThreadPool.QueueUserWorkItem(delegate
        {
            Exception err = null;
            Snapshot s = null;
            try { work(); } catch (Exception e) { err = e; }
            try { s = Server.Read(paused, true); } catch { }
            if (closing) return;
            BeginInvoke((MethodInvoker)delegate
            {
                gen++;
                op = null;
                notReadySince = DateTime.MinValue;
                if (s != null) snap = s;
                if (err == null && done != null) done();
                Render();
                wake.Set();
                if (err != null && !(err is OperationCanceledException)) Error(Lang.T("Amal bajarilmadi."), err);
            });
        });
    }

    static void StartAndWait()
    {
        Server.Start();
        for (int i = 0; i < 90; i++)
        {
            St s = Server.Read(false, false).State;
            if (s == St.Ready || s == St.Busy || s == St.Sleeping) return;
            if (s == St.PortTaken) throw new Exception(string.Format(Lang.T("{0}-portni boshqa dastur egallagan, masalan LM Studio. Uning serverini o'chiring."), Server.Port));
            Thread.Sleep(1000);
        }
        throw new Exception(Lang.T("Server 90 soniyada tayyor bo'lmadi. \"Server jurnali\"ni oching."));
    }

    bool OkToInterrupt()
    {
        if (snap.State != St.Busy) return true;
        ShowPanel();
        return MessageBox.Show(this, Lang.T("Model hozir javob beryapti. To'xtatilsa, bu javob yo'qoladi.\n\nDavom etilsinmi?"), "Oflayn AI",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    }

    void DoStart() { StartThen(null); }
    void StartThen(Action then)
    {
        if (op != null) return;
        SetPause("");
        Run(Lang.T("Yoqilmoqda"), StartAndWait, then);
    }
    void DoStop()
    {
        if (op != null || !OkToInterrupt()) return;
        SetPause("");
        Run(Lang.T("To'xtatilmoqda"), Server.Stop, null);
    }
    void DoPause(int minutes)
    {
        if (op != null || !OkToInterrupt()) return;
        Run(Lang.T("Pauza qilinmoqda"), Server.Stop, delegate
        {
            SetPause(minutes == 0 ? "manual" : DateTime.Now.AddMinutes(minutes).ToString("o", CultureInfo.InvariantCulture));
            snap.State = St.Paused;
        });
    }
    void DoRestart()
    {
        if (op != null || !OkToInterrupt()) return;
        Run(Lang.T("Qayta yoqilmoqda"), delegate { Server.Stop(); StartAndWait(); }, null);
    }
    void DoSave()
    {
        if (downloading) { Downloader.Cancel = true; return; }
        if (op != null) return;
        int mi = cModel.SelectedIndex;
        Variant v = mi >= 0 && mi != curModel ? Catalog.Models[mi] : null;
        if (v != null && !Catalog.Have(v, Server.Dir))
        {
            long need = Catalog.Missing(v, Server.Dir), free = 0;
            try { free = new DriveInfo(Path.GetPathRoot(Server.Dir)).AvailableFreeSpace; } catch { }
            if (free < need + (2L << 30)) { MessageBox.Show(this, string.Format(Lang.T("Diskda joy yetmaydi: {0} GB kerak."), (need / 1073741824.0).ToString("0.0")), "Oflayn AI", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (MessageBox.Show(this, v.Title + "\n\n" + string.Format(Lang.T("Internetdan {0} GB yuklanadi. Yuklash paytida hozirgi model ishlayveradi, bekor qilsangiz yuklangan qismi saqlanadi.\n\nBoshlansinmi?"), (need / 1073741824.0).ToString("0.0")),
                "Oflayn AI", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            Downloader.Cancel = false;
            Run(Lang.T("Model yuklanmoqda"), delegate
            {
                downloading = true;
                try
                {
                    string m = Path.Combine(Server.Dir, "models");
                    Directory.CreateDirectory(m);
                    foreach (Item i in Catalog.All(v)) if (Catalog.Locate(i, Server.Dir) == null) Downloader.Fetch(i, Path.Combine(m, i.Name), Meter(Lang.T("Yuklanmoqda")));
                }
                finally { downloading = false; }
            }, delegate
            {
                FillModels(mi);
                MessageBox.Show(this, Lang.T("Model yuklandi. Unga o'tish uchun \"Saqlash\"ni bosing."), "Oflayn AI", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
            return;
        }
        bool active = !IsOff() && snap.State != St.PortTaken && snap.State != St.Unknown;
        if (op != null || (active && !OkToInterrupt())) return;
        cfg.context = CtxVals[cCtx.SelectedIndex];
        cfg.sleepMinutes = SleepVals[cSleep.SelectedIndex];
        cfg.thinking = kThink.Checked;
        if (v != null)
        {
            cfg.modelFile = Catalog.Locate(v.Files[0], Server.Dir);
            cfg.mmprojFile = Catalog.Locate(v.Mm, Server.Dir);
            cfg.alias = v.Alias;
            curModel = mi;
        }
        TrySave();
        UpdateSave();
        if (active) Run(Lang.T("Yangi sozlama qo'llanmoqda"), delegate { Server.Stop(); StartAndWait(); }, null);
    }

    void DoClaude()
    {
        if (Server.FindClaude() == null)
        {
            ShowPanel();
            if (MessageBox.Show(this, Lang.T("Claude Code bu kompyuterda yo'q. Rasmiy manbadan (winget) o'rnatilsinmi?\n\nO'rnatilgach, shu tugmani yana bosing."), "Oflayn AI",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                try { Process.Start("powershell.exe", "-NoExit -Command \"winget install --id Anthropic.ClaudeCode --exact\""); } catch (Exception e) { Error(Lang.T("O'rnatuvchi ochilmadi."), e); }
            return;
        }
        OpenWhenUp(Lang.T("Claude Code ochilmadi."), delegate { Server.OpenClaude(Server.Alias(cfg), cfg.lastFolder, cfg.continueChat, cfg.context, cfg.browser == Browser.Off ? null : Browser.WriteConfig(Server.Dir, cfg.browser)); });
    }
    void DoChat() { OpenWhenUp(Lang.T("Brauzer ochilmadi."), delegate { Process.Start(Server.Url); }); }
    void OpenWhenUp(string fail, Action open)
    {
        Action safe = delegate { try { open(); } catch (Exception e) { Error(fail, e); } };
        if (IsOff()) StartThen(safe); else safe();
    }

    void PickFolder()
    {
        using (FolderBrowserDialog f = new FolderBrowserDialog())
        {
            f.Description = Lang.T("Claude Code qaysi papkada ochilsin?");
            f.SelectedPath = cfg.lastFolder;
            if (f.ShowDialog(this) != DialogResult.OK) return;
            cfg.lastFolder = f.SelectedPath;
            lFolder.Text = Lang.T("Papka: ") + cfg.lastFolder;
            TrySave();
        }
    }
    void OpenLog()
    {
        if (File.Exists(Server.LogFile)) Process.Start("notepad.exe", "\"" + Server.LogFile + "\"");
        else MessageBox.Show(this, Lang.T("Jurnal hali yo'q."), "Oflayn AI");
    }
    void ToggleAuto(CheckBox k, Action<bool> set)
    {
        if (filling) return;
        try { set(k.Checked); }
        catch (Exception e)
        {
            filling = true; k.Checked = !k.Checked; filling = false;
            Error(Lang.T("Avtomatik yonish o'zgarmadi."), e);
        }
    }
    void Error(string head, Exception e) { MessageBox.Show(this, head + "\n\n" + e.Message, "Oflayn AI", MessageBoxButtons.OK, MessageBoxIcon.Error); }

    // ---- oyna va soat yonidagi belgi ----
    public void ShowPanel()
    {
        showDetails = true;
        Show();
        WindowState = FormWindowState.Normal;
        Activate();
        wake.Set();
    }
    public void StartHidden() { showDetails = false; }

    void ExitApp()
    {
        DateTime u;
        if (paused && PauseEnd(out u) && MessageBox.Show(Lang.T("Pauza tugaganda modelni shu dastur yoqadi. Chiqsangiz, model o'zi yonmaydi.\n\nChiqilsinmi?"), "Oflayn AI",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        reallyExit = true; closing = true;
        tray.Visible = false;
        Application.Exit();
    }

    // Past ekranli noutbukda oyna ekranga sig'masa, aylantirish chizig'i chiqadi
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Rectangle wa = Screen.FromControl(this).WorkingArea;
        if (Height <= wa.Height) return;
        AutoScroll = true;
        SetBounds(Left, wa.Top, Width + SystemInformation.VerticalScrollBarWidth, wa.Height);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!reallyExit && e.CloseReason != CloseReason.WindowsShutDown && e.CloseReason != CloseReason.ApplicationExitCall)
        {
            e.Cancel = true;
            Hide();
            showDetails = false;
            if (!cfg.trayHintShown)
            {
                cfg.trayHintShown = true;
                TrySave();
                tray.ShowBalloonTip(4000, "Oflayn AI", Lang.T("Dastur shu yerda ishlayapti. Ochish uchun belgini bosing."), ToolTipIcon.Info);
            }
            return;
        }
        closing = true;
        tray.Visible = false;
        base.OnFormClosing(e);
    }
    protected override void OnFormClosed(FormClosedEventArgs e) { base.OnFormClosed(e); Application.ExitThread(); }

    Icon StateIcon(Color c)
    {
        Icon i;
        if (icons.TryGetValue(c.ToArgb(), out i)) return i;
        using (Bitmap b = Art.Draw(32, c))
        {
            IntPtr h = b.GetHicon();
            using (Icon tmp = Icon.FromHandle(h)) i = (Icon)tmp.Clone();
            icons[c.ToArgb()] = i;
        }
        return i;
    }

    // Boshlash menyusiga faqat bir marta qo'shiladi
    public void EnsureStartMenu()
    {
        if (cfg.startMenuDone) return;
        try
        {
            dynamic sh = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
            dynamic l = sh.CreateShortcut(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Oflayn AI" + Server.Suffix + ".lnk"));
            l.TargetPath = Application.ExecutablePath;
            l.WorkingDirectory = Server.Dir;
            l.Save();
            cfg.startMenuDone = true;
            cfg.Save();
        }
        catch { }
    }
}

public static class Art
{
    public static Bitmap Draw(int n, Color c)
    {
        Bitmap b = new Bitmap(n, n);
        float k = n / 32f;
        using (Graphics g = Graphics.FromImage(b))
        using (SolidBrush s = new SolidBrush(c))
        using (SolidBrush w = new SolidBrush(Color.White))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.FillEllipse(s, k, k, 30 * k, 30 * k);
            g.FillPolygon(w, new PointF[] { new PointF(12 * k, 9 * k), new PointF(24 * k, 16 * k), new PointF(12 * k, 23 * k) });
        }
        return b;
    }

    public static void WriteIco(string path)
    {
        int[] sizes = { 16, 24, 32, 48, 256 };
        List<byte[]> png = new List<byte[]>();
        foreach (int s in sizes)
            using (Bitmap b = Draw(s, Ui.Green))
            using (MemoryStream m = new MemoryStream()) { b.Save(m, System.Drawing.Imaging.ImageFormat.Png); png.Add(m.ToArray()); }
        using (BinaryWriter w = new BinaryWriter(File.Create(path)))
        {
            w.Write((short)0); w.Write((short)1); w.Write((short)sizes.Length);
            int off = 6 + 16 * sizes.Length;
            for (int i = 0; i < sizes.Length; i++)
            {
                byte d = (byte)(sizes[i] == 256 ? 0 : sizes[i]);
                w.Write(d); w.Write(d); w.Write((short)0); w.Write((short)1); w.Write((short)32);
                w.Write(png[i].Length); w.Write(off);
                off += png[i].Length;
            }
            foreach (byte[] p in png) w.Write(p);
        }
    }
}

public static class Program
{
    // Dastur bu kompyuterda bor: yangiroq bo'lsa yangilaydi, keyin o'rnatilganini ochadi
    static void OpenInstalled(string d)
    {
        string exe = Server.PanelExe(d);
        try
        {
            if (Assembly.GetExecutingAssembly().GetName().Version > AssemblyName.GetAssemblyName(exe).Version &&
                MessageBox.Show(Lang.T("Bu kompyuterda Oflayn AI bor. Yangi versiyaga almashtirilsinmi?\n\nModel va sozlamalar saqlanadi."), "Oflayn AI", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                foreach (string n in new[] { "QwenPanel", "OflaynAI" })
                    foreach (Process p in Process.GetProcessesByName(n))
                        try { if (string.Equals(p.MainModule.FileName, exe, StringComparison.OrdinalIgnoreCase)) { p.Kill(); p.WaitForExit(5000); } } catch { }
                exe = Path.Combine(d, Server.ExeName);
                File.Copy(Application.ExecutablePath, exe, true);
                Server.WriteRunner(d);
            }
            ProcessStartInfo i = new ProcessStartInfo(exe);
            i.UseShellExecute = false; i.WorkingDirectory = d;
            Process.Start(i).Dispose();
        }
        catch (Exception e) { MessageBox.Show(Lang.T("Ochib bo'lmadi.\n\n") + e.Message, "Oflayn AI", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    static bool again;
    static string againLang;
    // Til almashganda: hozirgi nusxa yopilgach, dastur yangi tilda qayta ochiladi
    public static void Relaunch(string lang) { again = true; againLang = lang; }

    [STAThread]
    public static void Main(string[] args)
    {
        Run(args);
        if (!again) return;
        try
        {
            ProcessStartInfo i = new ProcessStartInfo(Application.ExecutablePath);
            i.UseShellExecute = false;
            if (againLang != null) i.EnvironmentVariables["OFLAYN_LANG"] = againLang;
            Process.Start(i).Dispose();
        }
        catch { }
    }

    static void Run(string[] args)
    {
        if (args.Length == 2 && args[0] == "--write-icon") { Art.WriteIco(args[1]); return; }
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        System.Net.ServicePointManager.SecurityProtocol |= System.Net.SecurityProtocolType.Tls12;
        bool first;
        if (!File.Exists(Server.Exe) || !File.Exists(Path.Combine(Server.Dir, "start-server.ps1")))
        {
            string d = Server.InstalledDir();
            if (d != null) { OpenInstalled(d); return; }
            using (Mutex mx = new Mutex(true, "QwenBoshqaruv.Setup" + Server.Suffix, out first))
                if (first) Application.Run(new SetupForm());
            return;
        }
        using (Mutex mx = new Mutex(true, "QwenBoshqaruv.Single" + Server.Suffix, out first))
        using (EventWaitHandle show = new EventWaitHandle(false, EventResetMode.AutoReset, "QwenBoshqaruv.Show" + Server.Suffix))
        {
            if (!first) { show.Set(); return; }
            Server.UpgradeTask();
            Server.Migrate();
            MainForm f = new MainForm();
            f.EnsureStartMenu();
            Thread t = new Thread(delegate()
            {
                while (true)
                {
                    try { show.WaitOne(); f.BeginInvoke((MethodInvoker)f.ShowPanel); } catch { return; }
                }
            });
            t.IsBackground = true;
            t.Start();
            if (args.Length > 0 && args[0] == "--tray") f.StartHidden(); else f.ShowPanel();
            Application.Run();
        }
    }
}
