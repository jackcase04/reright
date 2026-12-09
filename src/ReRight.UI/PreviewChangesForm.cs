using System;
using System.Windows.Forms;
using MaterialSkin.Controls;
using static MaterialSkin.MaterialSkinManager;

namespace ReRight.UI
{
    public class PreviewChangesForm : Form
    {
        private readonly INavigator navigator;
        private readonly Action acceptChanges;
        private readonly Action denyChanges;
        private bool changesHandled;

        public PreviewChangesForm(
            INavigator navigator,
            string documentName,
            Action acceptChanges,
            Action denyChanges)
        {
            this.navigator = navigator ?? throw new ArgumentNullException(nameof(navigator));
            this.acceptChanges = acceptChanges ?? throw new ArgumentNullException(nameof(acceptChanges));
            this.denyChanges = denyChanges ?? throw new ArgumentNullException(nameof(denyChanges));

            Text = "ReRight | Preview Changes";
            BuildLayout(documentName);
            Disposed += HandleDisposed;
        }

        private void BuildLayout(string documentName)
        {
            const int pagePadding = 32;
            TableLayoutPanel grid = UiFactory.Grid(1, 5);
            grid.Padding = new Padding(pagePadding);
            grid.RowStyles[0] = new RowStyle(SizeType.Percent, 25f);
            grid.RowStyles[1] = new RowStyle(SizeType.AutoSize);
            grid.RowStyles[2] = new RowStyle(SizeType.AutoSize);
            grid.RowStyles[3] = new RowStyle(SizeType.AutoSize);
            grid.RowStyles[4] = new RowStyle(SizeType.Percent, 25f);

            MaterialLabel documentLabel = UiFactory.Heading(
                "Currently Editing: " + (string.IsNullOrWhiteSpace(documentName) ? "Untitled document" : documentName),
                fontType.H6);
            grid.Controls.Add(documentLabel, 0, 1);

            MaterialLabel title = UiFactory.Heading("Preview Changes", fontType.H4);
            grid.Controls.Add(title, 0, 2);

            MaterialLabel subtitle = UiFactory.Heading(
                "Review the changes in the open Word document.",
                fontType.Subtitle1);
            grid.Controls.Add(subtitle, 0, 3);

            FlowLayoutPanel actions = UiFactory.FlowPanel();
            actions.Anchor = AnchorStyles.None;
            actions.Controls.Add(UiFactory.PrimaryBtn("Deny", DenyChanges));
            actions.Controls.Add(UiFactory.PrimaryBtn("Accept", AcceptChanges));
            grid.Controls.Add(actions, 0, 4);

            Controls.Add(grid);
        }

        private void DenyChanges(object sender, EventArgs e)
        {
            CompleteChanges(denyChanges);
            navigator.GoBack();
        }

        private void AcceptChanges(object sender, EventArgs e)
        {
            CompleteChanges(acceptChanges);
            navigator.GoBack();
            navigator.GoBack();
        }

        private void HandleDisposed(object sender, EventArgs e)
        {
            if (!changesHandled)
            {
                CompleteChanges(denyChanges);
            }
        }

        private void CompleteChanges(Action action)
        {
            if (changesHandled)
            {
                return;
            }

            changesHandled = true;
            action();
        }
    }
}
