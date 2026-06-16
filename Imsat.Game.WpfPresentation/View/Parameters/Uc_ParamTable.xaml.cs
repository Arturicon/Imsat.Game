using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Imsat.Game.WpfPresentation.View
{
    /// <summary>
    /// Interaction logic for Uc_ParamTable.xaml
    /// </summary>
    public partial class Uc_ParamTable : UserControl
    {
        public ObservableCollection<dynamic> Results { get; set; } = new ObservableCollection<dynamic>();
        public static Uc_ParamTable Instance { get; private set; }
        public Uc_ParamTable()
        {
            InitializeComponent();
            (listDataTransfer.Items as INotifyCollectionChanged).CollectionChanged += Uc_ParamTable_CollectionChanged;
            Instance = this;
        }

        private void Uc_ParamTable_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            BuildParamTable();

        }

        public void BuildParamTable()
        {
            dataGrid1.Columns.Clear();
            Results.Clear();

            //this collection serve for get data from vm 
            var rows = listDataTransfer.Items.OfType<IDictionary<string, object>>();
            var columns = rows.SelectMany(d => d.Keys).Distinct(StringComparer.OrdinalIgnoreCase);

            int index = 0;
            foreach (string text in columns)
            {
                // now set up a column and binding for each property
                var column = new DataGridTextColumn
                {
                    Header = text,
                    Binding = new Binding(text)
                };
                dataGrid1.Columns.Add(column);

                //if (index != 1)
                //    column.Width = DataGridLength.Auto;
                //else
                //    column.MinWidth = 330;
                index++;
            }

            foreach (Dictionary<string, object> item in listDataTransfer.Items)
            {
                IDictionary<string, object> expando = new ExpandoObject();
                foreach (var pair in item)
                {
                    expando[pair.Key] = pair.Value;
                }
                Results.Add(expando);
            }
        }
    }
}
