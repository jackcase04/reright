using ReRight.Core.Services;
using System;
using System.Collections.Generic;
using System.Drawing; 
using System.Windows.Forms;
using WordInterop = Microsoft.Office.Interop.Word;

namespace ReRight.UI
{
    public class OfficeSelectForm : Form
    {

        private readonly OfficeSelector selector = new OfficeSelector();
        private WordInterop.Application word;

        //Layout settings
        private const int PagePadding = 32; //Space |b| window edge and content
        private const int Spacing = 16; //Space around each element
        private const int AppBoxWidth = 220;
        private const int AppBoxHeight = 120;
        private const int BtnWidth = 110;
        private const int BtnHeight = 28;
        private const float TitleFontSize = 16f;

        //Grid shape
        private const int GridCols = 3;
        private const int GridRows = 4;
        private const int SpacerRow = 0;
        private const int TitleRow = 1;
        private const int AppRow = 2;
        private const int FooterRow = 3; 


        private FormWindowState lastState = FormWindowState.Maximized;

        public OfficeSelectForm() {

            Text = "ReRight | Select Office Software";
            //Screen dimension controls
            WindowState = FormWindowState.Maximized; //Application defaults to full screen.
            Resize += Form_RestoreDown; //Flexible resizing on restore down.

            TableLayoutPanel grid = CreateGrid(GridCols, GridRows);
            grid.Padding = new Padding(PagePadding);

            grid.RowStyles[SpacerRow] = new RowStyle(SizeType.Percent, 20f);
            grid.RowStyles[AppRow] = new RowStyle(SizeType.Percent, 80f);
            
            Label title = TitleLabel();
            grid.Controls.Add(title, 0, TitleRow);
            grid.SetColumnSpan(title, GridCols);

            //Word GroupBox
            Dictionary<string, int> word_color = new Dictionary<string, int>();
            word_color["red"] = 74; word_color["green"] = 129; word_color["blue"] = 205; 
            grid.Controls.Add(AppGroupBox("Word", WordConnectBtn_Clicked, word_color), 1, AppRow);
            //Excel, ppt, outlook next.

            grid.Controls.Add(QuitBtn(), 1, FooterRow);

            //TEMPORARY: Button to see formatting for testing. Remove later.
            grid.Controls.Add(FormattingInfoBtn(), 1, FooterRow);

            Controls.Add(grid);

        }

        //Form Structure
        private TableLayoutPanel CreateGrid(int col, int row)
        {
            TableLayoutPanel grid = new TableLayoutPanel();
            grid.Dock = DockStyle.Fill;
            grid.ColumnCount = col;
            grid.RowCount = row;
            for (int i = 0; i < col; i++)
            {
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, (100f / col)));
            }
            for (int i = 0; i < row; i++)
            {
                grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            //Uncomment to see the cell borders while adjusting the layout.
            //grid.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            
            return grid;
        }

        //Form Objects
        private Label TitleLabel()
        {
            Label label = new Label();
            label.Text = "Select an Office Application:";
            label.Font = new Font(Font.FontFamily, TitleFontSize, FontStyle.Bold);
            label.AutoSize = true; 
            label.Anchor = AnchorStyles.None; // None = Centered in cell
            label.Margin = new Padding(Spacing, 0, Spacing, Spacing * 2);

            return label; 
        }


        private GroupBox AppGroupBox(string name, EventHandler onConnect, Dictionary<string, int> rgb_color)
        {
            GroupBox group = new GroupBox();
            group.Text = name;
            group.Width = AppBoxWidth; 
            group.Height = AppBoxHeight;
            group.Anchor = AnchorStyles.Top; //Top only = top of cell, centered horizontally
            group.Margin = new Padding(Spacing);
            //group.BackColor = Color.FromArgb(rgb_color["red"], rgb_color["green"], rgb_color["blue"]);

            Button btn = new Button();
            btn.Text = "Connect";
            btn.Width = BtnWidth; 
            btn.Height = BtnHeight;
            btn.Click += onConnect;

            //Position btn manually 
            btn.Left = (group.Width - btn.Width) / 2; 
            btn.Top = (group.Height - btn.Height) / 2 + 30;

            group.Controls.Add(btn);

            return group;
        }

        private Button QuitBtn()
        {
            Button button = new Button();
            button.Text = "Quit";
            button.Width = BtnWidth;
            button.Height = BtnHeight;
            button.Anchor = AnchorStyles.Bottom; //Bottom of cell.
            button.Margin = new Padding(Spacing); 
            button.Click += QuitBtn_Clicked; 

            return button;
        }

        //TEMPORARY: Button to see formatting for testing. Remove later.
        private Button FormattingInfoBtn()
        {
            Button button = new Button();
            button.Text = "Formatting Info";
            button.Width = BtnWidth;
            button.Height = BtnHeight;
            button.Anchor = AnchorStyles.Bottom;
            button.Margin = new Padding(Spacing);
            button.Click += (sender, e) =>
            {
                FormattingInfo form = new FormattingInfo();
                form.ShowDialog();
            };

            return button;
        }

        //Event Handlers
        private void WordConnectBtn_Clicked(object sender, EventArgs e)
        {
            try
            {
                word = selector.ConnectToWord();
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


        private void Form_RestoreDown(object sender, EventArgs e)
        {
            //Check if resized. (This check must be here, or there will be an infinite resize loop.) 
            if (WindowState == FormWindowState.Normal && lastState == FormWindowState.Maximized)
            {
                //Get physical screen dimensions
                var screenWidth = Screen.PrimaryScreen.Bounds.Width;
                var screenHeight = Screen.PrimaryScreen.Bounds.Height;

                //Compute target size
                Width = (int)(screenWidth * 0.60);
                Height = (int)(screenHeight * 0.60);

                //Center window on screen after resizing
                Left = (screenWidth - Width) / 2;
                Top = (screenHeight - Height) / 2;
            }

            lastState = WindowState;
        }

    }
}
