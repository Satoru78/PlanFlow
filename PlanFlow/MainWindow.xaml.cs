using PlanFlow.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PlanFlow
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<WorkPlanViewModel> WorkPlans { get; set; }
        public MainWindow()
        {
            InitializeComponent();
            WorkPlans = new ObservableCollection<WorkPlanViewModel>
        {
            new WorkPlanViewModel { DetailTitle = "Корпус", DetailCode = "КРП-01", WorkerName = "Иван Иванов", Quantity = 20, PlanDate = DateTime.Now },
            new WorkPlanViewModel { DetailTitle = "Вал", DetailCode = "ВЛ-02", WorkerName = "Петр Петров", Quantity = 15, PlanDate = DateTime.Now.AddDays(-1) }
        };
            WorkPlanDataGrid.ItemsSource = WorkPlans;
        }

        private void LoadExcel_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Импорт из Excel пока не реализован :)");
        }

        private void WorkPlanDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (WorkPlanDataGrid.SelectedItem is WorkPlanViewModel selectedPlan)
            {
                var window = new DetailOperationsWindow(selectedPlan.DetailId);
                window.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите строку.");
            }
        }
    }
}
