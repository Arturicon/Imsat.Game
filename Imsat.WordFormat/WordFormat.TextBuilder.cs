using Microsoft.Office.Interop.Word;
using Word = Microsoft.Office.Interop.Word;


namespace Imsat.Formats
{
    public partial class WordFormat
    {
        class TextBuilder
        {
            private readonly Word.Application _wordApp;

            public TextBuilder(Word.Application wordApp)
            {
                _wordApp = wordApp;
            }
            internal void ExportText(IText text, TextConfig textConfig)
            {
                SetStyle(textConfig);

                _wordApp.Selection.Range.Text = text.Value;
            }

            private void SetStyle(TextConfig textConfig)
            {
                if (textConfig != null)
                {
                    _wordApp.Selection.Range.Font.Bold = textConfig.Bold != null ? (int)textConfig.Bold : _wordApp.Selection.Range.Font.Bold;
                    _wordApp.Selection.Range.Font.Size = textConfig.Size != null ? (int)textConfig.Size : _wordApp.Selection.Range.Font.Size;
                }
            }
        }
    }
}
