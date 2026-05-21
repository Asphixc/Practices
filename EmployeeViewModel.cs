using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using CompanyCRUD.DataAccess;
using CompanyCRUD.Models;

namespace CompanyCRUD.ViewModels
{
    public class EmployeeViewModel : INotifyPropertyChanged
    {
        private readonly EmployeeRepository _repository;

        // Все сотрудники из базы
        private ObservableCollection<Employee> _allEmployees = new ObservableCollection<Employee>();

        // Отфильтрованная коллекция для отображения
        public ObservableCollection<Employee> FilteredEmployees { get; private set; }

        private Employee _selectedEmployee;
        private Employee _currentEmployee = new Employee();
        private string _searchText = "";

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                ApplyFilter();                    // Живая фильтрация
            }
        }

        public Employee SelectedEmployee
        {
            get => _selectedEmployee;
            set
            {
                _selectedEmployee = value;
                OnPropertyChanged(nameof(SelectedEmployee));

                if (value != null)
                {
                    CurrentEmployee = new Employee
                    {
                        Id = value.Id,
                        FullName = value.FullName,
                        Position = value.Position,
                        Department = value.Department,
                        Salary = value.Salary
                    };
                }
            }
        }

        public Employee CurrentEmployee
        {
            get => _currentEmployee;
            set { _currentEmployee = value; OnPropertyChanged(nameof(CurrentEmployee)); }
        }

        // Команды
        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ClearCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand ClearSearchCommand { get; }

        public EmployeeViewModel()
        {
            _repository = new EmployeeRepository();
            FilteredEmployees = new ObservableCollection<Employee>();

            // Инициализация команд
            AddCommand = new RelayCommand(AddEmployee);
            UpdateCommand = new RelayCommand(UpdateEmployee);
            DeleteCommand = new RelayCommand(DeleteEmployee);
            ClearCommand = new RelayCommand(ClearFields);
            SearchCommand = new RelayCommand(ApplyFilter);
            ClearSearchCommand = new RelayCommand(ClearSearch);

            LoadEmployees();
        }

        private void LoadEmployees()
        {
            _allEmployees.Clear();
            foreach (var emp in _repository.GetAll())
                _allEmployees.Add(emp);

            ApplyFilter();
        }

        // Основной метод фильтрации
        private void ApplyFilter()
        {
            FilteredEmployees.Clear();

            var filtered = _allEmployees.Where(e =>
                string.IsNullOrEmpty(SearchText) ||
                e.FullName.ToLower().Contains(SearchText.ToLower()) ||
                e.Position.ToLower().Contains(SearchText.ToLower()) ||
                e.Department.ToLower().Contains(SearchText.ToLower())
            );

            foreach (var emp in filtered)
                FilteredEmployees.Add(emp);
        }

        private void ClearSearch()
        {
            SearchText = "";
            ApplyFilter();
        }

        // Остальные методы (Add, Update, Delete, Validate) — без изменений
        private void AddEmployee()
        {
            if (!ValidateEmployee()) return;
            try
            {
                _repository.Add(CurrentEmployee);
                LoadEmployees();
                ClearFields();
                MessageBox.Show("Сотрудник успешно добавлен!");
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private void UpdateEmployee()
        {
            if (SelectedEmployee == null || !ValidateEmployee()) return;
            try
            {
                CurrentEmployee.Id = SelectedEmployee.Id;
                _repository.Update(CurrentEmployee);
                LoadEmployees();
                MessageBox.Show("Данные успешно обновлены!");
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private void DeleteEmployee()
        {
            if (SelectedEmployee == null) return;
            if (MessageBox.Show("Удалить сотрудника?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _repository.Delete(SelectedEmployee.Id);
                LoadEmployees();
                ClearFields();
            }
        }

        private void ClearFields()
        {
            CurrentEmployee = new Employee();
            SelectedEmployee = null;
        }

        private bool ValidateEmployee()
        {
            if (string.IsNullOrWhiteSpace(CurrentEmployee.FullName))
            { MessageBox.Show("ФИО обязательно!"); return false; }
            if (string.IsNullOrWhiteSpace(CurrentEmployee.Position))
            { MessageBox.Show("Должность обязательна!"); return false; }
            if (string.IsNullOrWhiteSpace(CurrentEmployee.Department))
            { MessageBox.Show("Отдел обязателен!"); return false; }
            if (CurrentEmployee.Salary <= 0)
            { MessageBox.Show("Зарплата должна быть больше 0!"); return false; }
            return true;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}