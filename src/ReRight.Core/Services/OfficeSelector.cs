using System;
using System.Runtime.InteropServices;
using WordInterop = Microsoft.Office.Interop.Word;

namespace ReRight.Core.Services
{
    public class OfficeSelector
    {

        private WordInterop.Application word;

        //Eventual place for other Office software instances

        ///<summary>Connects to an active Word instance, opening a new Word instance if required.</summary>
        ///<returns>Instance of Word Application.</returns>
        public WordInterop.Application ConnectToWord()
        {

            try
            {
                word = (WordInterop.Application)Marshal.GetActiveObject("Word.Application");
            }
            catch (COMException ce)
            {
                    //No attachable Word instance found. Attempt to open Word.
                    word = new WordInterop.Application();
                    //word.Visible = true; //For testing only. Visibility should be set to true when specific document chosen.
                    Console.WriteLine("Error connecting: ", ce); 
            }

            return word;

        }



    }
}
