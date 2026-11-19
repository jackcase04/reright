using System;
using System.Drawing.Text;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using ReRight.Core.Formatters;
using ReRight.UI;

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
        Controls.Add(FormattingInfo());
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

    private Button FormattingInfo()
    {
        Button button = new Button();
        button.Text = "Formatting Info";
        button.Width = 120;
        button.Left = 90;
        button.Top = 90;
        button.Click += FormattingInfo;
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

    private void FormattingInfo(object sender, EventArgs e)
    {
        FormattingInfo form = new FormattingInfo();
        form.Show();
    }
}
