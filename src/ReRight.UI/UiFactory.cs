using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Drawing;
using System.Linq;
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

        //Form-page settings
        public const int CardWidth = 520; 
        public const int CardPadding = 14;
        private const int FieldWidth = 300;
        private const int SmallBtnWidth = 120;

        //Form structure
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

            //Uncomment to see cell borders while adjusting the layout.
            //grid.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;

            return grid;
        }

        //Grid that can vertically scroll on page downsize.
        public static TableLayoutPanel ScrollingPageGrid(int rows, int padding = 32)
        {
            TableLayoutPanel grid = Grid(1, rows);
            grid.Dock = DockStyle.Top;
            grid.AutoSize = true;
            grid.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grid.Padding = new Padding(padding);
            return grid;
        }

        //Centered row of buttons
        public static FlowLayoutPanel ButtonRow(params MaterialButton[] buttons)
        {
            FlowLayoutPanel row = FlowPanel();
            row.WrapContents = false;
            foreach (MaterialButton btn in buttons)
            {
                btn.Margin = new Padding(Spacing);
                row.Controls.Add(btn);
            }
            return row;
        }

        //Panel to fit items nicely in a row with wrapping on page downsize
        public static FlowLayoutPanel FlowPanel()
        {
            FlowLayoutPanel panel = new FlowLayoutPanel();
            panel.AutoSize = true;
            panel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel.Anchor = AnchorStyles.Top; 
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
            StylePrimary(btn);
            btn.Size = new Size(BtnWidth, BtnHeight);
            btn.Margin = new Padding(Spacing);
            btn.Anchor = AnchorStyles.None;
            btn.Click += onClick;
            return btn;
        }

        public static MaterialButton SecondaryBtn(string text, EventHandler onClick)
        {
            MaterialButton btn = PrimaryBtn(text, onClick);
            StyleSecondary(btn);
            return btn;
        }

        //Button for adding elements on formatting form.
        public static MaterialButton AddBtn(EventHandler onClick, string text = "Add New")
        {
            MaterialButton btn = new MaterialButton();
            btn.Text = text;
            StyleAddBtn(btn);
            btn.Size = new Size(SmallBtnWidth, BtnHeight);
            btn.Margin = new Padding(0, Spacing / 4, 0, Spacing / 4);
            btn.Click += onClick;
            return btn;
        }

        //Button for removing elements on formatting form.
        public static MaterialButton RemoveBtn(EventHandler onClick)
        {
            MaterialButton btn = new MaterialButton();
            btn.Text = "Remove";
            btn.Type = MaterialButton.MaterialButtonType.Text;
            btn.HighEmphasis = false;
            btn.UseAccentColor = false;
            btn.AutoSize = true; //Sizes to fit the text.
            btn.Margin = new Padding(0);
            btn.Click += onClick;
            return btn;
        }

        //Button-specific styles that style buttons after they are created. These have to exist because the designer
        //was used for the formatting form instead of hard-coding things. Without these, the designer-made buttons
        //will have no styles.
        public static void StylePrimary(MaterialButton btn)
        {
            //The highEmphasis/UseAccentColor combination is what controls color. 
            //Admittedly, this is an odd quirk of MaterialSkin...
            btn.Type = MaterialButton.MaterialButtonType.Contained;
            btn.HighEmphasis = true; 
            btn.UseAccentColor = true;
            btn.AutoSize = false; //Keep size given by caller or designer.
        }

        public static void StyleSecondary(MaterialButton btn)
        {
            btn.Type = MaterialButton.MaterialButtonType.Outlined;
            btn.HighEmphasis = false;
            btn.UseAccentColor = false;
            btn.AutoSize = false;
        }

        public static void StyleAddBtn(MaterialButton btn)
        {
            btn.Type = MaterialButton.MaterialButtonType.Outlined;
            btn.HighEmphasis = true;
            btn.UseAccentColor = true;
            btn.AutoSize = false;
        }

        //For a pair of buttons that act like tabs: the selected one is filled, the other outlined.
        public static void SetSelected(MaterialButton btn, bool selected)
        {
            btn.Type = selected ? MaterialButton.MaterialButtonType.Contained : MaterialButton.MaterialButtonType.Outlined;
            btn.HighEmphasis = selected;
            btn.UseAccentColor = true;
            btn.AutoSize = false;
        }


        //Gives embedded page theme's background
        public static void StylePage(Form page)
        {
            page.BackColor = MaterialSkinManager.Instance.BackgroundColor;
        }


        //Card to hold a group of content.
        public static MaterialCard SectionCard()
        {
            MaterialCard card = new MaterialCard();
            StyleCard(card);
            return card;
        }

        public static void StyleCard(MaterialCard card)
        {
            card.AutoSize = true;
            card.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            card.MinimumSize = new Size(CardWidth, 0);
            card.Margin = new Padding(Spacing / 2);
        }

        public static MaterialLabel SectionTitle(string text)
        {
            MaterialLabel label = new MaterialLabel();
            label.Text = text;
            StyleSectionTitle(label);
            return label;
        }

        public static void StyleSectionTitle(MaterialLabel label)
        {
            label.FontType = MaterialSkinManager.fontType.Subtitle1;
            label.AutoSize = true;
        }

        //Small label placed above field with no hint
        public static MaterialLabel FieldLabel(string text)
        {
            MaterialLabel label = new MaterialLabel();
            label.Text = text;
            label.FontType = MaterialSkinManager.fontType.Body2;
            label.HighEmphasis = false; //Grey text
            label.AutoSize = true;
            label.Margin = new Padding(0, Spacing / 2, 0, 0);
            return label;
        }


        public static MaterialTextBox2 TextField(string hint, int width = FieldWidth)
        {
            MaterialTextBox2 box = new MaterialTextBox2();
            box.Hint = hint;
            box.UseTallSize = false; 
            box.Width = width;
            box.Margin = new Padding(0, Spacing / 4, Spacing / 2, Spacing / 4);
            return box;
        }

        //Dropdown to hold enum values. 
        public static MaterialComboBox Dropdown(Type enumType, string hint, int width = FieldWidth)
        {
            MaterialComboBox box = new MaterialComboBox();
            box.Items.AddRange(Enum.GetValues(enumType).Cast<object>().ToArray());
            StyleDropdown(box, hint);
            box.Width = width;
            box.Margin = new Padding(0, Spacing / 4, Spacing / 2, Spacing / 4);
            return box;
        }

        public static void StyleDropdown(MaterialComboBox box, string hint)
        {
            box.Hint = hint;
            box.UseTallSize = false;
            box.AutoResize = false;
            box.StartIndex = -1;
            box.SelectedIndex = -1;
        }

        //MaterialSkin does not have a date picker.
        public static DateTimePicker DateField(int width = FieldWidth)
        {
            DateTimePicker picker = new DateTimePicker();
            picker.Format = DateTimePickerFormat.Custom;
            picker.CustomFormat = "MM/dd/yyyy";
            picker.Width = width;
            picker.Margin = new Padding(0, Spacing / 4, 0, Spacing / 4);
            return picker;
        }


        //Layout helpers for dynamic content
        public static FlowLayoutPanel InputRow()
        {
            FlowLayoutPanel row = new FlowLayoutPanel();
            row.FlowDirection = FlowDirection.LeftToRight;
            row.WrapContents = false;
            row.AutoSize = true;
            row.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            row.Margin = new Padding(0);
            return row;
        }

        //Vertical stack of controls or rows.
        public static FlowLayoutPanel Stack()
        {
            FlowLayoutPanel stack = new FlowLayoutPanel();
            stack.FlowDirection = FlowDirection.TopDown;
            stack.WrapContents = false;
            stack.AutoSize = true;
            stack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            stack.Margin = new Padding(0);
            return stack;
        }

    }
}
