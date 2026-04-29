using System.Collections.ObjectModel;
using System.Data;
using Microsoft.Data.Sqlite;
using System.Windows;
using Uyutov_Project;

namespace Uyutov_Project {
    public partial class MainWindow : Window {
        private ObservableCollection<Employee> employees;
        private bool isSortedByDepartment = false;

        public MainWindow() {
            InitializeComponent();
            LoadData();
        }

        private void LoadData() {
            employees = new ObservableCollection<Employee>();
            string dbPath = "Data/employees.db"; // путь к базе данных
            using (var connection = new SqliteConnection($"Data Source={dbPath}")) {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT * FROM Employees";
                using (var reader = command.ExecuteReader()) {
                    while (reader.Read()) {
                        employees.Add(new Employee
                        {
                            Id = reader.GetInt32(0),
                            FirstName = reader.GetString(1),
                            LastName = reader.GetString(2),
                            Position = reader.GetString(3),
                            Department = reader.GetString(4)
                        });
                    }
                }
            }
            EmployeesDataGrid.ItemsSource = employees;
        }

        private void SortButton_Click(object sender, RoutedEventArgs e) {
            string dbPath = "Data/employees.db";
            using (var connection = new SqliteConnection($"Data Source={dbPath}")) {
                connection.Open();
                var command = connection.CreateCommand();
                if (!isSortedByDepartment) {
                    command.CommandText = "SELECT * FROM Employees ORDER BY Department";
                }
                else {
                    command.CommandText = "SELECT * FROM Employees";
                }

                var sortedEmployees = new ObservableCollection<Employee>();
                using (var reader = command.ExecuteReader()) {
                    while (reader.Read()) {
                        sortedEmployees.Add(new Employee
                        {
                            Id = reader.GetInt32(0),
                            FirstName = reader.GetString(1),
                            LastName = reader.GetString(2),
                            Position = reader.GetString(3),
                            Department = reader.GetString(4)
                        });
                    }
                }
                EmployeesDataGrid.ItemsSource = sortedEmployees;
                isSortedByDepartment = !isSortedByDepartment;
            }
        }
    }
}