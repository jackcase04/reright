namespace ReRight.UI
{
    partial class FormattingInfoForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new MaterialSkin.Controls.MaterialLabel();
            this.label2 = new MaterialSkin.Controls.MaterialLabel();
            this.panel4 = new MaterialSkin.Controls.MaterialCard();
            this.AddDistributionStatementButton = new MaterialSkin.Controls.MaterialButton();
            this.AddDisseminationButton = new MaterialSkin.Controls.MaterialButton();
            this.label5 = new MaterialSkin.Controls.MaterialLabel();
            this.panel3 = new MaterialSkin.Controls.MaterialCard();
            this.flowLayoutPanel4 = new System.Windows.Forms.FlowLayoutPanel();
            this.label4 = new MaterialSkin.Controls.MaterialLabel();
            this.AddCategoryButton = new MaterialSkin.Controls.MaterialButton();
            this.panel2 = new MaterialSkin.Controls.MaterialCard();
            this.flowLayoutPanel3 = new System.Windows.Forms.FlowLayoutPanel();
            this.AddOfficeButton = new MaterialSkin.Controls.MaterialButton();
            this.label3 = new MaterialSkin.Controls.MaterialLabel();
            this.CloseButton = new MaterialSkin.Controls.MaterialButton();
            this.previewButton = new MaterialSkin.Controls.MaterialButton();
            this.flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            this.panel1 = new MaterialSkin.Controls.MaterialCard();
            this.comboBox1 = new MaterialSkin.Controls.MaterialComboBox();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.flowLayoutPanel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(284, 24);
            this.label1.Name = "label1";
            this.label1.TabIndex = 1;
            this.label1.Text = "Currently Editing: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 22);
            this.label2.Name = "label2";
            this.label2.TabIndex = 1;
            this.label2.Text = "Acronym";
            // 
            // panel4
            // Card positions assume UiFactory.CardWidth (520) and CardPadding (14).
            // 
            this.panel4.Controls.Add(this.AddDistributionStatementButton);
            this.panel4.Controls.Add(this.AddDisseminationButton);
            this.panel4.Controls.Add(this.label5);
            this.panel4.Location = new System.Drawing.Point(8, 8);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(520, 110);
            this.panel4.TabIndex = 5;
            // 
            // AddDistributionStatementButton
            // 
            this.AddDistributionStatementButton.Location = new System.Drawing.Point(268, 50);
            this.AddDistributionStatementButton.AutoSize = false; //Keep the size below (MaterialButton auto-sizes by default).
            this.AddDistributionStatementButton.Name = "AddDistributionStatementButton";
            this.AddDistributionStatementButton.Size = new System.Drawing.Size(238, 36);
            this.AddDistributionStatementButton.TabIndex = 2;
            this.AddDistributionStatementButton.Text = "Distribution Statement";
            this.AddDistributionStatementButton.Click += new System.EventHandler(this.AddDistributionStatementButton_Click);
            // 
            // AddDisseminationButton
            // 
            this.AddDisseminationButton.Location = new System.Drawing.Point(14, 50);
            this.AddDisseminationButton.AutoSize = false; //Keep the size below (MaterialButton auto-sizes by default).
            this.AddDisseminationButton.Name = "AddDisseminationButton";
            this.AddDisseminationButton.Size = new System.Drawing.Size(238, 36);
            this.AddDisseminationButton.TabIndex = 1;
            this.AddDisseminationButton.Text = "Limited Dissemination";
            this.AddDisseminationButton.Click += new System.EventHandler(this.AddDisseminationButton_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(14, 16);
            this.label5.Name = "label5";
            this.label5.TabIndex = 0;
            this.label5.Text = "Limited Dissemination or Distribution Statement";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.flowLayoutPanel4);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.AddCategoryButton);
            this.panel3.Location = new System.Drawing.Point(8, 8);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(520, 64);
            this.panel3.TabIndex = 4;
            // 
            // flowLayoutPanel4
            // Rows added by AddCategoryButton_Click go here, inside the card.
            // 
            this.flowLayoutPanel4.AutoSize = true;
            this.flowLayoutPanel4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowLayoutPanel4.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel4.Location = new System.Drawing.Point(14, 58);
            this.flowLayoutPanel4.Name = "flowLayoutPanel4";
            this.flowLayoutPanel4.Size = new System.Drawing.Size(0, 0);
            this.flowLayoutPanel4.TabIndex = 10;
            this.flowLayoutPanel4.WrapContents = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(14, 22);
            this.label4.Name = "label4";
            this.label4.TabIndex = 5;
            this.label4.Text = "CUI Categories";
            // 
            // AddCategoryButton
            // 
            this.AddCategoryButton.Location = new System.Drawing.Point(386, 14);
            this.AddCategoryButton.AutoSize = false; //Keep the size below (MaterialButton auto-sizes by default).
            this.AddCategoryButton.Name = "AddCategoryButton";
            this.AddCategoryButton.Size = new System.Drawing.Size(120, 36);
            this.AddCategoryButton.TabIndex = 6;
            this.AddCategoryButton.Text = "Add New";
            this.AddCategoryButton.Click += new System.EventHandler(this.AddCategoryButton_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.flowLayoutPanel3);
            this.panel2.Controls.Add(this.AddOfficeButton);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Location = new System.Drawing.Point(8, 8);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(520, 64);
            this.panel2.TabIndex = 3;
            // 
            // flowLayoutPanel3
            // Rows added by AddOfficeButton_Click go here, inside the card.
            // 
            this.flowLayoutPanel3.AutoSize = true;
            this.flowLayoutPanel3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowLayoutPanel3.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel3.Location = new System.Drawing.Point(14, 58);
            this.flowLayoutPanel3.Name = "flowLayoutPanel3";
            this.flowLayoutPanel3.Size = new System.Drawing.Size(0, 0);
            this.flowLayoutPanel3.TabIndex = 9;
            this.flowLayoutPanel3.WrapContents = false;
            // 
            // AddOfficeButton
            // 
            this.AddOfficeButton.Location = new System.Drawing.Point(386, 14);
            this.AddOfficeButton.AutoSize = false; //Keep the size below (MaterialButton auto-sizes by default).
            this.AddOfficeButton.Name = "AddOfficeButton";
            this.AddOfficeButton.Size = new System.Drawing.Size(120, 36);
            this.AddOfficeButton.TabIndex = 1;
            this.AddOfficeButton.Text = "Add New";
            this.AddOfficeButton.Click += new System.EventHandler(this.AddOfficeButton_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 22);
            this.label3.Name = "label3";
            this.label3.TabIndex = 0;
            this.label3.Text = "DoD Component(s) Sending Document";
            // 
            // CloseButton
            // 
            this.CloseButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.CloseButton.Location = new System.Drawing.Point(398, 600);
            this.CloseButton.AutoSize = false; //Keep the size below (MaterialButton auto-sizes by default).
            this.CloseButton.Name = "CloseButton";
            this.CloseButton.Size = new System.Drawing.Size(180, 36);
            this.CloseButton.TabIndex = 3;
            this.CloseButton.Text = "Quit Formatting";
            this.CloseButton.Click += new System.EventHandler(this.CloseButton_Click);
            // 
            // previewButton
            // 
            this.previewButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.previewButton.Enabled = false;
            this.previewButton.Location = new System.Drawing.Point(602, 600);
            this.previewButton.AutoSize = false; //Keep the size below (MaterialButton auto-sizes by default).
            this.previewButton.Name = "previewButton";
            this.previewButton.Size = new System.Drawing.Size(180, 36);
            this.previewButton.TabIndex = 4;
            this.previewButton.Text = "Preview Changes";
            // 
            // flowLayoutPanel2
            // Column of cards. BuildPageLayout() moves it into the page grid and lets it grow with its cards.
            // 
            this.flowLayoutPanel2.AutoSize = true;
            this.flowLayoutPanel2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowLayoutPanel2.Controls.Add(this.panel1);
            this.flowLayoutPanel2.Controls.Add(this.panel2);
            this.flowLayoutPanel2.Controls.Add(this.panel3);
            this.flowLayoutPanel2.Controls.Add(this.panel4);
            this.flowLayoutPanel2.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel2.Location = new System.Drawing.Point(324, 90);
            this.flowLayoutPanel2.Name = "flowLayoutPanel2";
            this.flowLayoutPanel2.TabIndex = 8;
            this.flowLayoutPanel2.WrapContents = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.comboBox1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(8, 8);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(520, 64);
            this.panel1.TabIndex = 6;
            // 
            // comboBox1
            // 
            this.comboBox1.Items.AddRange(new object[] {
            "CUI",
            "SECRET"});
            this.comboBox1.Location = new System.Drawing.Point(306, 14);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(200, 36);
            this.comboBox1.TabIndex = 9;
            // 
            // FormattingInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1207, 709);
            this.Controls.Add(this.flowLayoutPanel2);
            this.Controls.Add(this.previewButton);
            this.Controls.Add(this.CloseButton);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormattingInfo";
            this.Text = "Form1";
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.flowLayoutPanel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private MaterialSkin.Controls.MaterialLabel label1;
        private MaterialSkin.Controls.MaterialLabel label2;
        private MaterialSkin.Controls.MaterialCard panel2;
        private MaterialSkin.Controls.MaterialLabel label3;
        private MaterialSkin.Controls.MaterialButton AddOfficeButton;
        private MaterialSkin.Controls.MaterialCard panel3;
        private MaterialSkin.Controls.MaterialLabel label4;
        private MaterialSkin.Controls.MaterialButton AddCategoryButton;
        private MaterialSkin.Controls.MaterialCard panel4;
        private MaterialSkin.Controls.MaterialLabel label5;
        private MaterialSkin.Controls.MaterialButton AddDistributionStatementButton;
        private MaterialSkin.Controls.MaterialButton AddDisseminationButton;
        private MaterialSkin.Controls.MaterialButton CloseButton;
        private MaterialSkin.Controls.MaterialButton previewButton;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        private MaterialSkin.Controls.MaterialCard panel1;
        private MaterialSkin.Controls.MaterialComboBox comboBox1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel3;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel4;
    }
}