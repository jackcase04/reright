using ReRight.UI;
using System.Windows.Forms;
using System;

class Program
{
    // [STAThread]="Single Threaded Apartment" attribute. Needed for the main thread, 
    // otherwise WinForms doesn't play nicely with COM objects (like file browser)
    [STAThread]
    static void Main()
    {
        // Standard WinForms startup; must run before any form is created.
        Application.EnableVisualStyles(); //Adds basic styles to form.
        Application.SetCompatibleTextRenderingDefault(false);

        // Splash screen runs modally and closes itself after its fade-out.
        using (StartupScreenForm splash = new StartupScreenForm())
        {
            splash.ShowDialog();
        }

        // One message loop for one main window; every other screen is a page inside it.
        HostForm hostForm = new HostForm();
        hostForm.NavigateTo(new OfficeSelectForm(hostForm));
        Application.Run(hostForm);
    }
}
