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
    private readonly INavigator navigator;

    public DocSelectForm(INavigator navigator, WordInterop.Application word)
    {
        this.navigator = navigator;
        formatter = new WordCuiFormatter(word);

        Text = "Word Connector";
        Width = 300;
        Height = 150;

        Controls.Add(CreateConnectButton());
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

            //automatically open formatting form
            navigator.NavigateTo(new FormattingInfoForm(navigator, formatter, openFileDialog.FileName));
        }
    }

    private void AddHeader(object sender, EventArgs e)
    {
        formatter.AddHeader();
    }
}