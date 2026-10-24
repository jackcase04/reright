using System;
using System.Windows.Forms;
using ReRight.Core.Formatters;

using WordInterop = Microsoft.Office.Interop.Word;

namespace ReRight.UI
{
    public class OfficeSelectForm : Form
    {

        private readonly OfficeSelector selector = new OfficeSelector();
        private WordInterop.Application word;

        public OfficeSelectForm() {

            Text = "Select Office Software";
            Width = 600;
            Height = 300;

            Controls.Add(WordGroupBox()); 
        
        }

        //Form Objects
        private GroupBox WordGroupBox()
        {
            GroupBox group = new GroupBox();
            group.Text = "Word";
            group.Left = 30;
            group.Top = 30;
            group.Width = 160;
            group.Height = 80; 

            group.Controls.Add(WordConnectBtn());

            return group;
        }

        private Button WordConnectBtn()
        {
            Button button = new Button();
            button.Text = "Connect";
            button.Width = 120;
            button.Left = 20;
            button.Top = 50;
            button.Click += WordConnectBtn_Clicked;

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

    }
}
