using ReRight.UI;
using System;
using System.Windows.Forms;
using System;

class Program
{
    // [STAThread]="Single Threaded Apartment" attribute. Needed for the main thread, 
    // otherwise WinForms doesn't play nicely with COM objects (like file browser)
    [STAThread]
    static void Main()
    {
        Application.Run(new StartupScreenForm());
        Application.Run(new FormattingInfoForm());
    }
}
