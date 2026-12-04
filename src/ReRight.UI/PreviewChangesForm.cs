using System;
using System.Drawing;
using System.Windows.Forms;

public class PreviewChangesForm : Form
{
    private readonly Action acceptChanges;
    private readonly Action denyChanges;
    private bool changesHandled;

    public PreviewChangesForm(string documentName, Action acceptChanges, Action denyChanges)
    {
        this.acceptChanges = acceptChanges ?? throw new ArgumentNullException(nameof(acceptChanges));
        this.denyChanges = denyChanges ?? throw new ArgumentNullException(nameof(denyChanges));

        Text = "Preview Changes";
        Width = 560;
        Height = 360;
        StartPosition = FormStartPosition.CenterParent;

        Controls.Add(CreateFileActionsPanel());
        Controls.Add(CreateDocumentBanner(documentName));
        Controls.Add(CreatePreviewPanel());
        FormClosed += HandleFormClosed;
    }

    private FlowLayoutPanel CreateFileActionsPanel()
    {
        FlowLayoutPanel panel = new FlowLayoutPanel();
        panel.Dock = DockStyle.Top;
        panel.Height = 45;
        panel.Padding = new Padding(12, 8, 0, 0);

        panel.Controls.Add(CreateActionButton("Open"));
        panel.Controls.Add(CreateActionButton("Load"));
        panel.Controls.Add(CreateActionButton("Save"));

        return panel;
    }

    private Button CreateActionButton(string text)
    {
        Button button = new Button();
        button.Text = text;
        button.Width = 75;
        button.Height = 28;
        button.Click += ShowTemporaryMessage;
        return button;
    }

    private Panel CreateDocumentBanner(string documentName)
    {
        Panel panel = new Panel();
        panel.Dock = DockStyle.Top;
        panel.Height = 58;
        panel.BackColor = Color.FromArgb(43, 87, 154);

        Label currentlyEditing = new Label();
        currentlyEditing.Text = "Currently Editing:";
        currentlyEditing.ForeColor = Color.White;
        currentlyEditing.AutoSize = true;
        currentlyEditing.Left = 15;
        currentlyEditing.Top = 20;

        Label fileName = new Label();
        fileName.Text = string.IsNullOrWhiteSpace(documentName) ? "Untitled document" : documentName;
        fileName.ForeColor = Color.White;
        fileName.AutoSize = true;
        fileName.Left = 380;
        fileName.Top = 20;

        panel.Controls.Add(currentlyEditing);
        panel.Controls.Add(fileName);
        return panel;
    }

    private Panel CreatePreviewPanel()
    {
        Panel panel = new Panel();
        panel.Dock = DockStyle.Fill;

        Label title = new Label();
        title.Text = "Preview Changes...";
        title.Font = new Font(Font.FontFamily, 18, FontStyle.Bold);
        title.AutoSize = true;
        title.Left = 175;
        title.Top = 45;

        Label subtitle = new Label();
        subtitle.Text = "View the changes in the Word Application.";
        subtitle.AutoSize = true;
        subtitle.Left = 145;
        subtitle.Top = 88;

        Button deny = new Button();
        deny.Text = "Deny";
        deny.Width = 90;
        deny.Left = 175;
        deny.Top = 140;
        deny.Click += DenyChanges;

        Button accept = new Button();
        accept.Text = "Accept";
        accept.Width = 90;
        accept.Left = 285;
        accept.Top = 140;
        accept.Click += AcceptChanges;

        panel.Controls.Add(title);
        panel.Controls.Add(subtitle);
        panel.Controls.Add(deny);
        panel.Controls.Add(accept);
        return panel;
    }

    private void ShowTemporaryMessage(object sender, EventArgs e)
    {
        MessageBox.Show(this, "This preview action is temporary and not connected yet.", "Prototype", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void DenyChanges(object sender, EventArgs e)
    {
        CompleteChanges(denyChanges);
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private void AcceptChanges(object sender, EventArgs e)
    {
        CompleteChanges(acceptChanges);
        DialogResult = DialogResult.OK;
        Close();
    }

    private void HandleFormClosed(object sender, FormClosedEventArgs e)
    {
        if (!changesHandled)
        {
            CompleteChanges(denyChanges);
        }
    }

    private void CompleteChanges(Action action)
    {
        if (changesHandled)
        {
            return;
        }

        changesHandled = true;
        action();
    }
}