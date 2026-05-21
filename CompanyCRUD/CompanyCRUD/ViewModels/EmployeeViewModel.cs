using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using CompanyCRUD.DataAccess;
using CompanyCRUD.Models;

namespace CompanyCRUD.ViewModels
{
    public class EmployeeViewModel : INotifyPropertyChanged
    {
        private readonly EmployeeRepository _repository;
        private Employee _selectedEmployee;
        private Employee _currentEmployee; // для добавления/редактирования

        public ObservableCollection<Employee> Employees { get; set; }

        public Employee SelectedEmployee
        {
            get => _selectedEmployee;
            set
            {
                _selectedEmployee = value;
                OnPropertyChanged(nameof(SelectedEmployee));
                if (value != null)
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

        public EmployeeViewModel()
        {
            _repository = new EmployeeRepository();
            Employees = new ObservableCollection<Employee>();
            CurrentEmployee = new Employee();

            AddCommand = new RelayCommand(AddEmployee);
            UpdateCommand = new RelayCommand(UpdateEmployee);
            DeleteCommand = new RelayCommand(DeleteEmployee);
            ClearCommand = new RelayCommand(ClearFields);

            LoadEmployees();
        }

        private void LoadEmployees()
        {
            Employees.Clear();
            foreach (var emp in _repository.GetAll())
                Employees.Add(emp);
        }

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
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void UpdateEmployee()
        {
            if (SelectedEmployee == null || !ValidateEmployee()) return;

            try
            {
                CurrentEmployee.Id = SelectedEmployee.Id;
                _repository.Update(CurrentEmployee);
                LoadEmployees();
                MessageBox.Show("Данные обновлены!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void DeleteEmployee()
        {
            if (SelectedEmployee == null) return;

            if (MessageBox.Show("Удалить сотрудника?", "Подтверждение",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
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

        // Валидация (обязательна по заданию)
        private bool ValidateEmployee()
        {
            if (string.IsNullOrWhiteSpace(CurrentEmployee.FullName))
            {
                MessageBox.Show("ФИО обязательно для заполнения!");
                return false;
            }
            if (string.IsNullOrWhiteSpace(CurrentEmployee.Position))
            {
                MessageBox.Show("Должность обязательна!");
                return false;
            }
            if (string.IsNullOrWhiteSpace(CurrentEmployee.Department))
            {
                MessageBox.Show("Отдел обязателен!");
                return false;
            }
            if (CurrentEmployee.Salary <= 0)
            {
                MessageBox.Show("Зарплата должна быть больше 0!");
                return false;
            }
            return true;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}