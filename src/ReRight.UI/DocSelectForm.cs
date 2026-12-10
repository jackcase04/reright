using ReRight.Core.Formatters;
using ReRight.Core.Services;
using ReRight.UI;
using System;
using System.Web.UI.Design;
using System.Windows.Forms;
using static MaterialSkin.MaterialSkinManager; 
using WordInterop = Microsoft.Office.Interop.Word;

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

    private readonly DocumentSelector documentSelector = new DocumentSelector();
    private WordInterop.Application word;

    public DocSelectForm(INavigator navigator, WordInterop.Application word)
    {
      
        this.navigator = navigator;
        this.word = word; 
        formatter = new WordCuiFormatter(word);


        Text = "ReRight | Word Connector";

        //Page elements
        TableLayoutPanel grid = UiFactory.Grid(GridCols, GridRows);
        grid.Padding = new Padding(PagePadding);
        grid.RowStyles[SpacerRow] = new RowStyle(SizeType.Percent, 20f);
        grid.RowStyles[ButtonRow] = new RowStyle(SizeType.Percent, 80f);

        Label title = UiFactory.Heading("Open a Document to Edit:", fontType.H5);
        grid.Controls.Add(title, 0, TitleRow);

        FlowLayoutPanel buttonPanel = UiFactory.FlowPanel();
        buttonPanel.Controls.Add(UiFactory.PrimaryBtn("Open Document", OpenDocumentBtn_Clicked));
        grid.Controls.Add(buttonPanel, 0, ButtonRow);

        Controls.Add(grid);


    }


    private void OpenDocumentBtn_Clicked(object sender, EventArgs e)
    {
        string documentPath = documentSelector.OpenWordDocument(formatter, word);
        if (!string.IsNullOrEmpty(documentPath))
        {
            navigator.NavigateTo(new FormattingInfoForm(navigator, formatter, documentPath));
        }

    }


}