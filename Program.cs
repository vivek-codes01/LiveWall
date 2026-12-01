using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Win32;

namespace LiveWall;

static class Program
{
    [STAThread]
    static void Main()
    {
        using var mutex = new Mutex(true, "LiveWall.SingleInstance", out bool first);
        if (!first) return;
        // Below-normal priority is inherited by the WebView2 child processes: games/work always win.
        try { Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.BelowNormal; } catch { }
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => Log.Write(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) => Log.Write(e.ExceptionObject as Exception);
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.EnableVisualStyles();
        Application.Run(new Tray());
    }
}

static class Log
{
    public static void Write(Exception? e)
    {
        try
        {
            Directory.CreateDirectory(Cfg.Dir);
            File.AppendAllText(Path.Combine(Cfg.Dir, "log.txt"), $"{DateTime.Now:s} {e}\n");
        }
        catch { }
    }
}

class Cfg
{
    public string Source { get; set; } = "builtin:rain";
    public bool Muted { get; set; } = true;
    public bool AllMonitors { get; set; }
    public int Fps { get; set; } = 30;
    public string PauseMode { get; set; } = "maximized"; // maximized | fullscreen | never
    public string Fit { get; set; } = "cover";           // cover | contain
    public int RotateMin { get; set; }
    public int Brightness { get; set; } = 100;
    public List<string> Library { get; set; } = new();

    public static string Dir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LiveWall");
    static string FilePath => Path.Combine(Dir, "config.json");
    public static Cfg Load()
    {
        try { return JsonSerializer.Deserialize<Cfg>(File.ReadAllText(FilePath)) ?? new Cfg(); } catch { return new Cfg(); }
    }
    public void Save()
    {
        try { Directory.CreateDirectory(Dir); File.WriteAllText(FilePath, JsonSerializer.Serialize(this)); } catch { }
    }
}

static class Lib
{
    static readonly string[] Vid = { ".mp4", ".webm", ".mkv", ".mov", ".m4v" };
    static readonly string[] Img = { ".gif", ".png", ".jpg", ".jpeg", ".webp", ".bmp" };
    public static string Kind(string s)
    {
        if (s.StartsWith("builtin:")) return "built-in";
        if (s.StartsWith("http")) return "web";
        var e = Path.GetExtension(s).ToLowerInvariant();
        return Vid.Contains(e) ? "video" : Img.Contains(e) ? "image" : "html";
    }
    public static string Name(string s) =>
        s.StartsWith("http") ? (Uri.TryCreate(s, UriKind.Absolute, out var u) ? u.Host : s) : Path.GetFileNameWithoutExtension(s);
}

// ---------- Tray: brain of the app ----------
class Tray : ApplicationContext
{
    readonly Cfg cfg = Cfg.Load();
    readonly List<WallForm> walls = new();
    readonly NotifyIcon ni = new() { Icon = SystemIcons.Application, Text = "LiveWall", Visible = true };
    readonly System.Windows.Forms.Timer timer = new() { Interval = 2000 };
    readonly SynchronizationContext ui = SynchronizationContext.Current!;
    readonly ToolStripMenuItem pauseItem = new("Pause wallpaper") { CheckOnClick = true };
    UiForm? win;
    bool userPaused;
    int gen;
    DateTime nextRotate = DateTime.MaxValue;

    public Tray()
    {
        var m = new ContextMenuStrip();
        m.Items.Add("Open LiveWall", null, (_, _) => ShowWindow());
        m.Items.Add("Next wallpaper", null, (_, _) => Next());
        m.Items.Add(pauseItem);
        m.Items.Add(new ToolStripSeparator());
        m.Items.Add("Quit", null, (_, _) => Quit());
        pauseItem.CheckedChanged += (_, _) => { userPaused = pauseItem.Checked; Tick(); };
        ni.ContextMenuStrip = m;
        ni.DoubleClick += (_, _) => ShowWindow();

        timer.Tick += (_, _) => Tick();
        timer.Start();
        ResetRotate();
        SystemEvents.DisplaySettingsChanged += (_, _) => ui.Post(o => { _ = Apply(); }, null);
        _ = Apply();
        if (!Environment.GetCommandLineArgs().Contains("--hidden")) ShowWindow();
    }

    // The UI is created only when opened and destroyed when closed => zero cost in background.
    public void ShowWindow()
    {
        if (win == null || win.IsDisposed) win = new UiForm(this);
        win.Show();
        win.WindowState = FormWindowState.Normal;
        win.Activate();
    }

    async Task Apply()
    {
        int my = ++gen;
        foreach (var w in walls) w.Dispose();
        walls.Clear();
        var screens = cfg.AllMonitors ? Screen.AllScreens : new[] { Screen.PrimaryScreen! };
        foreach (var s in screens)
        {
            if (my != gen) return;
            var w = new WallForm(s);
            walls.Add(w);
            try { await w.Init(cfg, () => ui.Post(o => { _ = Apply(); }, null)); }
            catch (Exception e) { Log.Write(e); }
        }
    }

    // ----- commands coming from the UI page -----
    public void Handle(JsonElement m)
    {
        var cmd = m.GetProperty("cmd").GetString();
        string? v = null;
        if (m.TryGetProperty("v", out var p))
            v = p.ValueKind == JsonValueKind.String ? p.GetString() : p.ValueKind == JsonValueKind.Null ? null : p.ToString();
        bool b = v is "true" or "True";
        switch (cmd)
        {
            case "set": if (v != null) SetSource(v); break;
            case "next": Next(); break;
            case "addFiles": AddFiles(); break;
            case "addUrl":
                if (v != null && v.StartsWith("http")) { if (!cfg.Library.Contains(v)) cfg.Library.Add(v); SetSource(v); }
                break;
            case "remove": if (v != null) Remove(v); break;
            case "pause": userPaused = b; pauseItem.Checked = b; Tick(); break;
            case "cfg": if (m.TryGetProperty("k", out var k)) Setting(k.GetString()!, v ?? "", b); break;
        }
        PushState();
    }

    void Setting(string k, string v, bool b)
    {
        switch (k)
        {
            case "muted": cfg.Muted = b; _ = Apply(); break;
            case "all": cfg.AllMonitors = b; _ = Apply(); break;
            case "fps": if (int.TryParse(v, out var f)) { cfg.Fps = f; _ = Apply(); } break;
            case "fit": cfg.Fit = v; _ = Apply(); break;
            case "pauseMode": cfg.PauseMode = v; break;
            case "rotate": if (int.TryParse(v, out var rm)) { cfg.RotateMin = rm; ResetRotate(); } break;
            case "bright": if (int.TryParse(v, out var br)) { cfg.Brightness = Math.Clamp(br, 30, 100); _ = Apply(); } break;
            case "startup": SetStartup(b); break;
        }
        cfg.Save();
    }

    void SetSource(string s) { cfg.Source = s; cfg.Save(); ResetRotate(); _ = Apply(); }

    void ResetRotate() => nextRotate = cfg.RotateMin > 0 ? DateTime.UtcNow.AddMinutes(cfg.RotateMin) : DateTime.MaxValue;

    void Next()
    {
        var all = WallForm.Builtins.Keys.Concat(cfg.Library).ToList();
        SetSource(all[(all.IndexOf(cfg.Source) + 1) % all.Count]);
    }

    void AddFiles()
    {
        using var d = new OpenFileDialog
        {
            Multiselect = true,
            Filter = "Wallpapers|*.mp4;*.webm;*.mkv;*.mov;*.m4v;*.gif;*.png;*.jpg;*.jpeg;*.webp;*.html;*.htm|All files|*.*"
        };
        if (d.ShowDialog() != DialogResult.OK) return;
        foreach (var f in d.FileNames) if (!cfg.Library.Contains(f)) cfg.Library.Add(f);
        SetSource(d.FileNames[^1]);
    }

    void Remove(string s)
    {
        cfg.Library.Remove(s);
        if (cfg.Source == s) { cfg.Source = "builtin:rain"; _ = Apply(); }
        cfg.Save();
    }

    public void PushState()
    {
        if (win == null || win.IsDisposed) return;
        bool allPaused = walls.Count > 0 && walls.All(w => w.Paused);
        win.Push(new
        {
            library = cfg.Library.Select(s => new { src = s, name = Lib.Name(s), kind = Lib.Kind(s), thumb = win.ThumbFor(s) }),
            builtins = WallForm.Builtins.Select(b => new { src = b.Key, name = b.Value.Name }),
            current = cfg.Source,
            cfg = new { muted = cfg.Muted, all = cfg.AllMonitors, fps = cfg.Fps, pauseMode = cfg.PauseMode, fit = cfg.Fit, rotate = cfg.RotateMin, bright = cfg.Brightness, startup = StartupOn() },
            status = new
            {
                paused = allPaused, user = userPaused, mem = WallForm.TotalMemMB(),
                reason = userPaused ? "Paused by you" : allPaused ? "Paused - an app is covering the desktop" : "Playing"
            }
        });
    }

    // ----- smart auto-pause (per monitor) -----
    void Tick()
    {
        try
        {
            if (cfg.RotateMin > 0 && !userPaused && DateTime.UtcNow >= nextRotate && !walls.Any(w => w.Paused)) Next();
            var busy = BusyDevice();
            foreach (var w in walls.ToArray())
            {
                w.EnsureAttached();
                w.SetPaused(userPaused || (busy != null && busy == w.Device));
            }
            PushState();
        }
        catch (Exception e) { Log.Write(e); }
    }

    string? BusyDevice()
    {
        if (cfg.PauseMode == "never") return null;
        var h = Native.GetForegroundWindow();
        if (h == IntPtr.Zero || Native.IsIconic(h) || !Native.IsWindowVisible(h)) return null;
        Native.GetWindowThreadProcessId(h, out uint pid);
        if (pid == Environment.ProcessId) return null;
        var sb = new StringBuilder(64);
        Native.GetClassName(h, sb, 64);
        if (sb.ToString() is "Progman" or "WorkerW" or "Shell_TrayWnd" or "Shell_SecondaryTrayWnd") return null;
        var scr = Screen.FromHandle(h);
        Native.GetWindowRect(h, out var r);
        var b = scr.Bounds;
        bool full = r.Left <= b.Left && r.Top <= b.Top && r.Right >= b.Right && r.Bottom >= b.Bottom;
        bool max = cfg.PauseMode == "maximized" && Native.IsZoomed(h);
        return full || max ? scr.DeviceName : null;
    }

    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    static bool StartupOn() => Registry.CurrentUser.OpenSubKey(RunKey)?.GetValue("LiveWall") != null;
    static void SetStartup(bool on)
    {
        using var k = Registry.CurrentUser.OpenSubKey(RunKey, true);
        if (on) k?.SetValue("LiveWall", $"\"{Environment.ProcessPath}\" --hidden");
        else k?.DeleteValue("LiveWall", false);
    }

    void Quit()
    {
        timer.Stop();
        win?.Dispose();
        foreach (var w in walls) w.Dispose();
        ni.Visible = false;
        ni.Dispose();
        Application.Exit();
    }
}

// ---------- Main window: modern HTML UI hosted in WebView2 ----------
class UiForm : Form
{
    readonly Tray tray;
    readonly WebView2 wv = new() { Dock = DockStyle.Fill, DefaultBackgroundColor = Color.FromArgb(14, 15, 20) };
    readonly Dictionary<string, string> hosts = new();

    public UiForm(Tray t)
    {
        tray = t;
        Text = "LiveWall";
        Size = new Size(1020, 680);
        MinimumSize = new Size(820, 540);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(14, 15, 20);
        Controls.Add(wv);
        Load += async (_, _) => await Init();
    }

    async Task Init()
    {
        try
        {
            await wv.EnsureCoreWebView2Async(await WallForm.Env());
            var s = wv.CoreWebView2.Settings;
            s.AreDefaultContextMenusEnabled = false; s.AreDevToolsEnabled = false;
            s.IsStatusBarEnabled = false; s.IsZoomControlEnabled = false;
            wv.CoreWebView2.WebMessageReceived += (_, e) =>
            {
                try { using var d = JsonDocument.Parse(e.WebMessageAsJson); tray.Handle(d.RootElement); }
                catch (Exception ex) { Log.Write(ex); }
            };
            wv.NavigateToString(Ui.Html);
        }
        catch (Exception ex) { Log.Write(ex); }
    }

    public void Push(object o)
    {
        try { wv.CoreWebView2?.PostWebMessageAsJson(JsonSerializer.Serialize(o)); } catch { }
    }

    // real thumbnails: expose each media folder to this page under a fake host name
    public string? ThumbFor(string s)
    {
        var kind = Lib.Kind(s);
        if (kind is not ("video" or "image") || wv.CoreWebView2 == null) return null;
        var dir = Path.GetDirectoryName(s)!;
        if (!hosts.TryGetValue(dir, out var h))
        {
            h = "m" + hosts.Count + ".local"; hosts[dir] = h;
            wv.CoreWebView2.SetVirtualHostNameToFolderMapping(h, dir, CoreWebView2HostResourceAccessKind.Allow);
        }
        return "http://" + h + "/" + Uri.EscapeDataString(Path.GetFileName(s));
    }
}

// ---------- One wallpaper window per monitor ----------
class WallForm : Form
{
    static Task<CoreWebView2Environment>? env;
    public static Task<CoreWebView2Environment> Env() => env ??= CoreWebView2Environment.CreateAsync(null,
        Path.Combine(Cfg.Dir, "wv2"),
        new CoreWebView2EnvironmentOptions("--autoplay-policy=no-user-gesture-required --disable-background-networking --disable-component-update --disable-sync"));

    public static long TotalMemMB()
    {
        long m = Process.GetCurrentProcess().WorkingSet64;
        try
        {
            if (env is { IsCompletedSuccessfully: true })
                foreach (var pi in env.Result.GetProcessInfos())
                    try { m += Process.GetProcessById(pi.ProcessId).WorkingSet64; } catch { }
        }
        catch { }
        return m >> 20;
    }

    readonly WebView2 wv = new() { Dock = DockStyle.Fill, DefaultBackgroundColor = Color.Black };
    readonly Screen screen;
    IntPtr parent;
    bool paused;
    public bool Paused => paused;
    public string Device => screen.DeviceName;

    public WallForm(Screen s)
    {
        screen = s;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        Bounds = s.Bounds;
        BackColor = Color.Black;
        Controls.Add(wv);
    }

    public async Task Init(Cfg c, Action onBrowserDied)
    {
        Show();
        await wv.EnsureCoreWebView2Async(await Env());
        var cw = wv.CoreWebView2;
        cw.Settings.AreDefaultContextMenusEnabled = false;
        cw.Settings.AreDevToolsEnabled = false;
        cw.Settings.IsStatusBarEnabled = false;
        // crash recovery: renderer died => reload page; browser died => rebuild everything
        cw.ProcessFailed += (_, e) =>
        {
            try
            {
                if (e.ProcessFailedKind == CoreWebView2ProcessFailedKind.BrowserProcessExited) onBrowserDied();
                else if (e.ProcessFailedKind is CoreWebView2ProcessFailedKind.RenderProcessExited
                         or CoreWebView2ProcessFailedKind.RenderProcessUnresponsive
                         or CoreWebView2ProcessFailedKind.FrameRenderProcessExited)
                    BeginInvoke(new Action(() => { try { cw.Reload(); } catch { } }));
            }
            catch (Exception ex) { Log.Write(ex); }
        };
        cw.NavigationCompleted += async (_, _) =>
        {
            try
            {
                if (c.Brightness < 100)
                    await cw.ExecuteScriptAsync("document.documentElement.style.filter='brightness(" +
                        (c.Brightness / 100.0).ToString("0.00", CultureInfo.InvariantCulture) + ")'");
            }
            catch { }
        };
        LoadSource(c);
        parent = Native.Attach(Handle, screen.Bounds);
    }

    void LoadSource(Cfg c)
    {
        var s = string.IsNullOrWhiteSpace(c.Source) ? "builtin:rain" : c.Source;
        if (s.StartsWith("builtin:"))
        {
            var b = Builtins.TryGetValue(s, out var f) ? f : Builtins["builtin:rain"];
            wv.NavigateToString(Head.Replace("__FPS__", c.Fps.ToString()) + b.Js + "</script>");
            return;
        }
        if (s.StartsWith("http")) { wv.CoreWebView2.Navigate(s); return; }
        wv.CoreWebView2.SetVirtualHostNameToFolderMapping("media.local", Path.GetDirectoryName(s)!,
            CoreWebView2HostResourceAccessKind.Allow);
        var url = "http://media.local/" + Uri.EscapeDataString(Path.GetFileName(s));
        var css = "<style>html,body{margin:0;height:100%;background:#000;overflow:hidden}" +
                  $"video,img{{width:100vw;height:100vh;object-fit:{c.Fit}}}</style>";
        switch (Lib.Kind(s))
        {
            case "video":
                wv.NavigateToString($"{css}<video src=\"{url}\" autoplay loop playsinline disablepictureinpicture {(c.Muted ? "muted" : "")}></video>");
                break;
            case "image": wv.NavigateToString($"{css}<img src=\"{url}\">"); break;
            default: wv.CoreWebView2.Navigate(url); break;
        }
    }

    public void EnsureAttached()
    {
        if (!IsHandleCreated || parent == IntPtr.Zero) return;
        if (!Native.IsWindow(parent) || Native.GetParent(Handle) != parent)
            parent = Native.Attach(Handle, screen.Bounds); // explorer restarted
    }

    public async void SetPaused(bool p)
    {
        if (p == paused || wv.CoreWebView2 == null) return;
        paused = p;
        try
        {
            if (p)
            {
                await wv.CoreWebView2.ExecuteScriptAsync("document.querySelectorAll('video').forEach(v=>v.pause())");
                wv.Visible = false;                      // must be hidden before suspend
                await wv.CoreWebView2.TrySuspendAsync(); // ~0% CPU/GPU
            }
            else
            {
                wv.CoreWebView2.Resume();
                wv.Visible = true;
                await wv.CoreWebView2.ExecuteScriptAsync("document.querySelectorAll('video').forEach(v=>v.play())");
            }
        }
        catch (Exception e) { Log.Write(e); }
    }

    protected override CreateParams CreateParams
    {
        get { var cp = base.CreateParams; cp.ExStyle |= 0x80 | 0x08000000; return cp; } // TOOLWINDOW | NOACTIVATE
    }

    // Built-in wallpapers: all frame-capped by FPS setting
    const string Head = @"<style>html,body{margin:0;overflow:hidden;background:#000}canvas{width:100vw;height:100vh;display:block}</style><canvas id=c></canvas><script>const c=document.getElementById('c'),x=c.getContext('2d'),FPS=__FPS__;";

    public static readonly Dictionary<string, (string Name, string Js)> Builtins = new()
    {
        ["builtin:rain"] = ("Digital Rain", @"
function r(){c.width=innerWidth;c.height=innerHeight}r();onresize=r;
const s=16,ch='01ｱｲｳｴｵｶｷｸｹｺｻｼｽｾｿ';let d=[];
setInterval(()=>{x.fillStyle='rgba(0,0,0,.08)';x.fillRect(0,0,c.width,c.height);x.fillStyle='#0f8';x.font=s+'px monospace';
for(let i=0;i<c.width/s;i++){d[i]=d[i]||Math.random()*50;x.fillText(ch[Math.random()*ch.length|0],i*s,d[i]*s);
if(d[i]*s>c.height&&Math.random()>.975)d[i]=0;d[i]++}},1000/FPS);"),
        ["builtin:stars"] = ("Starfield", @"
function r(){c.width=innerWidth;c.height=innerHeight}r();onresize=r;
const S=[];for(let i=0;i<300;i++)S.push({x:Math.random()*2-1,y:Math.random()*2-1,z:Math.random()});
setInterval(()=>{x.fillStyle='rgba(0,0,8,.35)';x.fillRect(0,0,c.width,c.height);
for(const s of S){s.z-=.008;if(s.z<=0){s.x=Math.random()*2-1;s.y=Math.random()*2-1;s.z=1}
const px=c.width/2+s.x/s.z*c.width/4,py=c.height/2+s.y/s.z*c.height/4;
x.fillStyle='#fff';x.beginPath();x.arc(px,py,(1-s.z)*2.5,0,7);x.fill()}},1000/FPS);"),
        ["builtin:aurora"] = ("Aurora", @"
function r(){c.width=innerWidth/2|0;c.height=innerHeight/2|0}r();onresize=r;let t=0;
setInterval(()=>{t+=.012;const g=x.createLinearGradient(0,0,c.width,c.height);
g.addColorStop(0,'hsl('+(t*40%360)+',70%,12%)');g.addColorStop(1,'hsl('+((t*40+120)%360)+',70%,22%)');
x.fillStyle=g;x.fillRect(0,0,c.width,c.height);
for(let i=0;i<4;i++){const px=c.width*(.5+.4*Math.sin(t+i*1.7)),py=c.height*(.5+.4*Math.cos(t*.8+i*2.3));
const q=x.createRadialGradient(px,py,0,px,py,c.width*.35);q.addColorStop(0,'hsla('+((t*40+i*70)%360)+',80%,60%,.35)');q.addColorStop(1,'transparent');
x.fillStyle=q;x.fillRect(0,0,c.width,c.height)}},1000/FPS);"),
        ["builtin:fireflies"] = ("Fireflies", @"
function r(){c.width=innerWidth;c.height=innerHeight}r();onresize=r;
const P=Array.from({length:70},()=>({x:Math.random(),y:Math.random(),v:.0002+Math.random()*.0006,p:Math.random()*6.28}));
setInterval(()=>{x.fillStyle='rgba(5,8,20,.2)';x.fillRect(0,0,c.width,c.height);
for(const p of P){p.p+=.03;p.y-=p.v*30;p.x+=Math.sin(p.p)*.0008;if(p.y<0){p.y=1;p.x=Math.random()}
const X=p.x*c.width,Y=p.y*c.height,g=x.createRadialGradient(X,Y,0,X,Y,14);
g.addColorStop(0,'rgba(255,230,120,.9)');g.addColorStop(1,'rgba(255,230,120,0)');x.fillStyle=g;x.fillRect(X-14,Y-14,28,28)}},1000/FPS);"),
    };
}

// ---------- Win32: attach window behind desktop icons ----------
[StructLayout(LayoutKind.Sequential)]
struct RECT { public int Left, Top, Right, Bottom; }

static class Native
{
    delegate bool EnumProc(IntPtr h, IntPtr l);
    [DllImport("user32", CharSet = CharSet.Unicode)] static extern IntPtr FindWindow(string? c, string? t);
    [DllImport("user32", CharSet = CharSet.Unicode)] static extern IntPtr FindWindowEx(IntPtr p, IntPtr a, string? c, string? t);
    [DllImport("user32")] static extern IntPtr SendMessageTimeout(IntPtr h, uint m, IntPtr w, IntPtr l, uint f, uint t, out IntPtr r);
    [DllImport("user32")] static extern bool EnumWindows(EnumProc p, IntPtr l);
    [DllImport("user32")] static extern IntPtr SetParent(IntPtr child, IntPtr parent);
    [DllImport("user32")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int cx, int cy, uint f);
    [DllImport("user32", EntryPoint = "GetWindowLongPtrW")] static extern IntPtr GetWL(IntPtr h, int i);
    [DllImport("user32", EntryPoint = "SetWindowLongPtrW")] static extern IntPtr SetWL(IntPtr h, int i, IntPtr v);
    [DllImport("user32")] public static extern bool IsWindow(IntPtr h);
    [DllImport("user32")] public static extern bool IsIconic(IntPtr h);
    [DllImport("user32")] public static extern bool IsZoomed(IntPtr h);
    [DllImport("user32")] public static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32")] public static extern IntPtr GetParent(IntPtr h);
    [DllImport("user32")] public static extern IntPtr GetForegroundWindow();
    [DllImport("user32")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("user32")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32", CharSet = CharSet.Unicode)] public static extern int GetClassName(IntPtr h, StringBuilder sb, int n);

    public static IntPtr Attach(IntPtr hwnd, Rectangle bounds)
    {
        var progman = FindWindow("Progman", null);
        SendMessageTimeout(progman, 0x052C, (IntPtr)0xD, (IntPtr)1, 0, 1000, out _);
        SendMessageTimeout(progman, 0x052C, IntPtr.Zero, IntPtr.Zero, 0, 1000, out _);

        IntPtr parent = progman, after = IntPtr.Zero;
        var defView = FindWindowEx(progman, IntPtr.Zero, "SHELLDLL_DefView", null);
        if (defView != IntPtr.Zero) after = defView; // Win11 24H2+
        else
        {
            IntPtr worker = IntPtr.Zero;              // Win10 / older Win11
            EnumWindows((h, _) =>
            {
                if (FindWindowEx(h, IntPtr.Zero, "SHELLDLL_DefView", null) == IntPtr.Zero) return true;
                worker = FindWindowEx(IntPtr.Zero, h, "WorkerW", null);
                return false;
            }, IntPtr.Zero);
            if (worker != IntPtr.Zero) parent = worker;
        }

        long st = (long)GetWL(hwnd, -16);
        st = (st | 0x40000000L) & ~0x80000000L;
        SetWL(hwnd, -16, (IntPtr)st);
        SetParent(hwnd, parent);
        GetWindowRect(parent, out var r);
        SetWindowPos(hwnd, after, bounds.X - r.Left, bounds.Y - r.Top, bounds.Width, bounds.Height, 0x0010 | 0x0040);
        return parent;
    }
}
