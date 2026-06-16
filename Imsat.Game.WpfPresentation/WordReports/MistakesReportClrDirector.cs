using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Imsat.Formats;
using Imsat.Game.DTO;

namespace Imsat.Game.WpfPresentation.WordReports
{
    public class MistakesReportClrDirector
    {
        private readonly ISelected _data;
        public MistakesReportClrDirector(MemberReportDto report)
        {
            var dataForWord = new List<ISelectedElement>();
            var member = new Text { Value = report.MemberName };
            dataForWord.Add(member);
            foreach (var station in report.StationReports)
            {
                var stationName = new Text { Value = $"Станция {station.StationName}" };
                var tableTitle = new Text { Value = "Отчет по поездам" };
                var trainTable = GetTrainTable(station.MistakeReport);
                var operTitle = new Text { Value = "Отчет по операциям" };
                var operTable = GetOperationTable(station.MistakeReport);
                var mistakeTitle = new Text { Value = "Прочие ошибки" };
                var mistakeTable = GetMistakeTable(station.MistakeReport);
                dataForWord.AddRange(new ISelectedElement[] { stationName, tableTitle, trainTable, operTitle, operTable, mistakeTitle, mistakeTable });
            }
            _data = new Selected(dataForWord);
        }

        private Table GetTrainTable(MistakeReportDto report)
        {
            var wrongTables = report.AllTrains.Where(x => !x.IsCorrect);
            var cells = new List<ICell>();
            int row = 0;

            cells.Add(new Cell { Text = "Номер", Width = 10, Height = 20, ColumnSpan = 1, RowSpan = 1, Row = row });
            cells.Add(new Cell { Text = "Поезд", Width = 20, Height = 20, ColumnSpan = 1, RowSpan = 1, Row = row });
            cells.Add(new Cell { Text = "Ошибки", Width = 70, Height = 20, ColumnSpan = 1, RowSpan = 1, Row = row });
            foreach (var train in wrongTables)
            {
                row++;
                var mistakeText = train.Mistakes.Select(x => $"*{x.Description}").Aggregate((x, y) => $@"{x}{Environment.NewLine}{y}");
                cells.Add(new Cell { Text = row.ToString(), Width = 10, Height = 20, ColumnSpan = 1, RowSpan = 1, Row = row });
                cells.Add(new Cell { Text = train.Name, Width = 20, Height = 20, ColumnSpan = 1, RowSpan = 1, Row = row });
                cells.Add(new Cell { Text = mistakeText, Width = 70, Height = 20, ColumnSpan = 1, RowSpan = 1, Row = row });
            }
            var table = new Table
            {
                Cells = cells,
                ColumnCount = 3,
                RowCount = wrongTables.Count() + 1
            };
            return table;
        }
        private Table GetOperationTable(MistakeReportDto report)
        {
            var operations = report.OperationsWithMistake;
            var cells = new List<ICell>();
            int row = 0;

            cells.Add(new Cell { Text = "Номер", Width = 10, Height = 20, ColumnSpan = 1, RowSpan = 1, Row = row });
            cells.Add(new Cell { Text = "Операции", Width = 20, Height = 20, ColumnSpan = 1, RowSpan = 1, Row = row });
            cells.Add(new Cell { Text = "Ошибки", Width = 70, Height = 20, ColumnSpan = 1, RowSpan = 1, Row = row });
            foreach (var operation in operations)
            {
                row++;
                var mistakeText = operation.Mistakes.Select(x => $"*{x.Description}").Aggregate((x, y) => $@"{x}{Environment.NewLine}{y}");
                cells.Add(new Cell { Text = row.ToString(), Width = 10, Height = 20, ColumnSpan = 1, RowSpan = 1, Row = row });
                cells.Add(new Cell { Text = operation.Name, Width = 20, Height = 20, ColumnSpan = 1, RowSpan = 1, Row = row });
                cells.Add(new Cell { Text = mistakeText, Width = 70, Height = 20, ColumnSpan = 1, RowSpan = 1, Row = row });
            }
            var table = new Table
            {
                Cells = cells,
                ColumnCount = 3,
                RowCount = operations.Count() + 1
            };
            return table;
        }

        private static Table GetMistakeTable(MistakeReportDto report)
        {
            var mistakes = report.OtherMistakes;
            var cells = new List<ICell>();
            int row = 0;

            cells.Add(new Cell { Text = "Номер", Width = 10, Height = 20, ColumnSpan = 1, RowSpan = 1, Row = row });
            cells.Add(new Cell { Text = "Субъект", Width = 20, Height = 20, ColumnSpan = 1, RowSpan = 1, Row = row });
            cells.Add(new Cell { Text = "Ошибка", Width = 70, Height = 20, ColumnSpan = 1, RowSpan = 1, Row = row });
            foreach (var mistake in mistakes)
            {
                row++;
                cells.Add(new Cell { Text = row.ToString(), Width = 10, Height = 20, ColumnSpan = 1, RowSpan = 1, Row = row });
                cells.Add(new Cell { Text = mistake.Subject, Width = 20, Height = 20, ColumnSpan = 1, RowSpan = 1, Row = row });
                cells.Add(new Cell { Text = mistake.Description, Width = 70, Height = 20, ColumnSpan = 1, RowSpan = 1, Row = row });
            }
            var table = new Table
            {
                Cells = cells,
                ColumnCount = 3,
                RowCount = mistakes.Count() + 1
            };
            return table;
        }


        public void Serialize(IBuilder builder)
        {
            builder.Serialize(_data);
        }
    }
}
