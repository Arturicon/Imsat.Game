using Imsat.Formats;
using Imsat.Game.DTO;
using System.Collections.Generic;

namespace Imsat.Game.WpfPresentation.WordReports
{
    internal class RankingWordReport
    {
        private readonly ISelected _data;
        public RankingWordReport(RankingReportDto rankingReport)
        {
            var dataForWord = new List<ISelectedElement>();
            var memberText = new Text { Value = rankingReport.MemberName };
            var scoreText = new Text { Value = $"Общий бал: {rankingReport.Score.ToString("N2")}" };
            var table = new Table();
            var cells = new List<ICell>
            {
                new Cell { Text = "Фактор", Column = 1, Row = 0, Width = 80, Height = 20 },
                new Cell { Text = "Вычтено баллов", Column = 2, Row = 0, Width = 20, Height = 20 }
            };
            for (var i = 0; i < rankingReport.Details.Count; i++)
            {
                cells.Add(new Cell { Text = rankingReport.Details[i].Name, Column = 1, Row = i + 1, Width = 80, Height = 20 });
                cells.Add(new Cell { Text = $"-{rankingReport.Details[i].Score.ToString("N2")}", Column = 2, Row = i + 1, Width = 20, Height = 20 });
            }
            table.Cells = cells;
            table.ColumnCount = 2;
            table.RowCount = rankingReport.Details.Count;
            dataForWord.AddRange(new ISelectedElement[] { memberText, scoreText, table });
            _data = new Selected(dataForWord);
        }

        public void Serialize(IBuilder builder)
        {
            builder.Serialize(_data);
        }
    }
}
