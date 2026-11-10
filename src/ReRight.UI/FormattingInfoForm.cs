using System;
using System.Windows.Forms;

namespace ReRight.UI
{
    public class FormattingInfoForm : Form
    {
        Button loadTemplateButton = new Button(); // US7
        public FormattingInfoForm()
        {
            // TODO -> US4

            // LoadTemplateButton
            loadTemplateButton.Text = "Load Template";
            loadTemplateButton.Click += loadTemplateButton_Clicked;
            this.Controls.Add(loadTemplateButton);
        }

        private void loadTemplateButton_Clicked(object sender, EventArgs e)
        {
            
        }


    }
}