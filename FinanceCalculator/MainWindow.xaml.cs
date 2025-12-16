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

        private bool onlyDeadline = false;
        private bool onlySoon = false;

        private bool sortByPrice = false;
        private bool sortByDate = false;

        private int selectedGoalId = 1;

        public MainWindow()
        {
            InitializeComponent();
            Database = new PostgresContext();

            renderGoalList();
            renderStatistic();
        }

        public void renderGoalList()
        {
            GoalsContainer.Children.Clear();
            var query = Database.Goals.AsQueryable();

            if (onlyDeadline)
            {
                query = query.Where(g => g.Deadline.HasValue);
            }

            if (onlySoon)
            {
                var today = DateTime.Today;
                var soonDate = today.AddDays(30);

                query = query.Where(g => g.Deadline.HasValue &&
                                        g.Deadline.Value.ToDateTime(TimeOnly.MinValue) <= soonDate &&
                                        g.Deadline.Value.ToDateTime(TimeOnly.MinValue) >= today);
            }
            if (sortByDate)
            {
                query = query.OrderBy(g => g.Deadline.HasValue ? 0 : 1) 
                             .ThenBy(g => g.Deadline ?? DateOnly.MaxValue);
            }
            else if (sortByPrice)
            {
                query = query.OrderByDescending(g => g.TargetSum);
            }
            else
            {
                query = query.OrderBy(g => g.Id);
            }

            foreach (var el in query.ToArray())
            {
                renderGoal(el);
            }
        }

        public void renderGoal(Goal render_element)
        {
            decimal progressPercent = 0;
            if (render_element.TargetSum > 0)
                progressPercent = (render_element.SumNow / render_element.TargetSum) * 100;

            int daysLeft = 0;
            if (render_element.Deadline.HasValue)
            {
                var deadlineDate = render_element.Deadline.Value;
                var deadlineDateTime = new DateTime(deadlineDate.Year, deadlineDate.Month, deadlineDate.Day);
                daysLeft = (deadlineDateTime - DateTime.Today).Days;
            }

            Border goalCard = new Border();
            goalCard.Style = (Style)FindResource("GoalCardStyle");

            Grid grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel leftPanel = new StackPanel();
            Grid.SetColumn(leftPanel, 0);

            StackPanel titleRow = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center
            };

            titleRow.Children.Add(new TextBlock
            {
                Text = render_element.Name,
                FontSize = 18,
                FontWeight = FontWeights.SemiBold
            });

            Border progressBorder = new Border
            {
                Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 175, 80)),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(8, 2, 8, 2),
                Margin = new Thickness(10, 0, 0, 0)
            };

            progressBorder.Child = new TextBlock
            {
                Text = $"{(int)progressPercent}% достигнуто",
                Foreground = System.Windows.Media.Brushes.White,
                FontSize = 12
            };

            titleRow.Children.Add(progressBorder);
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

            ProgressBar progressBar = new ProgressBar
            {
                Value = (double)progressPercent,
                Maximum = 100,
                Margin = new Thickness(0, 5, 0, 5)
            };

            progressBar.Style = (Style)FindResource("ProgressBarStyle");

            StackPanel dateRow = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 10, 0, 0)
            };

            dateRow.Children.Add(new TextBlock
            {
                Text = "Дедлайн:",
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

            leftPanel.Children.Add(titleRow);
            leftPanel.Children.Add(amountsRow);
            leftPanel.Children.Add(progressBar);
            leftPanel.Children.Add(dateRow);

            StackPanel rightPanel = new StackPanel
            {
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(rightPanel, 1);

            grid.Children.Add(leftPanel);
            grid.Children.Add(rightPanel);
            goalCard.Child = grid;

            goalCard.MouseDown += (s, e) =>
            {
                if (e.LeftButton == MouseButtonState.Pressed)
                {
                    selectedGoalId = render_element.Id;
                    ChooseGoal();
                }
            };

            GoalsContainer.Children.Add(goalCard);
        }

        private void renderStatistic()
        {
            int goal_counts = 0;
            int goal_success = 0;

            foreach (var el in Database.Goals.ToArray())
            {
                goal_counts++;
                if (el.TargetSum <= el.SumNow)
                    goal_success++;
            }
            all_targets.Text = goal_counts.ToString();
            success_targets.Text = goal_success.ToString();
        }
        private void ChooseGoal()
        {
            renderGoalDetail();
        }

        private void renderGoalDetail()
        {
            var res = Database.Goals.Where(g => g.Id == selectedGoalId).ToArray()[0];

            GoalName.Text = res.Name;
            GoalPrice.Text = res.TargetSum.ToString();
            GoalSumNow.Text = res.SumNow.ToString();
            GoalNeed.Text = (res.TargetSum - res.SumNow).ToString();
            NewSumNow.Text = res.SumNow.ToString();
        }

        private void NewGoal_Click(object sender, RoutedEventArgs e)
        {
            AddGoalDialog win = new AddGoalDialog(Database);
            win.Show();
            renderGoalList();
            renderStatistic();
        }

        private void onlyDeadlineGoal_Click(object sender, RoutedEventArgs e)
        {
            onlyDeadline = (bool)onlyDeadlineGoal.IsChecked;
            renderGoalList();
        }
        private void onlySoonGoal_Click(object sender, RoutedEventArgs e)
        {
            onlySoon = (bool)onlySoonGoal.IsChecked;
            renderGoalList();
        }

        private void FilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            sortByDate = sortByPrice = false;
            if (FilterComboBox.SelectedIndex == 1)
                sortByPrice = true;
            else if (FilterComboBox.SelectedIndex == 2)
                sortByDate = true;
            if (! (Database is null))
                renderGoalList();
        }

        private void SaveChange_Click(object sender, RoutedEventArgs e)
        {
            var selectedGoal = Database.Goals.Where(g => g.Id == selectedGoalId).ToArray()[0];

            try
            {
                if (selectedGoal == null)
                {
                    MessageBox.Show("Не выбрана цель для редактирования", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!decimal.TryParse(NewSumNow.Text, out decimal newSumNow))
                {
                    MessageBox.Show("Введите корректную сумму", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    NewSumNow.Focus();
                    NewSumNow.SelectAll();
                    return;
                }

                if (newSumNow < 0)
                {
                    MessageBox.Show("Сумма не может быть отрицательной", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    NewSumNow.Focus();
                    NewSumNow.SelectAll();
                    return;
                }
                
                if (newSumNow > selectedGoal.TargetSum)
                {
                    MessageBox.Show("Текущие накопления не могут превышать целевую сумму", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    NewSumNow.Focus();
                    NewSumNow.SelectAll();
                    return;
                }

                var goalToUpdate = Database.Goals.FirstOrDefault(g => g.Id == selectedGoal.Id);
                if (goalToUpdate != null)
                {
                    decimal oldSumNow = goalToUpdate.SumNow;

                    try
                    {
                        goalToUpdate.SumNow = newSumNow;

                        Database.SaveChanges();

                        selectedGoal.SumNow = newSumNow;

                        renderGoalList();          // Обновляем список целей
                        renderStatistic();         // Обновляем статистику
                        renderGoalDetail();
                    }
                    catch (Exception ex)
                    {
                        goalToUpdate.SumNow = oldSumNow;
                        MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                                      MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Цель не найдена в базе данных", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}