using MaterialSkin.Controls;
using ReRight.Core.Formatters;
using ReRight.Core.Enums;
using ReRight.Core.Models;
using ReRight.Core.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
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

        //Page grid rows
        private const int TitleRow = 0;
        private const int CardsRow = 1;
        private const int FooterRow = 2;
        private readonly WordCuiFormatter formatter;
        private readonly string documentPath;

        //Keeps track of required information
        private List<Control> reqInfo = new List<Control>();
        private List<Control> sectionReqInfo = new List<Control>();

        //Hold inputted information
        private List<MaterialTextBox2> officeText = new List<MaterialTextBox2>();
        private List<ComboBox> categoryBox = new List<ComboBox>();
        private ComboBox limitedCategoryBox;
        private List<MaterialTextBox2> authorizedText = new List<MaterialTextBox2>();
        private List<ComboBox> countryBox = new List<ComboBox>();
        private ComboBox statementComboBox;
        private MaterialTextBox2 reasonText;
        private DateTimePicker determinationDate;
        private MaterialTextBox2 controllingText;
        private MaterialTextBox2 pocBox;

        /* private List<Control> acronymReq = new List<Control>();
         private List<Control> dodReq = new List<Control>();
         private List<Control> cuiReq = new List<Control>();
         private List<Control> pocReq = new List<Control>();
        */

        JSONHandler json = new JSONHandler(); // Serializes and Unserializes JSON for saving and loading

        //Constructor
        public FormattingInfoForm(INavigator navigator, WordCuiFormatter formatter, string documentPath)
        {
            InitializeComponent();
            this.navigator = navigator;
            this.formatter = formatter;
            this.documentPath = documentPath;
            Text = "ReRight | Formatting Information";
            label1.Text = "Currently Editing: " + Path.GetFileName(documentPath);
            FormClosed += FormattingInfoForm_FormClosed;
            ApplyStyles();

            //Portion marking card
            MaterialCard portionMarkingPanel = UiFactory.SectionCard();

            MaterialLabel portionlabel = UiFactory.SectionTitle("Portion Marking");
            portionlabel.Location = new System.Drawing.Point(UiFactory.CardPadding, 22);
            portionMarkingPanel.Controls.Add(portionlabel);

            //Checkbox is visible but currently unusable
            MaterialCheckbox portionCheckBox = new MaterialCheckbox();
            portionCheckBox.Enabled = false;
            portionCheckBox.Location = new System.Drawing.Point(UiFactory.CardWidth - UiFactory.CardPadding - 100, UiFactory.CardPadding);
            portionMarkingPanel.Controls.Add(portionCheckBox);

            flowLayoutPanel2.Controls.Add(portionMarkingPanel);
            flowLayoutPanel2.Controls.SetChildIndex(portionMarkingPanel, 0);

            //Holds Limited Dissemination / Distribution Statement fields
            sectionFlowPanel = UiFactory.Stack();
            sectionFlowPanel.Location = new System.Drawing.Point(UiFactory.CardPadding, 96);
            panel4.Controls.Add(sectionFlowPanel);

            //Preview changes button, need to rename
            previewButton.Enabled = false;
            previewButton.Click += button6_Click;
            comboBox1.SelectedIndexChanged += (sender, e) => UpdatePreviewChanges();

            AddPOC();
            BuildPageLayout();

            comboBox1.SelectedIndexChanged += (s, e) =>
            {
                UpdatePreviewChanges();
            };

            UpdatePreviewChanges();

            json.Set(CollectFormattingData());
        }

        private void BuildPageLayout()
        {
            //Vertically scrollable grid for content that goes beyond bounds of page. 
            TableLayoutPanel grid = UiFactory.ScrollingPageGrid(3);

            //"Currently Editing" label.
            label1.Anchor = AnchorStyles.None;
            label1.Margin = new Padding(0, 0, 0, 24);
            grid.Controls.Add(label1, 0, TitleRow);

            //Form content / Automatically sizes instead of being in a fixed box.
            flowLayoutPanel2.AutoScroll = false;
            flowLayoutPanel2.AutoSize = true;
            flowLayoutPanel2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel2.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel2.WrapContents = false;
            flowLayoutPanel2.Anchor = AnchorStyles.Top;
            grid.Controls.Add(flowLayoutPanel2, 0, CardsRow);

            //"Quit formatting" and "Preview Changes" buttons
            grid.Controls.Add(UiFactory.ButtonRow(CloseButton, previewButton), 0, FooterRow);

            Controls.Add(grid);
        }

        //Explicitly apply app styles to elements that were created by designer. Otherwise, no styles are applied. 
        private void ApplyStyles()
        {
            label1.FontType = MaterialSkin.MaterialSkinManager.fontType.H5;

            foreach (MaterialCard card in new[] { panel1, panel2, panel3, panel4 })
            {
                UiFactory.StyleCard(card);
            }

            foreach (MaterialLabel title in new[] { label2, label3, label4, label5 })
            {
                UiFactory.StyleSectionTitle(title);
            }

            //Acronym field
            UiFactory.StyleDropdown(comboBox1, "Select One");

            UiFactory.StyleAddBtn(AddOfficeButton); //DoD Component(s) Sending Doc
            UiFactory.StyleAddBtn(AddCategoryButton); //CUI categories

            //Neither section is chosen yet, so both start outlined
            UiFactory.SetSelected(AddDisseminationButton, false);
            UiFactory.SetSelected(AddDistributionStatementButton, false);

            UiFactory.StyleSecondary(CloseButton);
            UiFactory.StylePrimary(previewButton);
        }

        //Saves entered information into FormattingInfo to be passed on, can be accessed by others
        public SavedFormattingInformation CollectFormattingData()
        {
            SavedFormattingInformation data = new SavedFormattingInformation();

            data.Acronym = comboBox1.Text;
            data.POC = pocBox.Text.Trim();

            //office names
            foreach (MaterialTextBox2 box in officeText)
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

                        foreach (MaterialTextBox2 box in authorizedText)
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
            pocBox.Text = string.Empty;

            // Clear UI components
            flowLayoutPanel3.Controls.Clear();
            flowLayoutPanel4.Controls.Clear();
            sectionFlowPanel.Controls.Clear();
            if (disseminationDetailsPanel != null)
                disseminationDetailsPanel.Controls.Clear();

            // Reset main panel states
            UpdatePreviewChanges();
        }

        private void AddOfficeNameBox(string text = null)
        {
            FlowLayoutPanel namePanel = UiFactory.InputRow();
            MaterialTextBox2 nameBox = UiFactory.TextField("Office Name");
            nameBox.Text = text;

            officeText.Add(nameBox);
            reqInfo.Add(nameBox);

            nameBox.TextChanged += (s, args) =>
            {
                UpdatePreviewChanges();
            };

            MaterialButton ridButton = UiFactory.RemoveBtn(null);

            ridButton.Click += (s2, args2) =>
            {
                officeText.Remove(nameBox);
                reqInfo.Remove(nameBox);

                flowLayoutPanel3.Controls.Remove(namePanel);
                namePanel.Dispose();

                UpdatePreviewChanges();
            };

            namePanel.Controls.Add(nameBox);
            namePanel.Controls.Add(ridButton);

            flowLayoutPanel3.Controls.Add(namePanel);

            UpdatePreviewChanges();
        }

        private void AddCategoryBox(int index = -1)
        {
            FlowLayoutPanel catPanel = UiFactory.InputRow();
            MaterialComboBox catBox = UiFactory.Dropdown(typeof(CuiCategory), "Category");

            categoryBox.Add(catBox);
            reqInfo.Add(catBox);

            catBox.SelectedIndexChanged += (s, args) =>
            {
                UpdatePreviewChanges();
            };

            MaterialButton ridButton = UiFactory.RemoveBtn(null);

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

            catPanel.Controls.Add(catBox);
            catPanel.Controls.Add(ridButton);

            flowLayoutPanel4.Controls.Add(catPanel);
            flowLayoutPanel4.Visible = true;

            int maxIndex = catBox.Items.Count - 1;
            catBox.SelectedIndex = index == -1 ? -1 : Math.Min(index, maxIndex);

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

        private void SelectLimitedDissemination(int index = -1)
        {
            if (activeButton == "Limited")
                return;

            activeButton = "Limited";
            UiFactory.SetSelected(AddDisseminationButton, true);
            UiFactory.SetSelected(AddDistributionStatementButton, false);

            // Clear previous storage
            limitedCategoryBox = null;
            authorizedText.Clear();
            countryBox.Clear();
            statementComboBox = null;
            reasonText = null;
            determinationDate = null;
            controllingText = null;

            sectionFlowPanel.Controls.Clear();
            sectionReqInfo.Clear();

            // The hint inside the dropdown replaces the separate label; starts with no selection
            MaterialComboBox categoryBox = UiFactory.Dropdown(typeof(LimitedDissemCategory), "Limited Dissemination Category");

            limitedCategoryBox = categoryBox;
            sectionReqInfo.Add(categoryBox);

            disseminationDetailsPanel = UiFactory.Stack();

            // Used to associate separate ComboBoxes with their own FlowLayoutPanel
            categoryBox.Tag = disseminationDetailsPanel;

            sectionFlowPanel.Controls.Add(categoryBox);
            sectionFlowPanel.Controls.Add(disseminationDetailsPanel);

            categoryBox.SelectedIndexChanged += CategoryBox_SelectedIndexChanged;

            int maxIndex = categoryBox.Items.Count - 1;
            categoryBox.SelectedIndex = index == -1 ? 0 : Math.Min(index, maxIndex);

            UpdatePreviewChanges();
            categoryBox.Refresh();
        }

        private void AddOrganizationAuthorized(string text = null, int? insertAfterIndex = null)
        {
            ComboBox categoryBox = GetAllControls(this)
                .OfType<ComboBox>()
                .FirstOrDefault(cb => cb.Tag is FlowLayoutPanel);

            FlowLayoutPanel detailsPanel = categoryBox?.Tag as FlowLayoutPanel;
            if (detailsPanel == null) return;

            FlowLayoutPanel namePanel = UiFactory.InputRow();
            MaterialTextBox2 newTextBox = UiFactory.TextField("Name");
            newTextBox.Text = text;

            authorizedText.Add(newTextBox);
            sectionReqInfo.Add(newTextBox);

            newTextBox.TextChanged += (s2, args2) =>
            {
                UpdatePreviewChanges();
            };

            MaterialButton xButton = UiFactory.RemoveBtn(null);

            xButton.Click += (s2, args2) =>
            {
                authorizedText.Remove(newTextBox);
                sectionReqInfo.Remove(newTextBox);

                detailsPanel.Controls.Remove(namePanel);
                namePanel.Dispose();

                UpdatePreviewChanges();
            };

            namePanel.Controls.Add(newTextBox);
            namePanel.Controls.Add(xButton);

            detailsPanel.Controls.Add(namePanel);

            if (insertAfterIndex.HasValue)
            {
                detailsPanel.Controls.SetChildIndex(namePanel, insertAfterIndex.Value);
            }

            UpdatePreviewChanges();
        }

        private void AddCountryCode(int index = -1, int? insertAfterIndex = null)
        {
            ComboBox categoryBox = GetAllControls(this)
                .OfType<ComboBox>()
                .FirstOrDefault(cb => cb.Tag is FlowLayoutPanel);

            FlowLayoutPanel detailsPanel = categoryBox?.Tag as FlowLayoutPanel;
            if (detailsPanel == null) return;

            FlowLayoutPanel countryPanel = UiFactory.InputRow();
            MaterialComboBox newComboBox = UiFactory.Dropdown(typeof(CountryCode), "Country Code");

            countryBox.Add(newComboBox);
            sectionReqInfo.Add(newComboBox);

            newComboBox.SelectedIndexChanged += (s2, args2) =>
            {
                UpdatePreviewChanges();
            };

            MaterialButton ridButton = UiFactory.RemoveBtn(null);

            ridButton.Click += (s2, args2) =>
            {
                countryBox.Remove(newComboBox);
                sectionReqInfo.Remove(newComboBox);

                detailsPanel.Controls.Remove(countryPanel);
                countryPanel.Dispose();

                UpdatePreviewChanges();
            };

            countryPanel.Controls.Add(newComboBox);
            countryPanel.Controls.Add(ridButton);

            detailsPanel.Controls.Add(countryPanel);

            if (insertAfterIndex.HasValue)
            {
                detailsPanel.Controls.SetChildIndex(countryPanel, insertAfterIndex.Value);
            }

            int maxIndex = newComboBox.Items.Count - 1;
            newComboBox.SelectedIndex = index == -1 ? -1 : Math.Min(index, maxIndex);

            UpdatePreviewChanges();
        }

        private void AddDistributionStatement(int index = -1)
        {
            if (activeButton == "Distribution")
                return;

            activeButton = "Distribution";
            UiFactory.SetSelected(AddDistributionStatementButton, true);
            UiFactory.SetSelected(AddDisseminationButton, false);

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

            MaterialComboBox statementBox = UiFactory.Dropdown(typeof(DistributionStatementType), "Distribution Statement Type");

            statementComboBox = statementBox;
            sectionReqInfo.Add(statementBox);
            sectionFlowPanel.Controls.Add(statementBox);

            statementDetailsPanel = UiFactory.Stack();
            sectionFlowPanel.Controls.Add(statementDetailsPanel);

            statementBox.SelectedIndexChanged += StatementBox_SelectedIndexChanged;

            int maxIndex = statementBox.Items.Count - 1;
            statementBox.SelectedIndex = index == -1 ? 0 : Math.Min(index, maxIndex);

            UpdatePreviewChanges();
            statementBox.Refresh();
        }

        private void AddDistributionStatementB_E(string reason = null, DateTime? date = null, string dodOffice = null)
        {
            MaterialTextBox2 nameBox = UiFactory.TextField("Reason");
            nameBox.Text = reason;

            reasonText = nameBox;
            sectionReqInfo.Add(nameBox);

            nameBox.TextChanged += (s, args) =>
            {
                UpdatePreviewChanges();
            };

            statementDetailsPanel.Controls.Add(nameBox);

            MaterialLabel dateLabel = UiFactory.FieldLabel("Date of Determination");
            DateTimePicker datePicker = UiFactory.DateField();
            datePicker.Value = date ?? DateTime.Today;

            determinationDate = datePicker;

            statementDetailsPanel.Controls.Add(dateLabel);
            statementDetailsPanel.Controls.Add(datePicker);

            MaterialTextBox2 controllingBox = UiFactory.TextField("Controlling DoD Office");
            controllingBox.Text = dodOffice;

            controllingText = controllingBox;
            sectionReqInfo.Add(controllingBox);

            controllingBox.TextChanged += (s, args) =>
            {
                UpdatePreviewChanges();
            };

            statementDetailsPanel.Controls.Add(controllingBox);
        }

        private void AddDistributionStatementF(DateTime? date = null, string dodOffice = null)
        {
            MaterialLabel fDateLabel = UiFactory.FieldLabel("Date of Determination");
            DateTimePicker fDatePicker = UiFactory.DateField();
            fDatePicker.Value = date ?? DateTime.Today;

            determinationDate = fDatePicker;

            statementDetailsPanel.Controls.Add(fDateLabel);
            statementDetailsPanel.Controls.Add(fDatePicker);

            MaterialTextBox2 fOfficeBox = UiFactory.TextField("Controlling DoD Office");
            fOfficeBox.Text = dodOffice;

            controllingText = fOfficeBox;
            sectionReqInfo.Add(fOfficeBox);

            fOfficeBox.TextChanged += (s, args) =>
            {
                UpdatePreviewChanges();
            };

            statementDetailsPanel.Controls.Add(fOfficeBox);
        }

        private void AddPOC()
        {
            //Its own card, laid out like the Acronym card: title on the left, field on the right
            MaterialCard pocPanel = UiFactory.SectionCard();

            MaterialLabel pocLabel = UiFactory.SectionTitle("POC");
            pocLabel.Location = new System.Drawing.Point(UiFactory.CardPadding, 22);

            //Assigns the field (not a new local variable), so CollectFormattingData can read it
            pocBox = UiFactory.TextField("Point of contact");
            pocBox.Location = new System.Drawing.Point(UiFactory.CardWidth - UiFactory.CardPadding - pocBox.Width, UiFactory.CardPadding);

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
        - Event Handlers
        - **************************/

        private void AddDisseminationButton_Click(object sender, EventArgs e)
        {
            SelectLimitedDissemination();
        }

        private void CategoryBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox categoryBox = (ComboBox)sender;
            FlowLayoutPanel detailsPanel = (FlowLayoutPanel)categoryBox.Tag;

            sectionReqInfo.Clear();
            sectionReqInfo.Add(categoryBox);
            authorizedText.Clear();
            countryBox.Clear();
            detailsPanel.Controls.Clear();

            LimitedDissemCategory selectedCategory = (LimitedDissemCategory)categoryBox.SelectedItem;

            switch (selectedCategory)
            {
                case LimitedDissemCategory.DL_ONLY:
                    MaterialLabel newLabel = UiFactory.FieldLabel("Organizations/Individuals Authorized");
                    MaterialButton newButton = UiFactory.AddBtn(null);

                    detailsPanel.Controls.Add(newLabel);
                    detailsPanel.Controls.Add(newButton);

                    newButton.Click += (s, args) =>
                    {
                        AddOrganizationAuthorized(insertAfterIndex: detailsPanel.Controls.GetChildIndex(newButton) + 1);
                    };

                    break;

                case LimitedDissemCategory.REL_TO:
                    MaterialLabel newLabel2 = UiFactory.FieldLabel("Countries Released To");
                    MaterialButton newButton2 = UiFactory.AddBtn(null);

                    detailsPanel.Controls.Add(newLabel2);
                    detailsPanel.Controls.Add(newButton2);

                    newButton2.Click += (s, args) =>
                    {
                        AddCountryCode(insertAfterIndex: detailsPanel.Controls.GetChildIndex(newButton2) + 1);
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
            formatter.DenyChanges();
            navigator.GoBack(); //Return to the document selection page.
        }

        private void FormattingInfoForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            formatter.DenyChanges();
        }

        //Checks whether all information has been filled in
        private bool CheckReqInfo(List<Control> information)
        {
            foreach (Control info in information)
            {
                if (info is MaterialTextBox2)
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
                previewButton.Enabled = true; //Material buttons show enabled/disabled themselves
            }
            else
            {
                previewButton.Enabled = false;
            }
        }

        //Theoretically, when Preview Changes is picked, let user preview changes
        private void button6_Click(object sender, EventArgs e)
        {
            SavedFormattingInformation formattingInfo = CollectFormattingData();
            formatter.PreviewFormatting(formattingInfo);

            navigator.NavigateTo(new PreviewChangesForm(
                navigator,
                Path.GetFileName(documentPath),
                formatter.AcceptChanges,
                () =>
                {
                    formatter.DenyChanges();
                    formatter.OpenDocument(documentPath);
                }));
            formatter.ActivateDocument();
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
                // Check if current formatting info is saved (if it is saved in a file it would be in json.formattingInfo and it would be equal to CollectFormattingData())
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

                    // Limited Dissemination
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
                            foreach (CountryCode code in data.CountryCodes)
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





        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void previewButton_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}