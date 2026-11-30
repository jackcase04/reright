using Word = Microsoft.Office.Interop.Word;

namespace ReRight.Core.Formatters
{
    public class WordCuiFormatter
    {
        private readonly Word.Application wordApp;
        private Word.Document document;

        public WordCuiFormatter(Word.Application wordApp)
        {
            this.wordApp = wordApp;
        }

        public void OpenDocument(string path)
        {
            document = wordApp.Documents.Open(path);

            // This is just for now so that you can see the document being edited when you press the button
            Word.HeaderFooter header = document.Sections[1].Headers[Word.WdHeaderFooterIndex.wdHeaderFooterPrimary];
            header.Range.Text = "";
        }

        public void AddHeader()
        {
            Word.HeaderFooter header = document.Sections[1].Headers[Word.WdHeaderFooterIndex.wdHeaderFooterPrimary];
            header.Range.Text = "CUI";

            document.Save();
        }
    }
}
