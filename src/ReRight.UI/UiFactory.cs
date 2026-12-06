using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Drawing;
using System.Windows.Forms;

//Place to hold all the styles. Like a css file...
namespace ReRight.UI
{
    internal static class UiFactory
    {

        //Layout settings
        private const int Spacing = 16; //Space around each element
        private const int AppBoxWidth = 220;
        private const int AppBoxHeight = 120;
        private const int BtnWidth = 110;
        private const int BtnHeight = 36; 


        public static void ApplyTheme(MaterialForm form)
        {
            var skin = MaterialSkinManager.Instance;
            skin.AddFormToManage(form);
            skin.Theme = MaterialSkinManager.Themes.LIGHT;
            skin.ColorScheme = new ColorScheme(
                (Primary)0x0F084B, //Primary - Midnight Violet
                (Primary)0x0D0221, //Dark primary - Deep Twilight
                (Primary)0xC2E7D9, //Light primary - Frozen Water
                (Accent)0x26408B, //Accent - French Blue
                TextShade.WHITE);
        }

        public static TableLayoutPanel Grid(int col, int row)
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

        public static FlowLayoutPanel FlowPanel()
        {
            FlowLayoutPanel panel = new FlowLayoutPanel();
            panel.AutoSize = true; //Shrinks to fit the cards, so Anchor can center it. 
            panel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel.Anchor = AnchorStyles.Top; //Top of cell, center horizontally. 
            panel.FlowDirection = FlowDirection.LeftToRight;
            panel.WrapContents = true;
            return panel;
        }


        //Form Objects
        public static MaterialLabel Heading(String text, MaterialSkinManager.fontType size)
        {
            MaterialLabel label = new MaterialLabel();
            label.Text = text;
            label.FontType = size;
            label.AutoSize = true;
            label.Anchor = AnchorStyles.None;
            label.Margin = new Padding(Spacing, 0, Spacing, Spacing * 2);
            return label;

        }

        public static MaterialCard AppCard(string name, EventHandler onConnect)
        {
            MaterialCard card = new MaterialCard();
            card.Width = AppBoxWidth;
            card.Height = AppBoxHeight;
            card.Anchor = AnchorStyles.Top;
            card.Margin = new Padding(Spacing);

            MaterialLabel label = new MaterialLabel { Text = name, AutoSize = true, Left = 16, Top = 14 };

            MaterialButton btn = new MaterialButton();
            btn.Text = "Connect";
            btn.AutoSize = false; // Otherwise it ignores Width/Height
            btn.UseAccentColor = true;
            btn.Size = new Size(BtnWidth, 36);
            btn.Left = (card.Width - btn.Width) / 2;
            btn.Top = (card.Height - btn.Height) / 2 + 20;
            btn.Click += onConnect;

            card.Controls.Add(label);
            card.Controls.Add(btn);
            return card;
        }

        public static MaterialButton PrimaryBtn(String text, EventHandler onClick)
        {
            MaterialButton btn = new MaterialButton();
            btn.Text = text;
            btn.Type = MaterialButton.MaterialButtonType.Contained;
            btn.HighEmphasis = true;
            btn.UseAccentColor = true;
            btn.AutoSize = false;
            btn.Size = new Size(BtnWidth, BtnHeight);
            btn.Margin = new Padding(Spacing);
            btn.Anchor = AnchorStyles.None;
            btn.Click += onClick;
            return btn;
        }

    }
}
