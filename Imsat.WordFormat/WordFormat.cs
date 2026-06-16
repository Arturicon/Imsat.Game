using Microsoft.Office.Interop.Word;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Word = Microsoft.Office.Interop.Word;


namespace Imsat.Formats
{
    public partial class WordFormat
    {
        public class WordBuilder : IBuilder
        {
            private Word.Application _wordApp;
            private readonly WordConfig _wordConfig;

            public WordBuilder(WordConfig wordConfig)
            {
                this._wordConfig = wordConfig;
            }
            public WordBuilder()
            {
                _wordConfig = new WordConfig();
            }

            public void Serialize(ISelected selected)
            {
                InitApllication();
                var wordDocument = CreateDocument();
                SetPageOrientation();
                CreateElements(selected, wordDocument);
                TrySaveFile(wordDocument);

                if(_wordConfig.CloseAfterDone)
                {
                    CloseWord(wordDocument);
                }
            }

            private void TrySaveFile(Document wordDocument)
            {
                if (!_wordConfig.Visible)
                {
                    if (!string.IsNullOrEmpty(_wordConfig.SavePath))
                    {
                        wordDocument.SaveAs2(_wordConfig.SavePath);
                    }
                }
            }

            private void SetPageOrientation()
            {
                if(_wordConfig.IsAlbum)
                    _wordApp.Selection.Range.PageSetup.Orientation = WdOrientation.wdOrientLandscape;
            }
            private void CreateElements(ISelected selected, Word.Document wordDocument)
            {               
                var tableBuilder = new TableBuilder(_wordApp, wordDocument);
                var textBuilder = new TextBuilder(_wordApp);
                var visitor = new Visitor(tableBuilder, textBuilder);
                foreach (var elem in selected)
                {
                    CreateParagraphs(wordDocument);
                    elem.ExportElement(visitor);
                    MovePointer();
                }
            }
            private void InitApllication()
            {
                try
                {
                    _wordApp = new Word.Application();
                    _wordApp.Visible = _wordConfig.Visible;
                }
                catch { throw; }
            }


            private void CreateParagraphs(Word.Document wDoc)
            {
                object oMissing = Type.Missing;
                wDoc.Paragraphs.Add(ref oMissing);
            }

            private void MovePointer()
            {
                object unit = Word.WdUnits.wdStory;
                object extend = Word.WdMovementType.wdMove;
                _wordApp.Selection.EndKey(ref unit, ref extend);
            }


            private Word.Document CreateDocument()
            {
                Word.Document wordDocument = _wordApp.Documents.Add();
                return wordDocument;
            }

            private void CloseWord(Word.Document document)
            {
                object saveChanges = Word.WdSaveOptions.wdPromptToSaveChanges;
                object originalFormat = Word.WdOriginalFormat.wdWordDocument;
                object routeDocument = Type.Missing;
                document.Close();
                _wordApp.Quit(ref saveChanges, ref originalFormat, ref routeDocument);
                _wordApp = null;
            }
        }
    }
}
