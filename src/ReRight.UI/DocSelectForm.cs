// change the name on this it's not accurate broski
using System;
using System.Runtime.Remoting.Channels;
using System.Windows.Forms;
using ReRight.Core.Formatters;
using WordInterop = Microsoft.Office.Interop.Word;
using ReRight.UI;

public class DocSelectForm : Form
{
    private readonly WordCuiFormatter formatter;

    public DocSelectForm(WordInterop.Application word)
    {
        formatter = new WordCuiFormatter(word);

        Text = "Word Connector";
        Width = 300;
        Height = 150;
        FormClosed += DocSelectForm_FormClosed;

        Controls.Add(CreateConnectButton());
        Controls.Add(CreateAddHeaderButton());
        Controls.Add(FormattingButton());
    }

    private Button CreateConnectButton()
    {
        Button button = new Button();
        button.Text = "Open Document";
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

    private void OpenWordDocument(object sender, EventArgs e)
    {
        //Old test document opening method
        // formatter.OpenDocument(Path.Combine(Directory.GetCurrentDirectory(), "testdocs/Test document.docx"));

        //New system for opening word document from file browser
        OpenFileDialog openFileDialog = new OpenFileDialog();
        openFileDialog.Filter = "Word Documents (*.docx)|*.docx";
        if (openFileDialog.ShowDialog() == DialogResult.OK)
        {
            formatter.OpenDocument(openFileDialog.FileName);
        }
    }

    private void AddHeader(object sender, EventArgs e)
    {
        formatter.AddHeader();
    }

    private void DocSelectForm_FormClosed(object sender, FormClosedEventArgs e)
    {
        Application.Exit();
    }

    private Button FormattingButton()
    {
        Button button = new Button();
        button.Text = "Format Document";
        button.Width = 120;
        button.Left = 75;
        button.Top = 75;
        button.Click += FormattingButton_Clicked;

        return button;
    }

    private void FormattingButton_Clicked(object sender, EventArgs e)
    {
        Form formattingForm = new FormattingInfo();
        formattingForm.Show();
    }
}
