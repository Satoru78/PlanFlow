using PlanFlow.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Data.Entity;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PlanFlow
{
    /// <summary>
    /// Логика взаимодействия для DetailOperationsWindow.xaml
    /// </summary>
    public partial class DetailOperationsWindow : Window
    {
        public ObservableCollection<DetailOperationViewModel> Operations { get; set; }
        public DetailOperationsWindow(int detailId)
        {
            InitializeComponent();
            using (var db = new AppDbContext())
            {
                // работа с db
                var query = db.DetailOperations
                         .Include(dop => dop.Operation)
                         .Include(dop => dop.Worker)
                         .Include(dop => dop.OperationStatus)
                         .Where(dop => dop.IDDetail == detailId)
                         .ToList();

                Operations = new ObservableCollection<DetailOperationViewModel>(
                    query.Select(dop => new DetailOperationViewModel
                    {
                        OperationTitle = dop.Operation.Title,
                        WorkerFullName = dop.Worker.FirstName + " " + dop.Worker.LastName,
                        Status = dop.OperationStatus.Title,
                        DoneQuantity = int.TryParse(dop.QuantityDone, out var val) ? val : 0,
                        TotalQuantity = db.WorkPlans.FirstOrDefault(wp => wp.IDDetail == detailId)?.Quantity ?? 0
                    }));

            }
            OperationsDataGrid.ItemsSource = Operations;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Изменения сохранены (пока что только визуально)");
        }
    }
}
