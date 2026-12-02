using System.Windows.Forms;

namespace ReRight.UI
{
    /// <summary>
    /// Lets a page ask the main window to switch pages, without needing to know about MainForm itself.
    /// </summary>
    public interface INavigator
    {
        /// <summary>Shows a new page, remembering the current one so the user can go back to it.</summary>
        void NavigateTo(Form page);

        /// <summary>Closes the current page and returns to the previous one.</summary>
        void GoBack();

        bool CanGoBack { get; }
    }
}
