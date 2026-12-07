// change the name on this it's not accurate broski
using System;
using System.Runtime.Remoting.Channels;
using System.Windows.Forms;
using ReRight.Core.Formatters;
using WordInterop = Microsoft.Office.Interop.Word;
using ReRight.UI;
using MaterialSkin.Controls;
using static MaterialSkin.MaterialSkinManager; 

public class DocSelectForm : Form
{
    private readonly WordCuiFormatter formatter;
    private readonly INavigator navigator;

    //Layout settings
    private const int PagePadding = 32; 

    //Grid 
    private const int GridCols = 1;
    private const int GridRows = 4;
    private const int SpacerRow = 0;
    private const int TitleRow = 1; 
    private const int ButtonRow = 2;
    private const int FooterRow = 3;

    public DocSelectForm(INavigator navigator, WordInterop.Application word)
    {
        this.navigator = navigator;
        formatter = new WordCuiFormatter(word);

        Text = "ReRight | Word Connector";
        //Width = 300; See what this does
        //Height = 150;

        //Controls.Add(CreateConnectButton());

        //New Styles
        //TableLayoutPanel grid = UiFactory.Grid(GridCols, GridRows);
        //grid.Padding = new Padding(PagePadding);
        //grid.RowStyles[SpacerRow] = new RowStyle(SizeType.Percent, 20f);
        //grid.RowStyles[ButtonRow] = new RowStyle(SizeType.Percent, 80f);

        //Label title = UiFactory.Heading("Choose a Word Document: ", fontType.H5);
        //grid.Controls.Add(title, 0, TitleRow);

        //FlowLayoutPanel buttonPanel = UiFactory.FlowPanel();
        //buttonPanel.Controls.Add(UiFactory.PrimaryBtn("Open Document", OpenWordDocument)); 
        //grid.Controls.Add(buttonPanel, 0 , ButtonRow);


        //MaterialButton quitBtn = UiFactory.PrimaryBtn("Testing", OpenWordDocument);
        //grid.Controls.Add(quitBtn, 0, ButtonRow);


        //Page elements
        TableLayoutPanel grid = UiFactory.Grid(GridCols, GridRows);
        grid.Padding = new Padding(PagePadding);
        grid.RowStyles[SpacerRow] = new RowStyle(SizeType.Percent, 20f);
        grid.RowStyles[ButtonRow] = new RowStyle(SizeType.Percent, 80f);

        Label title = UiFactory.Heading("Open a Document to Edit:", fontType.H5);
        grid.Controls.Add(title, 0, TitleRow);

        FlowLayoutPanel buttonPanel = UiFactory.FlowPanel();
        buttonPanel.Controls.Add(UiFactory.PrimaryBtn("Open Document", OpenWordDocument));
        grid.Controls.Add(buttonPanel, 0, ButtonRow);

        //MaterialButton quitBtn = UiFactory.PrimaryBtn("Quit", OpenWordDocument);
        //grid.Controls.Add(quitBtn, 0, FooterRow);

        Controls.Add(grid);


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
            navigator.NavigateTo(new FormattingInfoForm(navigator));
        }
    }

    private void AddHeader(object sender, EventArgs e)
    {
        formatter.AddHeader();
    }
}
