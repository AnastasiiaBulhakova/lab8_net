using LiveCharts.Defaults;
using LiveCharts.Wpf;
using LiveCharts;
using System;
using System.Collections.Generic;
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

namespace lab8
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                double xn = Convert.ToDouble(Beginnig.Text);
                double xk = Convert.ToDouble(End.Text);
                double h = Convert.ToDouble(Tab.Text);


                double min = -3 * Math.PI;
                double max = 3 * Math.PI;

                if (xn < min || xn > max || xk < min || xk > max)
                {
                    MessageBox.Show($"Значення X повинні бути в діапазоні від {min:F2} до {max:F2}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (xn >= xk)
                {
                    MessageBox.Show("Початкове значення має бути меншим за кінцеве.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (h <= 0)
                {
                    MessageBox.Show("Крок має бути додатнім числом.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Створюємо табулятор
                var tabul = new Tabul();

                // Рахуємо значення
                tabul.GetList(xn, xk, h);

                // Очищаємо список
                List.Items.Clear();

                // Вивід у ListBox
                foreach (var p in tabul.points)
                {
                    List.Items.Add(
                        $"X = {Math.Round(p.X, 3)},  " +
                        $"Точне = {Math.Round(p.Y, 5)},  " +
                        $"Цикл = {Math.Round(p.Y_cikl, 5)},  " +
                        $"Рекурсія = {Math.Round(p.Y_rek, 5)}"
                    );
                }

                // Побудова графіка
                var iterativeValues = new ChartValues<ObservablePoint>();
                var recursiveValues = new ChartValues<ObservablePoint>();
                var exactValues = new ChartValues<ObservablePoint>();

                foreach (var p in tabul.points)
                {
                    iterativeValues.Add(new ObservablePoint(p.X, p.Y_cikl));
                    recursiveValues.Add(new ObservablePoint(p.X, p.Y_rek));
                    exactValues.Add(new ObservablePoint(p.X, p.Y));
                }

                ResultsChart.Series = new SeriesCollection
        {
            new LineSeries
            {
                Title = "Цикл",
                Values = iterativeValues,
                PointGeometrySize = 4,
                Fill = Brushes.Transparent,
                StrokeThickness = 4
            },
            new LineSeries
            {
                Title = "Рекурсія",
                Values = recursiveValues,
                PointGeometrySize = 4,
                Fill = Brushes.Transparent,
                Stroke = Brushes.Red,
                StrokeThickness = 2
            },
            new LineSeries
            {
                Title = "Точне (Math.Sinh)",
                Values = exactValues,
                PointGeometrySize = 0,
                Fill = Brushes.Transparent,
                Stroke = Brushes.Gray,
                StrokeDashArray = new DoubleCollection() { 3, 3 },
                StrokeThickness = 2
            }
        };
            }
            catch (FormatException)
            {
                MessageBox.Show("Введіть коректні числа для початку, кінця та кроку.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

    }
}
