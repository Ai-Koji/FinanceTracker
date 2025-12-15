using System;
using System.Data.Entity;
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

namespace FinanceCalculator
{
    public partial class MainWindow : Window
    {
        private PostgresContext Database;

        public MainWindow()
        {
            InitializeComponent();
            Database = new PostgresContext();

            renderGoalList();
        }
        public void renderGoalList()
        {
            foreach (var el in Database.Goals.ToArray())
            {
                renderGoal(el);
            }
        }

        public void renderGoal(Goal render_element)
        {
            // Рассчитываем прогресс в процентах
            decimal progressPercent = 0;
            if (render_element.TargetSum > 0)
            {
                progressPercent = (render_element.SumNow / render_element.TargetSum) * 100;
            }

            // Рассчитываем оставшиеся дни (исправлено для DateOnly?)
            int daysLeft = 0;
            if (render_element.Deadline.HasValue)
            {
                var deadlineDate = render_element.Deadline.Value;
                var deadlineDateTime = new DateTime(deadlineDate.Year, deadlineDate.Month, deadlineDate.Day);
                daysLeft = (deadlineDateTime - DateTime.Today).Days;
            }

            // Создаем карточку цели
            Border goalCard = new Border();
            goalCard.Style = (Style)FindResource("GoalCardStyle");

            Grid grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // Левый контейнер
            StackPanel leftPanel = new StackPanel();
            Grid.SetColumn(leftPanel, 0);

            // Верхняя строка с названием и прогрессом
            StackPanel titleRow = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center
            };

            titleRow.Children.Add(new TextBlock
            {
                Text = "🚗 " + render_element.Name,
                FontSize = 18,
                FontWeight = FontWeights.SemiBold
            });

            Border progressBorder = new Border
            {
                Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 175, 80)),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(8, 2, 8, 2), // Исправлено: добавлены все параметры
                Margin = new Thickness(10, 0, 0, 0)
            };

            progressBorder.Child = new TextBlock
            {
                Text = $"{(int)progressPercent}% достигнуто",
                Foreground = System.Windows.Media.Brushes.White,
                FontSize = 12
            };

            titleRow.Children.Add(progressBorder);

            // Строка с суммами
            StackPanel amountsRow = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 10, 0, 5)
            };

            amountsRow.Children.Add(new TextBlock
            {
                Text = "Цель:",
                Foreground = System.Windows.Media.Brushes.Gray
            });

            amountsRow.Children.Add(new TextBlock
            {
                Text = $" {render_element.TargetSum:N0} ₽",
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(5, 0, 0, 0)
            });

            amountsRow.Children.Add(new TextBlock
            {
                Text = " | Накоплено:",
                Foreground = System.Windows.Media.Brushes.Gray,
                Margin = new Thickness(10, 0, 0, 0)
            });

            amountsRow.Children.Add(new TextBlock
            {
                Text = $" {render_element.SumNow:N0} ₽",
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(5, 0, 0, 0)
            });

            // Прогресс-бар
            ProgressBar progressBar = new ProgressBar
            {
                Value = (double)progressPercent,
                Maximum = 100,
                Margin = new Thickness(0, 5, 0, 5)
            };

            progressBar.Style = (Style)FindResource("ProgressBarStyle");

            // Строка с датой
            StackPanel dateRow = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 10, 0, 0)
            };

            dateRow.Children.Add(new TextBlock
            {
                Text = "📅 Дедлайн:",
                Foreground = System.Windows.Media.Brushes.Gray
            });

            dateRow.Children.Add(new TextBlock
            {
                Text = render_element.Deadline.HasValue ?
                       $" {render_element.Deadline.Value:dd.MM.yyyy}" : " не указано",
                Margin = new Thickness(5, 0, 0, 0)
            });

            dateRow.Children.Add(new TextBlock
            {
                Text = daysLeft >= 0 ? $" (осталось {daysLeft} дней)" : " (просрочено)",
                Foreground = daysLeft >= 30 ? System.Windows.Media.Brushes.Green :
                             daysLeft >= 0 ? System.Windows.Media.Brushes.Orange :
                             System.Windows.Media.Brushes.Red,
                Margin = new Thickness(5, 0, 0, 0)
            });

            // Собираем левую панель
            leftPanel.Children.Add(titleRow);
            leftPanel.Children.Add(amountsRow);
            leftPanel.Children.Add(progressBar);
            leftPanel.Children.Add(dateRow);

            // Правая панель с кнопками
            StackPanel rightPanel = new StackPanel
            {
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(rightPanel, 1);

            // Собираем всё
            grid.Children.Add(leftPanel);
            grid.Children.Add(rightPanel);
            goalCard.Child = grid;

            goalCard.MouseDown += (s, e) =>
            {
                if (e.LeftButton == MouseButtonState.Pressed)
                {
                    ChooseGoal(render_element.Id);
                }
            };

            // Добавляем карточку в контейнер
            GoalsContainer.Children.Add(goalCard);
        }

        private void ChooseGoal(int goalId)
        {
            MessageBox.Show($"Редактируем цель ID: {goalId}");
        }

        private void NewGoal_Click(object sender, RoutedEventArgs e)
        {
            AddGoalDialog win = new AddGoalDialog();
            win.Show();
        }
    }
}