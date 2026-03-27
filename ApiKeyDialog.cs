using System.Drawing;
using System.Windows.Forms;

namespace GolfTracker;

internal class ApiKeyDialog : Form
{
    private readonly ComboBox _providerBox;
    private readonly TextBox _anthropicKeyBox;
    private readonly TextBox _openAiKeyBox;

    public string Provider => _providerBox.SelectedItem?.ToString() ?? "Anthropic";
    public string AnthropicApiKey => _anthropicKeyBox.Text.Trim();
    public string OpenAiApiKey => _openAiKeyBox.Text.Trim();

    public ApiKeyDialog(string currentProvider, string anthropicKey, string openAiKey)
    {
        Text = "Golf Tracker — Settings";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterScreen;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(440, 200);

        // Provider
        var providerLabel = new Label { Text = "Provider:", Location = new Point(12, 14), AutoSize = true };
        _providerBox = new ComboBox
        {
            Location = new Point(12, 32),
            Width = 150,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _providerBox.Items.AddRange(["Anthropic", "OpenAI"]);
        _providerBox.SelectedItem = currentProvider is "OpenAI" ? "OpenAI" : "Anthropic";

        // Anthropic key
        var anthropicLabel = new Label { Text = "Anthropic API Key:", Location = new Point(12, 68), AutoSize = true };
        _anthropicKeyBox = new TextBox
        {
            Location = new Point(12, 86),
            Width = 416,
            UseSystemPasswordChar = true,
            Text = anthropicKey == "your-anthropic-api-key-here" ? "" : anthropicKey
        };

        // OpenAI key
        var openAiLabel = new Label { Text = "OpenAI API Key:", Location = new Point(12, 114), AutoSize = true };
        _openAiKeyBox = new TextBox
        {
            Location = new Point(12, 132),
            Width = 416,
            UseSystemPasswordChar = true,
            Text = openAiKey == "your-openai-api-key-here" ? "" : openAiKey
        };

        // Show toggle
        var showCheck = new CheckBox { Text = "Show keys", Location = new Point(12, 162), AutoSize = true };
        showCheck.CheckedChanged += (_, _) =>
        {
            _anthropicKeyBox.UseSystemPasswordChar = !showCheck.Checked;
            _openAiKeyBox.UseSystemPasswordChar = !showCheck.Checked;
        };

        var saveBtn = new Button { Text = "Save", DialogResult = DialogResult.OK, Location = new Point(268, 158), Width = 75 };
        var cancelBtn = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(353, 158), Width = 75 };

        AcceptButton = saveBtn;
        CancelButton = cancelBtn;

        Controls.AddRange([
            providerLabel, _providerBox,
            anthropicLabel, _anthropicKeyBox,
            openAiLabel, _openAiKeyBox,
            showCheck, saveBtn, cancelBtn
        ]);
    }
}
