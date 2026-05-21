using System.Windows;
using CompanyCRUD.ViewModels;

namespace CompanyCRUD
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new EmployeeViewModel(); // Привязка ViewModel
        }
    }
}