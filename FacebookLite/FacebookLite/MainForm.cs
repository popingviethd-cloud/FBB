using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Win32;

namespace FacebookLite;

public sealed class MainForm : Form
{
    private readonly WebView2 web = new() { Dock = DockStyle.Fill };
    private readonly TextBox address = new();
    private readonly string appData = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FacebookLite");
    private readonly string profile = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FacebookLite", "Profile");
    private readonly Panel top = new();
    private readonly Label status = new();

    public MainForm()
    {
        Text = "Facebook Lite";
        MinimumSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1280, 820);
        BuildChrome();
        Controls.Add(web);
        Controls.Add(top);
        ApplySystemTheme();
        SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
        FormClosed += (_, _) => SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
        Resize += (_, _) => ApplyRoundedCorners();
        ApplyRoundedCorners();
        Shown += async (_, _) => await InitializeBrowserAsync();
    }

    private void BuildChrome()
    {
        top.Dock = DockStyle.Top;
        top.Height = 54;
        top.Padding = new Padding(10, 8, 10, 8);
        top.BackColor = Color.FromArgb(35, 35, 39);

        var back = MakeButton("‹", "Quay lại", (_, _) => { if (web.CoreWebView2?.CanGoBack == true) web.CoreWebView2.GoBack(); });
        var forward = MakeButton("›", "Tiến tới", (_, _) => { if (web.CoreWebView2?.CanGoForward == true) web.CoreWebView2.GoForward(); });
        var reload = MakeButton("↻", "Tải lại", (_, _) => web.CoreWebView2?.Reload());
        var home = MakeButton("⌂", "Trang chủ", (_, _) => Navigate("https://www.facebook.com/"));
        var messenger = MakeButton("Messenger", "Mở Messenger ở cửa sổ riêng", (_, _) => OpenMessenger());

        address.Dock = DockStyle.Fill;
        address.BorderStyle = BorderStyle.FixedSingle;
        address.Font = new Font("Segoe UI", 10);
        address.Margin = new Padding(6, 2, 6, 2);
        address.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter) { Navigate(address.Text); e.SuppressKeyPress = true; }
        };

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 6, RowCount = 1, BackColor = top.BackColor };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 38));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 38));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 38));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 38));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118));
        layout.Controls.Add(back, 0, 0);
        layout.Controls.Add(forward, 1, 0);
        layout.Controls.Add(reload, 2, 0);
        layout.Controls.Add(home, 3, 0);
        layout.Controls.Add(address, 4, 0);
        layout.Controls.Add(messenger, 5, 0);
        top.Controls.Add(layout);
    }

    private Button MakeButton(string text, string tip, EventHandler click)
    {
        var b = new Button
        {
            Text = text, Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White, BackColor = Color.FromArgb(48, 48, 54),
            Font = new Font("Segoe UI", 9, FontStyle.Regular), Cursor = Cursors.Hand,
            Margin = new Padding(2), TabStop = false
        };
        b.FlatAppearance.BorderSize = 0;
        b.Click += click;
        new ToolTip().SetToolTip(b, tip);
        return b;
    }

    private async Task InitializeBrowserAsync()
    {
        try
        {
            Directory.CreateDirectory(profile);
            var env = await CoreWebView2Environment.CreateAsync(null, profile);
            await web.EnsureCoreWebView2Async(env);
            var settings = web.CoreWebView2.Settings;
            settings.AreDefaultContextMenusEnabled = true;
            settings.IsStatusBarEnabled = false;
            settings.AreDevToolsEnabled = false;
            settings.IsZoomControlEnabled = true;
            web.CoreWebView2.NavigationStarting += (_, e) =>
            {
                if (Uri.TryCreate(e.Uri, UriKind.Absolute, out var uri) &&
                    uri.Scheme is not ("http" or "https"))
                    e.Cancel = true;
            };
            web.CoreWebView2.NavigationCompleted += (_, _) =>
            {
                if (web.Source is not null) address.Text = web.Source.ToString();
            };
            web.CoreWebView2.NewWindowRequested += (_, e) =>
            {
                e.Handled = true;
                if (Uri.TryCreate(e.Uri, UriKind.Absolute, out var uri) &&
                    uri.Scheme is "http" or "https")
                    Navigate(uri.ToString());
            };
            web.Source = new Uri("https://www.facebook.com/");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this,
                "Chưa tìm thấy WebView2 Runtime hoặc không thể khởi tạo trình duyệt.\n\n" +
                "Cài Microsoft Edge WebView2 Runtime, sau đó mở lại Facebook Lite.\n\n" + ex.Message,
                "Facebook Lite", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Navigate(string text)
    {
        if (web.CoreWebView2 is null) return;
        var value = text.Trim();
        if (string.IsNullOrWhiteSpace(value)) return;
        if (!value.Contains("://")) value = "https://" + value;
        if (Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
            uri.Scheme is "http" or "https")
            web.CoreWebView2.Navigate(uri.ToString());
    }

    private void OpenMessenger()
    {
        // Dùng chung hồ sơ WebView2 để phiên đăng nhập Facebook/Messenger được chia sẻ.
        var form = new BrowserForm("Messenger - Facebook Lite",
            "https://www.messenger.com/", profile);
        form.Show(this);
    }

    private void ApplySystemTheme()
    {
        bool dark = IsWindowsDarkMode();
        var bg = dark ? Color.FromArgb(35, 35, 39) : Color.FromArgb(245, 245, 247);
        var fg = dark ? Color.White : Color.FromArgb(30, 30, 32);
        top.BackColor = bg;
        foreach (Control c in top.Controls)
            SetThemeRecursive(c, bg, fg, dark);
        address.BackColor = dark ? Color.FromArgb(52, 52, 58) : Color.White;
        address.ForeColor = fg;
    }

    private static void SetThemeRecursive(Control c, Color bg, Color fg, bool dark)
    {
        if (c is Button)
        {
            c.BackColor = dark ? Color.FromArgb(52, 52, 58) : Color.White;
            c.ForeColor = fg;
        }
        else
        {
            c.BackColor = bg;
            c.ForeColor = fg;
        }
        foreach (Control child in c.Controls) SetThemeRecursive(child, bg, fg, dark);
    }

    private static bool IsWindowsDarkMode()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            return Convert.ToInt32(key?.GetValue("AppsUseLightTheme", 1)) == 0;
        }
        catch { return false; }
    }

    private void ApplyRoundedCorners()
    {
        if (Width < 40 || Height < 40) return;
        using var path = new System.Drawing.Drawing2D.GraphicsPath();
        int d = 18;
        path.AddArc(0, 0, d, d, 180, 90);
        path.AddArc(Width - d - 1, 0, d, d, 270, 90);
        path.AddArc(Width - d - 1, Height - d - 1, d, d, 0, 90);
        path.AddArc(0, Height - d - 1, d, d, 90, 90);
        path.CloseFigure();
        Region = new Region(path);
    }

    private void OnUserPreferenceChanged(object? sender, UserPreferenceChangedEventArgs e)
    {
        if (e.Category == UserPreferenceCategory.General && !IsDisposed)
            BeginInvoke(new Action(ApplySystemTheme));
    }
}
