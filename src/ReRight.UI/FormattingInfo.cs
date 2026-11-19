using ReRight.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ReRight.UI
{
    public partial class FormattingInfo : Form
    {
        //private bool buttonPressed = false;
        private FlowLayoutPanel statementDetailsPanel;
        private string activeButton = string.Empty;
        private FlowLayoutPanel sectionFlowPanel;

        public FormattingInfo()
        {
            InitializeComponent();

            sectionFlowPanel = new FlowLayoutPanel();
            sectionFlowPanel.AutoSize = true;
            sectionFlowPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            sectionFlowPanel.FlowDirection = FlowDirection.TopDown;
            sectionFlowPanel.WrapContents = false;
            sectionFlowPanel.Width = 500;

            flowLayoutPanel2.Controls.Add(sectionFlowPanel);
        }

        //Event Handelers
        private void AddDisseminationButton_Click(object sender, EventArgs e)
        {
            if (activeButton == "Limited")
                return;

            activeButton = "Limited";

            sectionFlowPanel.Controls.Clear();

            Label categoryLabel = new Label();
            categoryLabel.Text = "Limited Dissemination Category";
            categoryLabel.AutoSize = true;

            ComboBox categoryBox = new ComboBox();
            categoryBox.DataSource = Enum.GetValues(typeof(LimitedDissemCategory));

            sectionFlowPanel.Controls.Add(categoryLabel);
            sectionFlowPanel.Controls.Add(categoryBox);

            Label authorizedLabel = new Label();
            authorizedLabel.Text = "Authorized Organizations/Individuals";
            authorizedLabel.AutoSize = true;

            sectionFlowPanel.Controls.Add(authorizedLabel);

            Button addNewButton = new Button();
            addNewButton.Text = "Add New";

            sectionFlowPanel.Controls.Add(addNewButton);

            addNewButton.Click += (s, args) =>
            {
                Panel namePanel = new Panel();
                namePanel.AutoSize = true;
                namePanel.Width = 400;
                namePanel.Height = 35;

                Label nameLabel = new Label();
                nameLabel.Text = "Name:";
                nameLabel.AutoSize = true;
                nameLabel.Location = new Point(0, 8);

                TextBox nameBox = new TextBox();
                nameBox.Width = 200;
                nameBox.Location = new Point(70, 5);

                Button removeButton = new Button();
                removeButton.Text = "Remove";
                removeButton.Location = new Point(280, 3);

                removeButton.Click += (removeSender, removeArgs) =>
                {
                    sectionFlowPanel.Controls.Remove(namePanel);
                    namePanel.Dispose();
                };

                namePanel.Controls.Add(nameLabel);
                namePanel.Controls.Add(nameBox);
                namePanel.Controls.Add(removeButton);

                sectionFlowPanel.Controls.Add(namePanel);
            };
        }

        private void AddDistributionStatementButton_Click(object sender, EventArgs e)
        {
            if (activeButton == "Distribution")
                return;

            activeButton = "Distribution";

            sectionFlowPanel.Controls.Clear();

            Label statementLabel = new Label();
            statementLabel.Text = "Distribution Statement Type";
            statementLabel.AutoSize = true;

            ComboBox statementBox = new ComboBox();

            statementBox.DataSource = Enum.GetValues(typeof(DistributionStatementType));

            statementBox.SelectedIndexChanged += StatementBox_SelectedIndexChanged;

            sectionFlowPanel.Controls.Add(statementLabel);
            sectionFlowPanel.Controls.Add(statementBox);

            statementDetailsPanel = new FlowLayoutPanel();
            statementDetailsPanel.AutoSize = true;
            statementDetailsPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            statementDetailsPanel.FlowDirection = FlowDirection.TopDown;
            statementDetailsPanel.WrapContents = false;
            statementDetailsPanel.Width = 350;

            sectionFlowPanel.Controls.Add(statementDetailsPanel);
        }

        private void FormattingInfo_Resize(object sender, EventArgs e)
        {
            flowLayoutPanel2.Left = (this.ClientSize.Width - flowLayoutPanel2.Width) / 2;
            flowLayoutPanel2.Top = (this.ClientSize.Height - flowLayoutPanel2.Height) / 2;
        }

        private void StatementBox_SelectedIndexChanged(object sender, EventArgs e)
        {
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
                    
                    Label nameLabel = new Label();
                    nameLabel.Text = "Reason";
                    nameLabel.AutoSize = true;

                    TextBox nameBox = new TextBox();
                    nameBox.Text = "Enter Reason Here";
                    nameBox.Width = 200;

                    statementDetailsPanel.Controls.Add(nameLabel);
                    statementDetailsPanel.Controls.Add(nameBox);

                    Label dateLabel = new Label();
                    dateLabel.Text = "Date of Determination";
                    dateLabel.AutoSize = true;
                    
                    DateTimePicker datePicker = new DateTimePicker();
                    datePicker.Format = DateTimePickerFormat.Custom;
                    datePicker.CustomFormat = "MM/dd/yyyy";
                    datePicker.Width = 200;
                    datePicker.Height = 30;

                    statementDetailsPanel.Controls.Add(dateLabel);
                    statementDetailsPanel.Controls.Add(datePicker);

                    Label controllingLabel = new Label();
                    controllingLabel.Text = "Controlling DoD Office";
                    controllingLabel.AutoSize = true;

                    TextBox controllingBox = new TextBox();
                    controllingBox.Text = "Enter Controlling DoD Office Here";
                    controllingBox.Width = 200;

                    statementDetailsPanel.Controls.Add(controllingLabel);
                    statementDetailsPanel.Controls.Add(controllingBox);

                    break;

                case DistributionStatementType.F:

                    Label fDateLabel = new Label();
                    fDateLabel.Text = "Date of Determination";
                    fDateLabel.AutoSize = true;

                    DateTimePicker fDatePicker = new DateTimePicker();
                    fDatePicker.Format = DateTimePickerFormat.Custom;
                    fDatePicker.CustomFormat = "MM/dd/yyyy";
                    fDatePicker.Width = 200;
                    fDatePicker.Height = 30;

                    statementDetailsPanel.Controls.Add(fDateLabel);
                    statementDetailsPanel.Controls.Add(fDatePicker);

                    Label fOfficeLabel = new Label();
                    fOfficeLabel.Text = "Controlling DoD Office";
                    fOfficeLabel.AutoSize = true;

                    TextBox fOfficeBox = new TextBox();

                    statementDetailsPanel.Controls.Add(fOfficeLabel);
                    statementDetailsPanel.Controls.Add(fOfficeBox);
                    break;
            }
        }

        private void AddOfficeButton_Click(object sender, EventArgs e)
        {
                FlowLayoutPanel namePanel = new FlowLayoutPanel();

                namePanel.FlowDirection = FlowDirection.LeftToRight;
                namePanel.AutoSize = true;
                namePanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                namePanel.WrapContents = false;
                namePanel.Margin = new Padding(5);

                Label nameLabel = new Label();
                nameLabel.Text = "Office Name";
                nameLabel.AutoSize = true;
                nameLabel.Margin = new Padding(5);

                TextBox nameBox = new TextBox();
                nameBox.Width = 200;
                nameBox.Margin = new Padding(5);
                nameBox.Text = "Enter Office Name";

                nameBox.Enter += (s, args) =>
                {

                    if (nameBox.Text == "Enter Office Name")
                    {
                        nameBox.Text = "";
                    }

                };

                Button ridButton = new Button();
                ridButton.Text = "X";
                ridButton.AutoSize = true;

                ridButton.Click += (s2, args2) =>
                {
                    flowLayoutPanel3.Controls.Remove(namePanel);
                    namePanel.Dispose();
                };

                namePanel.Controls.Add(nameLabel);
                namePanel.Controls.Add(nameBox);
                namePanel.Controls.Add(ridButton);

                flowLayoutPanel3.Controls.Add(namePanel);
        }

        private void AddCategoryButton_Click(object sender, EventArgs e)
        {
                FlowLayoutPanel catPanel = new FlowLayoutPanel();

                catPanel.FlowDirection = FlowDirection.LeftToRight;
                catPanel.AutoSize = true;
                catPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                catPanel.WrapContents = false;
                catPanel.Margin = new Padding(5);

                Label catLabel = new Label();
                catLabel.Text = "Category";
                catLabel.AutoSize = true;
                catLabel.Margin = new Padding(5);

                TextBox catBox = new TextBox();
                catBox.Width = 200;
                catBox.Margin = new Padding(5);
                catBox.Text = "Enter Category Here";
                
                catBox.Enter += (s, args) =>
                {
                    if (catBox.Text == "Enter Category Here")
                    {
                        catBox.Text = "";
                    }
                };

            Button ridButton = new Button();
                ridButton.Text = "X";
                ridButton.AutoSize = true;

                ridButton.Click += (s2, args2) =>
                {
                    flowLayoutPanel4.Controls.Remove(catPanel);
                    catPanel.Dispose();

                    if (flowLayoutPanel4.Controls.Count == 0)
                    {
                        flowLayoutPanel4.Visible = false;
                    }
                };

                catPanel.Controls.Add(catLabel);
                catPanel.Controls.Add(catBox);
                catPanel.Controls.Add(ridButton);

                flowLayoutPanel4.Controls.Add(catPanel);

                flowLayoutPanel4.Visible = true;
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
