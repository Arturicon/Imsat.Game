using Imsat.Formats;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Imsat.Game.WpfPresentation.WordReports
{
    internal class ParamWordReport
    {
        private readonly ISelected _data;
        public ParamWordReport(IEnumerable<Dictionary<string, object>> values)
        {
            if (!values.Any())
                return;

            var dataForWord = new List<ISelectedElement>();
            var text = new Text { Value = "Показатели", TextConfig = new TextConfig { Size = 12, Bold = 10 } };
            var table = new Table();
            var cells = new List<Cell>();

            var columnWidths = GetColumsWidths(values.First().Count - 1);
            int row = 1, col = 1, index = -1;
            foreach (var cell in values.First().Keys)
            {
                index++;
                if (index == 0)
                    continue;
                cells.Add(new Cell { Text = cell, Row = row, Column = col, Width = columnWidths[index - 1], Height = 20 });
                col++;
            }

            foreach (var value in values)
            {
                col = 1;
                index = -1;
                row++;
                foreach (var cell in value.Values)
                {
                    index++;
                    if (index == 0)
                        continue;
                    cells.Add(new Cell { Text = cell.ToString(), Row = row, Column = col, Width = columnWidths[index - 1], Height = 20 });
                }
            }
            table.ColumnCount = values.First().Count() - 1;
            table.RowCount = values.Count() + 1;
            table.Cells = cells;
            dataForWord.AddRange(new ISelectedElement[] { text, table });
            _data = new Selected(dataForWord);
        }

        private int[] GetColumsWidths(int columnCount)
        {
            int[] columnWidths = new int[columnCount];
            int totalWidth = 100;

            // Calculate the width for the first column (the biggest but not equal to the total width)
            columnWidths[0] = 10 + (totalWidth / columnCount);

            // Calculate the width for the third column (equal widths)
            columnWidths[1] = (totalWidth - columnWidths[0]) / (columnCount - 1);

            // Set equal width for the rest of the columns (starting from index 3)
            for (int i = 2; i < columnCount; i++)
            {
                columnWidths[i] = columnWidths[1];
            }

            return columnWidths;
        }
        public void Serialize(IBuilder builder)
        {
            builder.Serialize(_data);
        }
    }
}
