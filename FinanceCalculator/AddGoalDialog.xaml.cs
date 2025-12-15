using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace FinanceCalculator
{
    public partial class AddGoalDialog : Window
    {
        private PostgresContext Database;

        public AddGoalDialog(PostgresContext db)
        {
            InitializeComponent();
            Database = db;

            DeadlineDatePicker.SelectedDate = DateTime.Today.AddYears(1);

            AddButton.Click += AddButton_Click;
            CancelButton.Click += CancelButton_Click;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateInput())
                    return;

                Goal newGoal = CreateGoalFromInput();

                Database.Goals.Add(newGoal);
                Database.SaveChanges();

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении цели: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Введите название цели", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                TitleTextBox.Focus();
                return false;
            }

            if (!decimal.TryParse(TotalAmountTextBox.Text, out decimal totalAmount) || totalAmount <= 0)
            {
                MessageBox.Show("Введите корректную сумму цели (больше 0)", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                TotalAmountTextBox.Focus();
                TotalAmountTextBox.SelectAll();
                return false;
            }

            if (!decimal.TryParse(CurrentAmountTextBox.Text, out decimal currentAmount) || currentAmount < 0)
            {
                MessageBox.Show("Введите корректную сумму накоплений (не отрицательную)", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                CurrentAmountTextBox.Focus();
                CurrentAmountTextBox.SelectAll();
                return false;
            }

            if (currentAmount > totalAmount)
            {
                MessageBox.Show("Текущие накопления не могут превышать общую сумму цели", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                CurrentAmountTextBox.Focus();
                CurrentAmountTextBox.SelectAll();
                return false;
            }

            if (!DeadlineDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите крайний срок", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                DeadlineDatePicker.Focus();
                return false;
            }

            if (DeadlineDatePicker.SelectedDate.Value < DateTime.Today)
            {
                MessageBox.Show("Дата не может быть в прошлом", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                DeadlineDatePicker.Focus();
                return false;
            }

            return true;
        }

        private Goal CreateGoalFromInput()
        {
            var goal = new Goal
            {
                Name = TitleTextBox.Text.Trim(),
                TargetSum = decimal.Parse(TotalAmountTextBox.Text),
                SumNow = decimal.Parse(CurrentAmountTextBox.Text),
                Deadline = DateOnly.FromDateTime(DeadlineDatePicker.SelectedDate.Value),
                Description = DescriptionTextBox.Text.Trim(),
            };

            return goal;
        }
    }
}