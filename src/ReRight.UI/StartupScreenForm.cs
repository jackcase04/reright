using System;
using System.Windows.Forms;

namespace ReRight.UI
{
    public class StartupScreenForm : Form
    {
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

            //Logo
            PictureBox pb = new PictureBox();

            pb.Image = Resources.ReRight_logo_1;
            pb.SizeMode = PictureBoxSizeMode.AutoSize;
            this.Controls.Add(pb);
            //Center logo on form
            pb.Location = new System.Drawing.Point(
                (this.ClientSize.Width - pb.Width) / 2,
                (this.ClientSize.Height - pb.Height) / 2
            );



            /*
             * Todo 
             * Progress bar funtion runs, await completion
             * Move to next screen (OfficeSelectForm())
             * Hide this screen
             */



        }
    }
}