using System.Drawing;
using System.Windows.Forms;

namespace GolfTracker;

internal class ApiKeyDialog : Form
{
    private ComboBox ProviderBox { get; }
    private TextBox AnthropicKeyBox { get; }
    private TextBox OpenAiKeyBox { get; }
    private TextBox SheetsWebhookBox { get; }

    public string Provider => ProviderBox.SelectedItem?.ToString() ?? "Anthropic";
    public string AnthropicApiKey => AnthropicKeyBox.Text.Trim();
    public string OpenAiApiKey => OpenAiKeyBox.Text.Trim();
    public string SheetsWebhookUrl => SheetsWebhookBox.Text.Trim();

    public ApiKeyDialog(string currentProvider, string anthropicKey, string openAiKey, string sheetsWebhookUrl)
    {
        Text = "Golf Tracker — Settings";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterScreen;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(440, 248);

        // Provider
        var providerLabel = new Label { Text = "Provider:", Location = new Point(12, 14), AutoSize = true };
        ProviderBox = new ComboBox
        {
            Location = new Point(12, 32),
            Width = 150,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        ProviderBox.Items.AddRange(["Anthropic", "OpenAI"]);
        ProviderBox.SelectedItem = currentProvider is "OpenAI" ? "OpenAI" : "Anthropic";

        // Anthropic key
        var anthropicLabel = new Label { Text = "Anthropic API Key:", Location = new Point(12, 68), AutoSize = true };
        AnthropicKeyBox = new TextBox
        {
            Location = new Point(12, 86),
            Width = 416,
            UseSystemPasswordChar = true,
            Text = anthropicKey == "your-anthropic-api-key-here" ? "" : anthropicKey
        };

        // OpenAI key
        var openAiLabel = new Label { Text = "OpenAI API Key:", Location = new Point(12, 114), AutoSize = true };
        OpenAiKeyBox = new TextBox
        {
            Location = new Point(12, 132),
            Width = 416,
            UseSystemPasswordChar = true,
            Text = openAiKey == "your-openai-api-key-here" ? "" : openAiKey
        };

        // Sheets webhook URL
        var sheetsLabel = new Label { Text = "Google Sheets Webhook URL:", Location = new Point(12, 160), AutoSize = true };
        SheetsWebhookBox = new TextBox
        {
            Location = new Point(12, 178),
            Width = 416,
            Text = sheetsWebhookUrl
        };

        // Show toggle
        var showCheck = new CheckBox { Text = "Show keys", Location = new Point(12, 210), AutoSize = true };
        showCheck.CheckedChanged += (_, _) =>
        {
            AnthropicKeyBox.UseSystemPasswordChar = !showCheck.Checked;
            OpenAiKeyBox.UseSystemPasswordChar = !showCheck.Checked;
        };

        var saveBtn = new Button { Text = "Save", DialogResult = DialogResult.OK, Location = new Point(268, 206), Width = 75 };
        var cancelBtn = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(353, 206), Width = 75 };

        AcceptButton = saveBtn;
        CancelButton = cancelBtn;

        Controls.AddRange([
            providerLabel, ProviderBox,
            anthropicLabel, AnthropicKeyBox,
            openAiLabel, OpenAiKeyBox,
            sheetsLabel, SheetsWebhookBox,
            showCheck, saveBtn, cancelBtn
        ]);
    }
}
