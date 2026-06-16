namespace Imsat.Formats
{
    public partial class WordFormat
    {
        class Visitor : IVisitor
        {
            private readonly TableBuilder _tableBuilder;
            private readonly TextBuilder _textBuilder;

            public Visitor(TableBuilder tableBuilder, TextBuilder textBuilder)
            {
                _tableBuilder = tableBuilder;
                _textBuilder = textBuilder;
            }
            public void ExportTable(ITable table)
            {
                _tableBuilder.ExportTable(table);
            }

            public void ExportText(IText text, TextConfig textConfig)
            {
                _textBuilder.ExportText(text, textConfig);
            }
        }
    }
}
