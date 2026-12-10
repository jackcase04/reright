using ReRight.Core.Formatters;
using System.Windows.Forms;
using WordInterop = Microsoft.Office.Interop.Word;

namespace ReRight.Core.Services
{
    public class DocumentSelector
    {

        public string OpenWordDocument(WordCuiFormatter formatter, WordInterop.Application word)
        {
            //Open word document from file browser
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Word Documents (*.docx)|*.docx";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                formatter.OpenDocument(openFileDialog.FileName);
                word.Visible = true;
                return openFileDialog.FileName;
            }

            return null;
        }

        //Eventual location for functions that open docs of other types.


    }
}
