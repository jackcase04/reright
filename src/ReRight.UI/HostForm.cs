using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ReRight.UI
{
    /// <summary>
    /// The application's top-level window. Each screen is embedded in this window as a form. 
    /// A history stack is used to recall and return to prior pages. 
    /// </summary>
    public class HostForm : ReRightForm, INavigator
    {
        private const int NavBarHeight = 40;
        private const int BtnWidth = 110;
        private const int BtnHeight = 28;

        private readonly Panel contentPanel = new Panel();
        private readonly Panel navBar = new Panel();
        private readonly Button backButton = new Button();

        private readonly Stack<Form> history = new Stack<Form>();
        private Form current;

        private FormWindowState lastState = FormWindowState.Maximized;

        public HostForm()
        {
            Text = "ReRight";
            //Screen dimension controls (moved here from OfficeSelectForm, since this is now the only window)
            WindowState = FormWindowState.Maximized; //Application defaults to full screen.
            Resize += Form_RestoreDown; //Flexible resizing on restore down.
            DoubleBuffered = true; //Reduces flicker when pages are swapped.

            contentPanel.Dock = DockStyle.Fill;

            UiFactory.ApplyTheme(this);

            backButton.Text = "< Back";
            backButton.Width = BtnWidth;
            backButton.Height = BtnHeight;
            backButton.Location = new Point(8, (NavBarHeight - BtnHeight) / 2);
            backButton.Click += (sender, e) => GoBack();

            navBar.Dock = DockStyle.Top;
            navBar.Height = NavBarHeight;
            navBar.Visible = false; //Only shown when there is a page to go back to.
            navBar.Controls.Add(backButton);

            Controls.Add(contentPanel);
            Controls.Add(navBar);
            contentPanel.BringToFront(); //Fill control must be docked last so it doesn't sit under the nav bar.
        }

        public bool CanGoBack => history.Count > 0;

        public void NavigateTo(Form page)
        {
            if (current != null)
            {
                history.Push(current); //Keep it alive (just hidden) so its state is still there on Back.
            }
            ShowPage(page);
        }

        public void GoBack()
        {
            if (!CanGoBack) return;

            Form leaving = current;
            ShowPage(history.Pop());
            leaving.Dispose(); //The page we left is finished; Dispose also removes it from contentPanel.
        }

        private void ShowPage(Form page)
        {
            if (page.TopLevel)
            {
                //First time this page is shown: turn the Form into an embeddable control.
                page.TopLevel = false; //Required before a Form can be added to another control.
                page.FormBorderStyle = FormBorderStyle.None;
                page.Dock = DockStyle.Fill;
                UiFactory.StylePage(page); //Theme background behind the page's cards and controls.
                contentPanel.Controls.Add(page);
            }

            contentPanel.SuspendLayout();
            page.Show();
            page.BringToFront();
            if (current != null && current != page)
            {
                current.Hide(); //Hide the old page only after the new one is visible, so nothing flashes blank.
            }
            current = page;
            contentPanel.ResumeLayout();

            Text = page.Text; //Pages keep setting their own Text; it becomes the window title.
            navBar.Visible = CanGoBack;
        }

        private void Form_RestoreDown(object sender, EventArgs e)
        {
            //Check if resized. (This check must be here, or there will be an infinite resize loop.) 
            if (WindowState == FormWindowState.Normal && lastState == FormWindowState.Maximized)
            {
                //Get physical screen dimensions
                var screenWidth = Screen.PrimaryScreen.Bounds.Width;
                var screenHeight = Screen.PrimaryScreen.Bounds.Height;

                //Compute target size
                Width = (int)(screenWidth * 0.60);
                Height = (int)(screenHeight * 0.60);

                //Center window on screen after resizing
                Left = (screenWidth - Width) / 2;
                Top = (screenHeight - Height) / 2;
            }

            lastState = WindowState;
        }
    }
}
