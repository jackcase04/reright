using ReRight.Core.Formatters;
using System.Windows.Forms;

namespace ReRight.Core.Services
{
    public class DocumentSelector
    {

        public void OpenWordDocument(WordCuiFormatter formatter)
        {
            
            //Open word document from file browser
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Word Documents (*.docx)|*.docx";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                formatter.OpenDocument(openFileDialog.FileName);

            }
        }

        //Eventual location for functions that open docs of other types.


    }
}
