using Microsoft.Office.Interop.Word;
using ReRight.Core.Enums;
using ReRight.Core.Models;
using ReRight.Core.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using SavedFormattingInformation = ReRight.Core.Models.FormattingInfo;

namespace ReRight.UI
{
    public partial class FormattingInfoForm : Form
    {
        private FlowLayoutPanel statementDetailsPanel;
        private string activeButton = string.Empty;
        private FlowLayoutPanel sectionFlowPanel;
        private FlowLayoutPanel disseminationDetailsPanel;
        private readonly INavigator navigator;

        //Keeps track of required information
        private List<Control> reqInfo = new List<Control>();
        private List<Control> sectionReqInfo = new List<Control>();

        //Hold inputted information
        private List<TextBox> officeText = new List<TextBox>();
        private List<ComboBox> categoryBox = new List<ComboBox>();
        private ComboBox limitedCategoryBox;
        private List<TextBox> authorizedText = new List<TextBox>();
        private List<ComboBox> countryBox = new List<ComboBox>();
        private ComboBox statementComboBox;
        private TextBox reasonText;
        private DateTimePicker determinationDate;
        private TextBox controllingText;
        private TextBox pocBox;

        /* private List<Control> acronymReq = new List<Control>();
         private List<Control> dodReq = new List<Control>();
         private List<Control> cuiReq = new List<Control>();
         private List<Control> pocReq = new List<Control>();
        */

        JSONHandler json = new JSONHandler(); // Serializes and Unserializes JSON for saving and loading

        //Constructor
        public FormattingInfoForm(INavigator navigator)
        {
            InitializeComponent();
            this.navigator = navigator;
            Text = "ReRight | Formatting Information";

            Panel portionMarkingPanel = new Panel();
            portionMarkingPanel.AutoSize = true;
            portionMarkingPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            portionMarkingPanel.Width = 450;
            portionMarkingPanel.BorderStyle = BorderStyle.FixedSingle;

            flowLayoutPanel2.Controls.Add(portionMarkingPanel);

            Label portionlabel = new Label();
            portionlabel.Text = "Portion Marking";
            portionlabel.AutoSize = true;
            portionMarkingPanel.Controls.Add(portionlabel);

            //Checkbox is visible but currently unusable; this made an ambiguous reference error, so I had to specify
            System.Windows.Forms.CheckBox portionCheckBox = new System.Windows.Forms.CheckBox();
            portionCheckBox.AutoSize = true;
            portionCheckBox.Location = new System.Drawing.Point(120);
            portionCheckBox.Enabled = false;

            portionMarkingPanel.Controls.Add(portionCheckBox);

            flowLayoutPanel2.Controls.Add(portionMarkingPanel);
            flowLayoutPanel2.Controls.SetChildIndex(portionMarkingPanel, 0);

            sectionFlowPanel = new FlowLayoutPanel();
            sectionFlowPanel.AutoSize = true;
            sectionFlowPanel.FlowDirection = FlowDirection.TopDown;
            sectionFlowPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            sectionFlowPanel.AutoScroll = true;
            sectionFlowPanel.WrapContents = false;
            sectionFlowPanel.Width = 500;

            flowLayoutPanel2.Controls.Add(sectionFlowPanel);

            flowLayoutPanel2.AutoScroll = true;
            flowLayoutPanel2.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel2.WrapContents = false;
            flowLayoutPanel2.AutoSize = false;

            //Preview changes button, need to rename
            button6.Enabled = false;
            button6.BackColor = Color.Gray;

            flowLayoutPanel2.Controls.Add(sectionFlowPanel);
            AddPOC();

            comboBox1.SelectedIndexChanged += (s, e) =>
            {
                UpdatePreviewChanges();
            };

            UpdatePreviewChanges();

            json.Set(CollectFormattingData());
        }

        //Saves entered information into FormattingInfo to be passed on, can be accessed by others
        public SavedFormattingInformation CollectFormattingData()
        {
            SavedFormattingInformation data = new SavedFormattingInformation();

            data.Acronym = comboBox1.Text;
            data.POC = pocBox.Text.Trim();

            //office names
            foreach (TextBox box in officeText)
            {
                data.OfficeSendingDoc.Add(box.Text.Trim());
            }

            //cui categories
            foreach (ComboBox box in categoryBox)
            {
                if (box.SelectedIndex != -1)
                {
                    data.CuiCategories.Add((CuiCategory)box.SelectedItem);
                }
            }

            //limited dissemination info
            if (activeButton == "Limited")
            {
                if (limitedCategoryBox != null && limitedCategoryBox.SelectedIndex != -1)
                {
                    data.LimitedDissemCategory = (LimitedDissemCategory)limitedCategoryBox.SelectedItem;

                    if (data.LimitedDissemCategory == LimitedDissemCategory.DL_ONLY)
                    {
                        data.OrganizationsAuthorized = new List<string>(); //check if ok

                        foreach (TextBox box in authorizedText)
                        {
                            data.OrganizationsAuthorized.Add(box.Text.Trim());
                        }
                    }

                    if (data.LimitedDissemCategory == LimitedDissemCategory.REL_TO)
                    {
                        data.CountryCodes = new List<CountryCode>();

                        foreach (ComboBox box in countryBox)
                        {
                            if (box.SelectedIndex != -1)
                            {
                                data.CountryCodes.Add((CountryCode)box.SelectedItem);
                            }
                        }
                    }
                }
            }

            //distribution info
            else if (activeButton == "Distribution")
            {
                if (statementComboBox != null && statementComboBox.SelectedIndex != -1)
                {
                    data.DistributionStatementType = (DistributionStatementType)statementComboBox.SelectedItem;

                    if (reasonText != null)
                    {
                        data.DistributionReason = reasonText.Text.Trim();
                    }

                    if (determinationDate != null)
                    {
                        data.DateOfDetermination = determinationDate.Value.Date;
                    }

                    if (controllingText != null)
                    {
                        data.ControllingDoDOffice = controllingText.Text.Trim();
                    }
                }
            }

            return data;

        }

        private void ClearStorage() // Clear all fields
        {
            // Clear dynamic control references
            officeText.Clear();
            categoryBox.Clear();
            authorizedText.Clear();
            countryBox.Clear();
            reqInfo.Clear();
            sectionReqInfo.Clear();

            // Reset fields
            limitedCategoryBox = null;
            statementComboBox = null;
            reasonText = null;
            determinationDate = null;
            controllingText = null;
            activeButton = string.Empty;
            pocBox.Text = null;

            // Clear UI components
            flowLayoutPanel3.Controls.Clear();
            flowLayoutPanel4.Controls.Clear();
            sectionFlowPanel.Controls.Clear();
            if (disseminationDetailsPanel != null)
            disseminationDetailsPanel.Controls.Clear();

            // Reset main panel states
            UpdatePreviewChanges();
        }

        private void AddOfficeNameBox(string Text = null)
        {
            FlowLayoutPanel namePanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false,
                Margin = new Padding(5)
            };

            Label nameLabel = new Label();
            nameLabel.Text = "Office Name";
            nameLabel.AutoSize = true;
            nameLabel.Margin = new Padding(5);

            TextBox nameBox = new TextBox();
            nameBox.Width = 200;
            nameBox.Margin = new Padding(5);
            nameBox.Text = Text;

            officeText.Add(nameBox);

            reqInfo.Add(nameBox);

            nameBox.TextChanged += (s, args) =>
            {
                UpdatePreviewChanges();
            };

            Button ridButton = new Button();
            ridButton.Text = "X";
            ridButton.AutoSize = true;

            ridButton.Click += (s2, args2) =>
            {
                officeText.Remove(nameBox);
                reqInfo.Remove(nameBox);

                flowLayoutPanel3.Controls.Remove(namePanel);
                namePanel.Dispose();

                UpdatePreviewChanges();
            };

            namePanel.Controls.Add(nameLabel);
            namePanel.Controls.Add(nameBox);
            namePanel.Controls.Add(ridButton);

            flowLayoutPanel3.Controls.Add(namePanel);

            UpdatePreviewChanges();
        }

        private void AddCategoryBox(int Index = -1)
        {
            FlowLayoutPanel catPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false,
                Margin = new Padding(5)
            };

            Label catLabel = new Label
            {
                Text = "Category",
                AutoSize = true,
                Margin = new Padding(5)
            };

            ComboBox catBox = new ComboBox
            {
                Width = 200,
                Margin = new Padding(5),
                DataSource = Enum.GetValues(typeof(CuiCategory)),
                SelectedIndex = -1
            };

            categoryBox.Add(catBox);

            reqInfo.Add(catBox);

            catBox.SelectedIndexChanged += (s, args) =>
            {
                UpdatePreviewChanges();
            };

            Button ridButton = new Button();
            ridButton.Text = "X";
            ridButton.AutoSize = true;

            ridButton.Click += (s2, args2) =>
            {
                categoryBox.Remove(catBox);
                reqInfo.Remove(catBox);

                flowLayoutPanel4.Controls.Remove(catPanel);
                catPanel.Dispose();

                if (flowLayoutPanel4.Controls.Count == 0)
                {
                    flowLayoutPanel4.Visible = false;
                }

                UpdatePreviewChanges();
            };

            catPanel.Controls.Add(catLabel);
            catPanel.Controls.Add(catBox);
            catPanel.Controls.Add(ridButton);

            flowLayoutPanel4.Controls.Add(catPanel);

            flowLayoutPanel4.Visible = true;


            int maxIndex = catBox.Items.Count - 1;
            catBox.SelectedIndex = Index == -1 ? -1 : Math.Min(Index, maxIndex);

            UpdatePreviewChanges();
        }
        private IEnumerable<Control> GetAllControls(Control root)
        {
            foreach (Control control in root.Controls)
            {
                yield return control;

                foreach (Control child in GetAllControls(control))
                {
                    yield return child;
                }
            }
        }

        private void SelectLimitedDissemination(int Index = -1)
        {
            if (activeButton == "Limited")
                return;

            activeButton = "Limited";

            //Clear previous storage
            limitedCategoryBox = null;
            authorizedText.Clear();
            countryBox.Clear();
            statementComboBox = null;
            reasonText = null;
            determinationDate = null;
            controllingText = null;

            sectionFlowPanel.Controls.Clear();
            sectionReqInfo.Clear();

            Label categoryLabel = new Label();
            categoryLabel.Text = "Limited Dissemination Category";
            categoryLabel.AutoSize = true;

            ComboBox categoryBox = new ComboBox();
            categoryBox.DataSource = Enum.GetValues(typeof(LimitedDissemCategory));

            limitedCategoryBox = categoryBox;

            sectionReqInfo.Add(categoryBox);          

            disseminationDetailsPanel = new FlowLayoutPanel();
            disseminationDetailsPanel.FlowDirection = FlowDirection.TopDown;
            disseminationDetailsPanel.AutoSize = true;
            disseminationDetailsPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            disseminationDetailsPanel.WrapContents = false;
            disseminationDetailsPanel.Width = 450;
            disseminationDetailsPanel.Height = 350;
            disseminationDetailsPanel.AutoScroll = false; //may be altered

            //Used to associate separate ComboBoxes with their own FlowLayoutPanel
            categoryBox.Tag = disseminationDetailsPanel;

            sectionFlowPanel.Controls.Add(categoryLabel);
            sectionFlowPanel.Controls.Add(categoryBox);
            sectionFlowPanel.Controls.Add(disseminationDetailsPanel);

            categoryBox.SelectedIndexChanged += CategoryBox_SelectedIndexChanged;

            int maxIndex = categoryBox.Items.Count - 1;
            categoryBox.SelectedIndex = Index == -1 ? 0 : Math.Min(Index, maxIndex);

            UpdatePreviewChanges();
        }

        private void AddOrganizationAuthorized(string Text = null)
        {
            ComboBox categoryBox = GetAllControls(this)
            .OfType<ComboBox>()
            .FirstOrDefault(cb => cb.Tag is FlowLayoutPanel);

            FlowLayoutPanel detailsPanel = categoryBox?.Tag as FlowLayoutPanel;

            FlowLayoutPanel namePanel = new FlowLayoutPanel();
            namePanel.FlowDirection = FlowDirection.LeftToRight;
            namePanel.AutoSize = true;
            namePanel.WrapContents = false;
            namePanel.Width = 400;
            namePanel.Height = 40;

            Label newLabel3 = new Label();
            newLabel3.Text = "Name";
            newLabel3.AutoSize = true;

            TextBox newTextBox = new TextBox();
            newTextBox.Text = Text;
            newTextBox.Width = 200;

            authorizedText.Add(newTextBox);

            sectionReqInfo.Add(newTextBox);

            newTextBox.TextChanged += (s2, args2) =>
            {
                UpdatePreviewChanges();
            };

            Button xButton = new Button();
            xButton.Text = "X";
            xButton.AutoSize = true;

            xButton.Click += (s2, args2) =>
            {
                authorizedText.Remove(newTextBox);
                sectionReqInfo.Remove(newTextBox);

                detailsPanel.Controls.Remove(namePanel);
                namePanel.Dispose();

                UpdatePreviewChanges();
            };

            namePanel.Controls.Add(newLabel3);
            namePanel.Controls.Add(newTextBox);
            namePanel.Controls.Add(xButton);

            detailsPanel.Controls.Add(namePanel);

            UpdatePreviewChanges();

        }

        private void AddCountryCode(int Index = -1)
        {

            ComboBox categoryBox = GetAllControls(this)
            .OfType<ComboBox>()
            .FirstOrDefault(cb => cb.Tag is FlowLayoutPanel);

            FlowLayoutPanel detailsPanel = categoryBox?.Tag as FlowLayoutPanel;

            FlowLayoutPanel countryPanel = new FlowLayoutPanel();
            countryPanel.FlowDirection = FlowDirection.LeftToRight;
            countryPanel.AutoSize = true;
            countryPanel.WrapContents = false;
            countryPanel.Width = 400;
            countryPanel.Height = 40;

            Label newLabel4 = new Label();
            newLabel4.Text = "Country Code";
            newLabel4.AutoSize = true;

            ComboBox newComboBox = new ComboBox();
            newComboBox.DataSource = Enum.GetValues(typeof(CountryCode));

            countryBox.Add(newComboBox);

            sectionReqInfo.Add(newComboBox);

            newComboBox.SelectedIndexChanged += (s2, args2) =>
            {
                UpdatePreviewChanges();
            };

            Button ridButton = new Button();
            ridButton.Text = "X";

            ridButton.Click += (s2, args2) =>
            {
                countryBox.Remove(newComboBox);
                sectionReqInfo.Remove(newComboBox);

                detailsPanel.Controls.Remove(countryPanel);
                countryPanel.Dispose();

                UpdatePreviewChanges();
            };

            countryPanel.Controls.Add(newLabel4);
            countryPanel.Controls.Add(newComboBox);
            countryPanel.Controls.Add(ridButton);

            detailsPanel.Controls.Add(countryPanel);

            

            newComboBox.SelectedIndex = -1;
            newComboBox.Text = "Select One";

            int maxIndex = newComboBox.Items.Count - 1;
            newComboBox.SelectedIndex = Index == -1 ? 0 : Math.Min(Index, maxIndex);

            UpdatePreviewChanges();
        }

        private void AddDistributionStatement(int Index = -1)
        {
            if (activeButton == "Distribution")
                return;

            activeButton = "Distribution";

            //Clear previous storage
            limitedCategoryBox = null;
            authorizedText.Clear();
            countryBox.Clear();
            statementComboBox = null;
            reasonText = null;
            determinationDate = null;
            controllingText = null;

            sectionFlowPanel.Controls.Clear();
            sectionReqInfo.Clear();

            Label statementLabel = new Label();
            statementLabel.Text = "Distribution Statement Type";
            statementLabel.AutoSize = true;

            ComboBox statementBox = new ComboBox();
            statementBox.DataSource = Enum.GetValues(typeof(DistributionStatementType));

            statementComboBox = statementBox;

            sectionReqInfo.Add(statementBox);

            sectionFlowPanel.Controls.Add(statementLabel);
            sectionFlowPanel.Controls.Add(statementBox);

            statementDetailsPanel = new FlowLayoutPanel();
            statementDetailsPanel.AutoSize = true;
            statementDetailsPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            statementDetailsPanel.FlowDirection = FlowDirection.TopDown;
            statementDetailsPanel.WrapContents = false;
            statementDetailsPanel.Width = 350;

            sectionFlowPanel.Controls.Add(statementDetailsPanel);

            statementBox.SelectedIndex = -1;
            statementBox.Text = "Select One";
            statementBox.SelectedIndexChanged += StatementBox_SelectedIndexChanged;

            int maxIndex = statementBox.Items.Count - 1;
            statementBox.SelectedIndex = Index == -1 ? 0 : Math.Min(Index, maxIndex);

            UpdatePreviewChanges();
        }

        private void AddDistributionStatementB_E(string Reason = null, DateTime? date = null, string DoDOffice = null)
        {
            Label nameLabel = new Label
            {
                Text = "Reason",
                AutoSize = true
            };

            TextBox nameBox = new TextBox
            {
                Width = 200,
                Text = Reason
            };

            reasonText = nameBox;

            sectionReqInfo.Add(nameBox);

            nameBox.TextChanged += (s, args) =>
            {
                UpdatePreviewChanges();
            };

            statementDetailsPanel.Controls.Add(nameLabel);
            statementDetailsPanel.Controls.Add(nameBox);

            Label dateLabel = new Label
            {
                Text = "Date of Determination",
                AutoSize = true
            };

            DateTimePicker datePicker = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "MM/dd/yyyy",
                Width = 200,
                Height = 30,
                Value = date ?? DateTime.Today,
            };

            determinationDate = datePicker;

            statementDetailsPanel.Controls.Add(dateLabel);
            statementDetailsPanel.Controls.Add(datePicker);

            Label controllingLabel = new Label
            {
                Text = "Controlling DoD Office",
                AutoSize = true
            };

            TextBox controllingBox = new TextBox
            {
                Width = 200,
                Text = DoDOffice
            };

            controllingText = controllingBox;

            sectionReqInfo.Add(controllingBox);

            controllingBox.TextChanged += (s, args) =>
            {
                UpdatePreviewChanges();
            };

            statementDetailsPanel.Controls.Add(controllingLabel);
            statementDetailsPanel.Controls.Add(controllingBox);
        }

        private void AddDistributionStatementF(DateTime? date = null, string DoDOffice = null)
        {
            Label fDateLabel = new Label
            {
                Text = "Date of Determination",
                AutoSize = true
            };

            DateTimePicker fDatePicker = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "MM/dd/yyyy",
                Width = 200,
                Height = 30,
                Value = date ?? DateTime.Today
            };

            determinationDate = fDatePicker;

            statementDetailsPanel.Controls.Add(fDateLabel);
            statementDetailsPanel.Controls.Add(fDatePicker);

            Label fOfficeLabel = new Label
            {
                Text = "Controlling DoD Office",
                AutoSize = true
            };

            TextBox fOfficeBox = new TextBox()
            {
                Text = DoDOffice
            };

            controllingText = fOfficeBox;

            sectionReqInfo.Add(fOfficeBox);

            fOfficeBox.TextChanged += (s, args) =>
            {
                UpdatePreviewChanges();
            };

            statementDetailsPanel.Controls.Add(fOfficeLabel);
            statementDetailsPanel.Controls.Add(fOfficeBox);
        }

        private void AddPOC()
        {
            //Made it's own panel to keep it from sticking to the bottom of the form
            FlowLayoutPanel pocPanel = new FlowLayoutPanel();
            pocPanel.FlowDirection = FlowDirection.LeftToRight;
            pocPanel.AutoSize = true;
            pocPanel.WrapContents = false;

            Label pocLabel = new Label();
            pocLabel.Text = "POC";
            pocLabel.AutoSize = true;

            pocBox = new TextBox
            {
                Width = 200

            };

            pocBox.TextChanged += (sender, e) =>
            {
                UpdatePreviewChanges();
            };

            reqInfo.Add(pocBox);

            pocPanel.Controls.Add(pocLabel);
            pocPanel.Controls.Add(pocBox);

            flowLayoutPanel2.Controls.Add(pocPanel);
        }

        private void SaveTemplate()
        {
            SaveFileDialog saveFile = new SaveFileDialog()
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
            };

            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                json.SaveToPath(CollectFormattingData(), saveFile.FileName);
            }
        }

        /*****************************
         * Event Handlers
         * **************************/

        private void AddDisseminationButton_Click(object sender, EventArgs e)
        {
            SelectLimitedDissemination();
        }

        private void CategoryBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Useful when multiple ComboBoxes use the same event handler, allows you to access a ComboBox without needing to write new event
            ComboBox categoryBox = (ComboBox)sender;

            //ComboBoxes won't be mixed up
            FlowLayoutPanel detailsPanel = (FlowLayoutPanel)categoryBox.Tag;

            //Clears previously entered information
            sectionReqInfo.Clear();
            sectionReqInfo.Add(categoryBox);
            authorizedText.Clear();
            countryBox.Clear();
            detailsPanel.Controls.Clear();

            LimitedDissemCategory selectedCategory = (LimitedDissemCategory)categoryBox.SelectedItem;

            switch (selectedCategory)
            {
                case LimitedDissemCategory.DL_ONLY:

                    Label newLabel = new Label();
                    newLabel.Text = "Organizations/Individuals Authorized";
                    newLabel.AutoSize = true;

                    Button newButton = new Button();
                    newButton.Text = "Add New";
                    newButton.Width = 200;

                    detailsPanel.Controls.Add(newLabel);
                    detailsPanel.Controls.Add(newButton);

                    newButton.Click += (s, args) =>
                    {
                        AddOrganizationAuthorized();
                    };

                    break;

                case LimitedDissemCategory.REL_TO:

                    Label newLabel2 = new Label();
                    newLabel2.Text = "Countries Released To";
                    newLabel2.AutoSize = true;

                    Button newButton2 = new Button();
                    newButton2.Text = "Add New";
                    newButton2.Width = 200;

                    //Add to panel
                    detailsPanel.Controls.Add(newLabel2);
                    detailsPanel.Controls.Add(newButton2);

                    newButton2.Click += (s, args) =>
                    {
                        AddCountryCode();
                    };
                    break;

                default:
                    break;
            }

            UpdatePreviewChanges();
        }

        private void AddDistributionStatementButton_Click(object sender, EventArgs e)
        {
            AddDistributionStatement();
        }

        //Handles fullscreening, keeps info in the middle
        private void FormattingInfo_Resize(object sender, EventArgs e)
        {
            flowLayoutPanel2.Left = (this.ClientSize.Width - flowLayoutPanel2.Width) / 2;
            flowLayoutPanel2.Top = (this.ClientSize.Height - flowLayoutPanel2.Height) / 2;

            int gap = 30;
            int width = CloseButton.Width + button6.Width + gap;

            CloseButton.Left = (this.ClientSize.Width - width) / 2;
            button6.Left = CloseButton.Right + gap;
            CloseButton.Top = flowLayoutPanel2.Bottom + 30;
            button6.Top = CloseButton.Top;

            label1.Left = (this.ClientSize.Width - label1.Width) / 2;
            label1.Top = flowLayoutPanel2.Top - label1.Height - 30;
        }

        private void StatementBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            reasonText = null;
            determinationDate = null;
            controllingText = null;

            //Removes only necessary information
            sectionReqInfo.RemoveAll(info => statementDetailsPanel.Contains(info));
            statementDetailsPanel.Controls.Clear();

            ComboBox statementBox = (ComboBox)sender;
            DistributionStatementType selectedStatement = (DistributionStatementType)statementBox.SelectedItem;

            switch (selectedStatement)
            {
                case DistributionStatementType.A:
                    break;
                case DistributionStatementType.B:
                case DistributionStatementType.C:
                case DistributionStatementType.D:
                case DistributionStatementType.E:
                    AddDistributionStatementB_E();
                    break;
                case DistributionStatementType.F:
                    AddDistributionStatementF();
                    break;
            }

            UpdatePreviewChanges();
        }

        private void AddOfficeButton_Click(object sender, EventArgs e)
        {
            AddOfficeNameBox();
        }


        private void AddCategoryButton_Click(object sender, EventArgs e)
        {
            AddCategoryBox();
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            navigator.GoBack(); //Return to the document selection page.
        }

        //Checks whether all information has been filled in
        private bool CheckReqInfo(List<Control> information)
        {
            foreach (Control info in information)
            {
                if (info is TextBox)
                {
                    if (string.IsNullOrWhiteSpace(info.Text))
                    {
                        return false;
                    }
                }

                if (info is ComboBox)
                {
                    ComboBox box = (ComboBox)info;

                    if (box.SelectedIndex == -1)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        //Enables Preview Changes Button when all fields are filled in
        private void UpdatePreviewChanges()
        {
            bool acronymSelected = comboBox1.SelectedIndex != -1;
            bool dodSelected = officeText.Count > 0;
            bool cuiSelected = categoryBox.Count > 0;
            bool sectionSelected = false;

            if (activeButton == "Limited")
            {
                sectionSelected = limitedCategoryBox != null && limitedCategoryBox.SelectedIndex != -1;

                if (sectionSelected)
                {
                    if ((LimitedDissemCategory)limitedCategoryBox.SelectedItem == LimitedDissemCategory.DL_ONLY)
                    {
                        sectionSelected = authorizedText.Count > 0;
                    }

                    else if ((LimitedDissemCategory)limitedCategoryBox.SelectedItem == LimitedDissemCategory.REL_TO)
                    {
                        sectionSelected = countryBox.Count > 0;
                    }
                }
            }

            else if (activeButton == "Distribution")
            {
                sectionSelected = statementComboBox != null && statementComboBox.SelectedIndex != -1;
            }

            if (acronymSelected && dodSelected && cuiSelected && sectionSelected && CheckReqInfo(reqInfo) && CheckReqInfo(sectionReqInfo))
            {
                button6.Enabled = true;
                button6.BackColor = Color.Green;
            }
            else
            {
                button6.Enabled = false;
                button6.BackColor = Color.Gray;
            }
        }



        //Theoretically, when Preview Changes is picked, let user preview changes
        private void button6_Click(object sender, EventArgs e)
        {
            SavedFormattingInformation formattingInfo = CollectFormattingData();

            //navigator.NavigateTo(new PreviewChanges(navigator, formattingInfo)); To implement when preview changes is ready.
        }

        private void LoadTemplateButton_Click(object sender, EventArgs e)
        {

            SavedFormattingInformation data = new SavedFormattingInformation();
            OpenFileDialog openFileDialog = new OpenFileDialog()
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                Multiselect = false // prevent multiple file selections
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Check if current formatting info is saved ( if it is saved in a file it would be in json.formattingInfo and it would be equal to CollectFormattingData())
                // get current json.formattingInfo
                SavedFormattingInformation savedOnFile = json.Get();
                SavedFormattingInformation current = CollectFormattingData();
                if (!current.Equals(savedOnFile))
                {
                    DialogResult SaveDataAnswer = MessageBox.Show(
                        "Your information is not saved, would you like to save it?",
                        "Unsaved Info",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Information
                        );

                    if (SaveDataAnswer == DialogResult.Yes)
                    {
                        // Perform Save function
                        SaveTemplate();
                    }
                    else if (SaveDataAnswer == DialogResult.Cancel)
                    {
                        return;
                    }
                }
                try
                {
                    data = json.LoadFromPath(openFileDialog.FileName);

                    //Clear Form
                    ClearStorage();

                    // Load Template into Form Text Locations
                    // Acronym
                    comboBox1.Text = data.Acronym;
                    // Office Sending Doc
                    foreach (string doc in data.OfficeSendingDoc)
                    {
                        AddOfficeNameBox(doc);
                    }
                    // CUI Categories
                    foreach (Enum category in data.CuiCategories)
                    {
                        int value = Convert.ToInt32(category);
                        AddCategoryBox(value);
                    }
                    // Limited Dissimination
                    if (data.LimitedDissemCategory != null)
                    {
                        int value = Convert.ToInt32(data.LimitedDissemCategory);
                        SelectLimitedDissemination(value);

                        
                        if (value == 3)
                        {
                            foreach (string orgs in data.OrganizationsAuthorized)
                            {
                                AddOrganizationAuthorized(orgs);
                            }
                           
                        }

                        if (value == 6)
                        {
                            foreach(CountryCode code in data.CountryCodes)
                            {
                                AddCountryCode(Convert.ToInt32(code));
                            }
                        }

                    }
                    // Distribution Statement
                    else if (data.DistributionStatementType != null)
                    {
                        int value = Convert.ToInt32(data.DistributionStatementType);
                        AddDistributionStatement(value);

                        //Clear StatementDetailsPanel to prevent duplication
                        reasonText = null;
                        determinationDate = null;
                        controllingText = null;

                        sectionReqInfo.RemoveAll(info => statementDetailsPanel.Contains(info));

                        foreach (Control ctrl in statementDetailsPanel.Controls)
                        {
                            ctrl.Dispose();
                        }

                        statementDetailsPanel.Controls.Clear();
                        // switch through values
                        switch (value)
                        {
                            case 0:
                                break;
                            case 1:
                            case 2:
                            case 3:
                            case 4:
                                AddDistributionStatementB_E(data.DistributionReason, data.DateOfDetermination, data.ControllingDoDOffice);
                                break;
                            case 5:
                                AddDistributionStatementF(data.DateOfDetermination, data.ControllingDoDOffice);
                                break;
                        }
                    }
                    // POC
                    pocBox.Text = data.POC;
                }
                catch (JsonException ex)
                {
                    // This error message box should be changed to be more user friendly descriptive, I'm not sure 
                    // if a user would know what to do if they saw a super technical error message
                    MessageBox.Show(
                        $"An error occurred while processing the data:\n\n{ex.Message}",
                        "Deserialization Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }

            }
        }

        private void SaveTemplateButton_Click(object sender, EventArgs e)
        {
            SaveTemplate();
        }
    }
}
