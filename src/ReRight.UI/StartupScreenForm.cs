using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ReRight.UI
{
    public class StartupScreenForm : Form
    {

        PictureBox logoImage = new PictureBox();

        public StartupScreenForm()
        {
            Text = "ReRight | Loading...";

            // Windows Form Properties
            UseWaitCursor = true; // Spinning Circle Cursor
            StartPosition = FormStartPosition.CenterScreen;
            Size = new System.Drawing.Size(400, 150);
            TopMost = true; // I'n not sure if this is nessessarily nessessary, it could be annoying to a user
            MaximizeBox = false;
            MinimizeBox = false;
            ControlBox = false;
            FormBorderStyle = FormBorderStyle.None;
            Opacity = 1;

            // Logo
            logoImage.Image = Resources.ReRight_logo_1;
            logoImage.SizeMode = PictureBoxSizeMode.AutoSize;
            logoImage.Location = new System.Drawing.Point(25, 15);

            this.Controls.Add(logoImage);


            this.Load += StartupScreenForm_Load; 


        }

        // Since class constructor is non async we need to create an async loader to await the delay completion and then transition to next screen
        private async void StartupScreenForm_Load(object sender, EventArgs e)
        {
            await FadeOutForm();
            this.Close();

        }

        private async Task FadeOutForm()
        {
            await Task.Delay(200);
            for (int i = 0; i < 20; i++)
            {
                this.Opacity -= 0.05;
                await Task.Delay(1);
            }
        }

        

    }

}