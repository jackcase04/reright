using System;
using System.IO;
using System.Windows.Forms;
using Word = Microsoft.Office.Interop.Word;

public class MainForm : Form
{
    private Word.Document document;

    public MainForm()
    {
        Text = "Word Connector";
        Width = 300;
        Height = 150;

        Controls.Add(CreateConnectButton());
        Controls.Add(CreateAddHeaderButton());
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

    private void OpenWordDocument(object sender, EventArgs e)
    {
        var wordApp = new Word.Application();
        wordApp.Visible = true;

        document = wordApp.Documents.Open(Path.Combine(Directory.GetCurrentDirectory(), "testdocs/Test document.docx"));

        // This is just for now so that you can see the document being edited when you press the button
        Word.HeaderFooter header = document.Sections[1].Headers[Word.WdHeaderFooterIndex.wdHeaderFooterPrimary];
        header.Range.Text = "";
    }

    private void AddHeader(object sender, EventArgs e)
    {
        Word.HeaderFooter header = document.Sections[1].Headers[Word.WdHeaderFooterIndex.wdHeaderFooterPrimary];
        header.Range.Text = "CUI";

        document.Save();
    }
}