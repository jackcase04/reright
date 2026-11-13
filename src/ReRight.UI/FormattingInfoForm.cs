using ReRight.Core.Models;
using ReRight.Core.Services;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Forms;

namespace ReRight.UI
{
    public class FormattingInfoForm : Form
    {
        FormattingInfo formattingInfo = new FormattingInfo();
        JSONHandler json = new JSONHandler();
        Button loadTemplateButton = new Button(); // US7
        public FormattingInfoForm()
        {
            // TODO -> US4


            formattingInfo.Acronym = "TESTACRONYM"; // Fpr Testing purposes
            // LoadTemplateButton
            loadTemplateButton.Text = "Load Template";
            loadTemplateButton.Click += loadTemplateButton_Clicked;
            this.Controls.Add(loadTemplateButton);
        }

        private void loadTemplateButton_Clicked(object sender, EventArgs e)
        {
            Console.WriteLine(formattingInfo.Acronym); // for testing
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                Multiselect = false // prevent multiple file selections
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Possibly perform check to see if current formattingInfo is saved, part of US6
                try
                {
                    json.LoadFromPath(openFileDialog.FileName);
                }
                catch(JsonException ex)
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
                this.formattingInfo = json.Get(); // update this forms formattingInfo attribute

            }
            // Perform Screen update, or close screen and open identical one with new formattingInfo, not sure what to do
            // for now just print to show that it works
            Console.WriteLine(formattingInfo.Acronym);
        }


    }
}