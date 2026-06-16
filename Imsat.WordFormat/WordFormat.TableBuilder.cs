using System;
using System.Linq;
using Word = Microsoft.Office.Interop.Word;


namespace Imsat.Formats
{
    public partial class WordFormat
    {
        class TableBuilder
        {
            private readonly Word.Application _wordApp;
            private readonly Word.Document _wDoc;

            public TableBuilder(Word.Application wordApp, Word.Document wDoc)
            {
                _wordApp = wordApp;
                _wDoc = wDoc;
            }

            internal void ExportTable(ITable table)
            {
                var wTable = CreateTable(_wDoc, table.ColumnCount, table.RowCount);
                SetCellsSizeAndValue(_wDoc, wTable, table);
                SetStyle(wTable);
            }

            private static void SetStyle(Word.Table wTable)
            {
                for (var col = 1; col < wTable.Columns.Count+1; col++)
                {
                    wTable.Cell(1, col).Range.Shading.BackgroundPatternColor = Word.WdColor.wdColorGray35;
                }
            }

            private Word.Table CreateTable(Word.Document wDoc, int columns, int rows)
            {
                object defaultTableBehavior = Word.WdDefaultTableBehavior.wdWord9TableBehavior; //auto cell size
                object autoFitBehavior = Word.WdAutoFitBehavior.wdAutoFitWindow; //align columns width by width of window

                //Вставляем таблицу по месту курсора
                Word.Table wordTable = wDoc.Tables.Add(_wordApp.Selection.Range, rows, columns, ref defaultTableBehavior, ref autoFitBehavior);
                return wordTable;
            }

            private void SetCellsSizeAndValue(Word.Document wDoc, Word.Table wTable, ITable table)
            {
                int col = 1, row = 1, originCol = 1;
                int pastRow = table.Cells.First().Row;
                foreach (var cell in table.Cells)
                {
                    var cellBuilded = false;
                    if (IsNextRow(cell))
                    {
                        row++;
                        col = 1;
                        originCol = 1;
                    }
                    pastRow = cell.Row;

                    int loopInsurance = 1;
                    while (!cellBuilded)
                    {
                        TryBuildCell(cell, out cellBuilded);
                        LoopInsurance(ref loopInsurance);
                    }
                }

                void TryBuildCell(ICell cell, out bool cellBuilded)
                {
                    try
                    {
                        var wCell = wTable.Cell(row, col);
                        MergeCells(col, row, cell, wCell);
                        AddTextToCell(wCell, cell.Text);
                        SetCellSize(cell, wCell);
                        cellBuilded = true;
                    }
                    catch (Exception ex)
                    {
                        cellBuilded = false;
                    }
                    col++;
                    originCol++;
                }

                void MergeCells(int col, int row, ICell cell, Word.Cell begCell)
                {
                    var row2 = row + cell.RowSpan - 1;
                    var col2 = col + cell.ColumnSpan - 1;
                    originCol += (col2 - col);
                    if (row2 != row || col2 != col)
                    {
                        var endCell = wTable.Cell(row2, originCol);
                        MergeWordCells(wDoc, begCell, endCell);
                    }
                }

                bool IsNextRow(ICell cell)
                {
                    return cell.Row > pastRow;
                }
            }

            private void LoopInsurance(ref int loopInsurance)
            {
                loopInsurance++;
                if (loopInsurance > 50)
                    throw new Exception("Loop Insurance!");
            }
            private void MergeWordCells(Word.Document wDoc, Word.Cell cell1, Word.Cell cell2)
            {
                object begCell = cell1.Range.Start;
                object endCell = cell2.Range.End;
                Word.Range wordcellrange = wDoc.Range(ref begCell, ref endCell);
                wordcellrange.Select();
                _wordApp.Selection.Cells.Merge();
            }

            private void SetCellSize(ICell cell, Word.Cell wCell)
            {
                wCell.PreferredWidthType = Word.WdPreferredWidthType.wdPreferredWidthPercent;
                wCell.PreferredWidth = (float)cell.Width;
            }
            private void AddTextToCell(Word.Cell cell, string text)
            {
                var cellRange = cell.Range;
                cellRange.Text = text;
            }
        }
    }
}
