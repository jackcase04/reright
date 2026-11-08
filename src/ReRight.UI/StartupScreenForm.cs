using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ReRight.UI
{
    public class StartupScreenForm : Form
    {

        System.Windows.Forms.ProgressBar startupProgressBar = new System.Windows.Forms.ProgressBar();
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

            // Logo
            logoImage.Image = Resources.ReRight_logo_1;
            logoImage.SizeMode = PictureBoxSizeMode.AutoSize;
            // Center logo on form
            logoImage.Location = new System.Drawing.Point(
                (this.ClientSize.Width - logoImage.Width) / 2,
                (this.ClientSize.Height - logoImage.Height) / 2
            );

            this.Controls.Add(logoImage);

            // Create and Display Progress Bar
            startupProgressBar.Size = new System.Drawing.Size(250, 25);
            startupProgressBar.Location = new System.Drawing.Point(
                (this.ClientSize.Width - startupProgressBar.Width) / 2,
                115
                );


            this.Controls.Add(startupProgressBar);

            this.Load += StartupScreenForm_Load; // Loads loader that loads run progress bar function because async


        }

        // Since class constructor is non async we need to create an async loader to await the progress bar completion and then transition to next screen
        private async void StartupScreenForm_Load(object sender, EventArgs e)
        {
            await RunProgressBar(2000);
            this.Close();

        }

        private async Task RunProgressBar(int time_ms)
        {
            startupProgressBar.Minimum = 0;
            startupProgressBar.Maximum = 100;
            startupProgressBar.Value = 0;
            startupProgressBar.Step = 20; // 5 steps to get to 100

            int delay_per_step = (int)(time_ms / 5); 

            // run delay per step 5 times to get to 100
            for(int i = 0; i < 5; i++)
            {
                // this if else chain changes the delay of each step for cool effect. Can be removed if deemed stupid
                if (i == 0 || i == 1)
                {
                    await Task.Delay(delay_per_step * 2);
                }
                else if (i == 2 || i == 3)
                {
                    await Task.Delay(delay_per_step / 2);
                }
                else
                {
                    await Task.Delay(delay_per_step);
                }

                startupProgressBar.PerformStep();
            }

            // one final transition for the sake of looks
            await Task.Delay(200);
        }

    }

}