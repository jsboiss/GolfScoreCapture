using System.Text.Json;
using GolfTracker;

Application.EnableVisualStyles();
Application.SetCompatibleTextRenderingDefault(false);
Application.Run(new TrayApplicationContext());

internal class DarkMenuRenderer : ToolStripProfessionalRenderer
{
    private static Color Background { get; } = Color.FromArgb(28, 28, 28);
    private static Color Hover { get; } = Color.ForestGreen;
    private static Color SeparatorColor { get; } = Color.FromArgb(55, 55, 55);

    protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        => e.Graphics.FillRectangle(new SolidBrush(Background), e.AffectedBounds);

    protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
    {
        var color = e.Item.Selected ? Hover : Background;
        e.Graphics.FillRectangle(new SolidBrush(color), new Rectangle(Point.Empty, e.Item.Size));
    }

    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        e.TextColor = Color.White;
        base.OnRenderItemText(e);
    }

    protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        => e.Graphics.DrawLine(new Pen(SeparatorColor), 4, 3, e.Item.Width - 4, 3);

    protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
        => e.Graphics.FillRectangle(new SolidBrush(Background), e.AffectedBounds);

    protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        => e.Graphics.DrawRectangle(new Pen(SeparatorColor), new Rectangle(e.AffectedBounds.X, e.AffectedBounds.Y, e.AffectedBounds.Width - 1, e.AffectedBounds.Height - 1));
}

internal class TrayApplicationContext : ApplicationContext
{
    private NotifyIcon TrayIcon { get; }
    private IScoreExtractorClient? Client { get; set; }
    private string? SheetsWebhookUrl { get; set; }

    public TrayApplicationContext()
    {
        var menu = new ContextMenuStrip { Renderer = new DarkMenuRenderer() };
        menu.Items.Add("Capture Scores", null, OnCaptureScores);
        menu.Items.Add("Set API Key…", null, OnSetApiKey);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit", null, (_, _) => ExitApp());

        TrayIcon = new NotifyIcon
        {
            Icon = CreateTrayIcon(),
            ContextMenuStrip = menu,
            Text = "Golf Tracker",
            Visible = true
        };

        try
        {
            Client = CreateClient();
        }
        catch
        {
            TrayIcon.ShowBalloonTip(4000, "Golf Tracker",
                "API key not set. Right-click the tray icon and choose \"Set API Key…\".",
                ToolTipIcon.Warning);
        }

        SheetsWebhookUrl = LoadSheetsWebhookUrl();
    }

    private static string LoadSheetsWebhookUrl()
    {
        var settingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(settingsPath)) return "";
        try
        {
            using var stream = File.OpenRead(settingsPath);
            using var doc = JsonDocument.Parse(stream);
            return doc.RootElement.TryGetProperty("SheetsWebhookUrl", out var prop)
                ? prop.GetString() ?? ""
                : "";
        }
        catch { return ""; }
    }

    private static IScoreExtractorClient CreateClient()
    {
        var settingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(settingsPath))
            throw new FileNotFoundException("appsettings.json not found.", settingsPath);

        using var stream = File.OpenRead(settingsPath);
        using var doc = JsonDocument.Parse(stream);
        var root = doc.RootElement;

        var provider = root.GetProperty("Provider").GetString() ?? "Anthropic";

        if (provider == "OpenAI")
        {
            var key = root.GetProperty("OpenAiApiKey").GetString() ?? "";
            if (key == "your-openai-api-key-here" || string.IsNullOrWhiteSpace(key))
                throw new InvalidOperationException("OpenAI API key not set.");
            return new OpenAiClient(key);
        }
        else
        {
            var key = root.GetProperty("AnthropicApiKey").GetString() ?? "";
            if (key == "your-anthropic-api-key-here" || string.IsNullOrWhiteSpace(key))
                throw new InvalidOperationException("Anthropic API key not set.");
            return new AnthropicClient(key);
        }
    }

    private void OnSetApiKey(object? sender, EventArgs e)
    {
        var settingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        var currentProvider = "Anthropic";
        var currentAnthropicKey = "your-anthropic-api-key-here";
        var currentOpenAiKey = "your-openai-api-key-here";
        var currentSheetsWebhookUrl = "";

        if (File.Exists(settingsPath))
        {
            try
            {
                using var stream = File.OpenRead(settingsPath);
                using var doc = JsonDocument.Parse(stream);
                var root = doc.RootElement;
                currentProvider = root.GetProperty("Provider").GetString() ?? currentProvider;
                currentAnthropicKey = root.GetProperty("AnthropicApiKey").GetString() ?? currentAnthropicKey;
                currentOpenAiKey = root.GetProperty("OpenAiApiKey").GetString() ?? currentOpenAiKey;
                if (root.TryGetProperty("SheetsWebhookUrl", out var webhookProp))
                    currentSheetsWebhookUrl = webhookProp.GetString() ?? "";
            }
            catch { /* use placeholders */ }
        }

        using var dialog = new ApiKeyDialog(currentProvider, currentAnthropicKey, currentOpenAiKey, currentSheetsWebhookUrl);
        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        var activeKey = dialog.Provider == "OpenAI" ? dialog.OpenAiApiKey : dialog.AnthropicApiKey;
        if (string.IsNullOrWhiteSpace(activeKey))
        {
            MessageBox.Show(
                $"The {dialog.Provider} API key cannot be empty.",
                "Golf Tracker",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        var json = JsonSerializer.Serialize(
            new { Provider = dialog.Provider, AnthropicApiKey = dialog.AnthropicApiKey, OpenAiApiKey = dialog.OpenAiApiKey, SheetsWebhookUrl = dialog.SheetsWebhookUrl },
            new JsonSerializerOptions { WriteIndented = true });

        File.WriteAllText(settingsPath, json);
        SheetsWebhookUrl = dialog.SheetsWebhookUrl;

        try
        {
            Client = CreateClient();
            TrayIcon.ShowBalloonTip(3000, "Golf Tracker", $"Settings saved. Using {dialog.Provider}.", ToolTipIcon.Info);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Settings saved but client failed to initialize: {ex.Message}",
                "Golf Tracker", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void OnCaptureScores(object? sender, EventArgs e)
    {
        if (Client is null)
        {
            MessageBox.Show(
                "API key not configured. Right-click the tray icon and choose \"Set API Key…\".",
                "Golf Tracker", 
                MessageBoxButtons.OK, 
                MessageBoxIcon.Warning);

            return;
        }

        TrayIcon.Text = "Golf Tracker — Capturing…";

        try
        {
            var base64 = ScreenCapture.CaptureToBase64();
            var scores = await Client.ExtractScores(base64);

            if (scores.Count == 0)
            {
                TrayIcon.ShowBalloonTip(
                    3000, 
                    "Golf Tracker",
                    "No leaderboard detected. Make sure the end-of-round screen is visible.",
                    ToolTipIcon.Warning);

                return;
            }

            ScoreWriter.Write(scores);

            if (!string.IsNullOrWhiteSpace(SheetsWebhookUrl))
            {
                try
                {
                    await GoogleSheetsClient.PostScores(SheetsWebhookUrl, scores);
                }
                catch (Exception ex)
                {
                    TrayIcon.ShowBalloonTip(4000, "Golf Tracker",
                        $"Scores saved to CSV but failed to post to Google Sheets: {ex.Message}",
                        ToolTipIcon.Warning);
                }
            }

            var summary = string.Join(", ", scores.Select(s => $"{s.Name}: {s.Score}"));
            TrayIcon.ShowBalloonTip(4000, $"Scores saved ({scores.Count} players)", summary, ToolTipIcon.Info);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Error capturing scores:\n\n{ex.Message}",
                "Golf Tracker", 
                MessageBoxButtons.OK, 
                MessageBoxIcon.Error);
        }
        finally
        {
            TrayIcon.Text = "Golf Tracker";
        }
    }

    private void ExitApp()
    {
        TrayIcon.Visible = false;
        Application.Exit();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            TrayIcon.Dispose();
        }
            
        base.Dispose(disposing);
    }

    private static Icon CreateTrayIcon()
    {
        var bitmap = new Bitmap(16, 16);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.Clear(Color.Transparent);
        graphics.FillEllipse(Brushes.White, 1, 1, 13, 13);
        graphics.DrawEllipse(new Pen(Color.ForestGreen, 2), 1, 1, 13, 13);
        graphics.FillEllipse(Brushes.LightGray, 5, 4, 2, 2);
        graphics.FillEllipse(Brushes.LightGray, 9, 4, 2, 2);
        graphics.FillEllipse(Brushes.LightGray, 7, 8, 2, 2);
        var handle = bitmap.GetHicon();

        return Icon.FromHandle(handle);
    }
}
