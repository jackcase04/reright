using System;
using System.IO;
using System.Windows.Forms;
using ReRight.Core.Formatters;

public class MainForm : Form
{
    private readonly WordCuiFormatter formatter = new WordCuiFormatter();

    public MainForm()
    {
        Text = "Word Connector";
        Width = 300;
        Height = 150;

        Controls.Add(CreateConnectButton());
        Controls.Add(CreateAddHeaderButton());
        Controls.Add(CreatePreviewChangesButton());
    }

    private Button CreateConnectButton()
    {
        Button button = new Button();
        button.Text = "Connect to Test Doc";
        button.Width = 120;
        button.Left = 30;
        button.Top = 50;
        button.Click += OpenWordDocument;

        return button;
    }

    private Button CreateAddHeaderButton()
    {
        Button button = new Button();
        button.Text = "Add CUI to header";
        button.Width = 120;
        button.Left = 150;
        button.Top = 50;
        button.Click += AddHeader;

        return button;
    }

    private Button CreatePreviewChangesButton()
    {
        Button button = new Button();
        button.Text = "Preview Changes";
        button.Width = 240;
        button.Left = 30;
        button.Top = 90;
        button.Click += OpenPreviewChanges;

        return button;
    }

    private void OpenWordDocument(object sender, EventArgs e)
    {
        formatter.OpenDocument(Path.Combine(Directory.GetCurrentDirectory(), "testdocs/Test document.docx"));
    }

    private void AddHeader(object sender, EventArgs e)
    {
        formatter.AddHeader();
    }

    private void OpenPreviewChanges(object sender, EventArgs e)
    {
        OpenWordDocument(sender, e);
        formatter.PreviewSampleFormatting();

        using (PreviewChangesForm previewForm = new PreviewChangesForm(
            "Test document.docx",
            formatter.AcceptChanges,
            formatter.DenyChanges))
        {
            previewForm.ShowDialog(this);
        }
    }
}
