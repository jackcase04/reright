using MaterialSkin.Controls;
using ReRight.Core.Services;
using System;
using System.Windows.Forms;
using static MaterialSkin.MaterialSkinManager;
using WordInterop = Microsoft.Office.Interop.Word;

namespace ReRight.UI
{
    public class OfficeSelectForm : ReRightForm
    {

        private readonly OfficeSelector selector = new OfficeSelector();
        private readonly INavigator navigator;
        private WordInterop.Application word;

        //Layout settings
        private const int PagePadding = 32; //Space |b| window edge and content

        //Grid shape
        private const int GridCols = 1;
        private const int GridRows = 4;
        private const int SpacerRow = 0;
        private const int TitleRow = 1;
        private const int AppRow = 2;
        private const int FooterRow = 3;

        //Constructor
        public OfficeSelectForm(INavigator navigator) {

            this.navigator = navigator;

            Text = "ReRight | Select Office Software";

            //Page elements
            TableLayoutPanel grid = UiFactory.Grid(GridCols, GridRows);
            grid.Padding = new Padding(PagePadding);
            grid.RowStyles[SpacerRow] = new RowStyle(SizeType.Percent, 20f);
            grid.RowStyles[AppRow] = new RowStyle(SizeType.Percent, 80f);
            
            Label title = UiFactory.Heading("Select an Office Application:", fontType.H5);
            grid.Controls.Add(title, 0, TitleRow);

            FlowLayoutPanel appPanel = UiFactory.FlowPanel();
            appPanel.Controls.Add(UiFactory.AppCard("Word", WordConnectBtn_Clicked));
            grid.Controls.Add(appPanel, 0, AppRow);

            MaterialButton quitBtn = UiFactory.PrimaryBtn("Quit", QuitBtn_Clicked);
            grid.Controls.Add(quitBtn, 0, FooterRow); 

            Controls.Add(grid);

        }

        //Event Handlers
        private void WordConnectBtn_Clicked(object sender, EventArgs e)
        {
            try
            {
                word = selector.ConnectToWord();
                word.Visible = true;
                // Open main form screen
                navigator.NavigateTo(new DocSelectForm(navigator, word));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error connecting to Word application: {0}", ex.ToString());
            }
        }

        private void QuitBtn_Clicked(object sender, EventArgs e)
        {
            Application.Exit();
        }


    }
}
