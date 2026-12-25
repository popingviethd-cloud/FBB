using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace FacebookLite;

public sealed class BrowserForm : Form
{
    private readonly WebView2 web = new() { Dock = DockStyle.Fill };
    private readonly string startUrl;
    private readonly string profilePath;

    public BrowserForm(string title, string startUrl, string profilePath)
    {
        this.startUrl = startUrl;
        this.profilePath = profilePath;
        Text = title;
        MinimumSize = new Size(520, 420);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(24, 24, 27);
        Controls.Add(web);
        Resize += (_, _) => ApplyRoundedCorners();
        ApplyRoundedCorners();
        Shown += async (_, _) => await InitializeBrowserAsync();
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

    private async Task InitializeBrowserAsync()
    {
        try
        {
            Directory.CreateDirectory(profilePath);
            var env = await CoreWebView2Environment.CreateAsync(null, profilePath);
            await web.EnsureCoreWebView2Async(env);
            web.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;
            web.CoreWebView2.Settings.IsStatusBarEnabled = false;
            web.CoreWebView2.Settings.AreDevToolsEnabled = false;
            web.CoreWebView2.NewWindowRequested += (_, e) =>
            {
                e.Handled = true;
                if (Uri.TryCreate(e.Uri, UriKind.Absolute, out var uri) &&
                    (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
                    web.CoreWebView2.Navigate(uri.ToString());
            };
            web.Source = new Uri(startUrl);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this,
                "Không thể khởi tạo WebView2. Hãy cài Microsoft Edge WebView2 Runtime rồi mở lại ứng dụng.\n\n" + ex.Message,
                "Facebook Lite", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
