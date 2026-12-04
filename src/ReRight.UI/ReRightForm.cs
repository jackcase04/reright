using MaterialSkin.Controls;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

//Base form for every form in the ReRight app. Forms inherit styling from MaterialForm
//indirectly through this form, as well as resizing overrides for a smooth restore down
//transition. 
namespace ReRight.UI
{
    public class ReRightForm : MaterialForm
    {
        private const double RestoreScale = 0.60; //Restored window = 60% of the screen

        //Win32 values used to bring back the Windows min/max/restore animations
        private const int WS_CAPTION = 0x00C00000;
        private const int WM_NCCALCSIZE = 0x0083;

        [DllImport("user32.dll")]
        private static extern bool IsZoomed(IntPtr hWnd); //True when the window is maximized

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int Left, Top, Right, Bottom; }

        public ReRightForm()
        {
            UiFactory.ApplyTheme(this);

            //Sets the restored size first (centered), then maximize.
            //Windows remembers this size and restores straight to it.
            Rectangle work = Screen.PrimaryScreen.WorkingArea;
            StartPosition = FormStartPosition.Manual;
            Size = new Size((int)(work.Width * RestoreScale), (int)(work.Height * RestoreScale));
            Location = new Point(work.Left + (work.Width - Width) / 2, work.Top + (work.Height - Height) / 2);
            WindowState = FormWindowState.Maximized; //Application defaults to full screen.
        }

        //Window animations
        //MaterialForm is borderless, and Windows only animates windows that have a caption style.
        //This adds the caption style back so the animations can occur.
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.Style |= WS_CAPTION;
                return cp;
            }
        }

        //This stops Windows from drawing the native title bar that the caption style would add.
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_NCCALCSIZE && m.WParam != IntPtr.Zero)
            {
                if (IsZoomed(Handle))
                {
                    //Windows oversizes maximized captioned windows past the screen edges.
                    //Trim the window back to the working area so nothing gets cut off.
                    RECT rect = Marshal.PtrToStructure<RECT>(m.LParam);
                    Rectangle work = Screen.FromHandle(Handle).WorkingArea;
                    rect.Left = work.Left;
                    rect.Top = work.Top;
                    rect.Right = work.Right;
                    rect.Bottom = work.Bottom;
                    Marshal.StructureToPtr(rect, m.LParam, false);
                }
                m.Result = IntPtr.Zero;
                return;
            }
            base.WndProc(ref m);
        }
    }
}