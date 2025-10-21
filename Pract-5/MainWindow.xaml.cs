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
using PairD;
namespace Pract_5
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void btnComparePairs_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int first1 = int.Parse(First1Box.Text);
                int second1 = int.Parse(Second1Box.Text);
                int first2 = int.Parse(First2Box.Text);
                int second2 = int.Parse(Second2Box.Text);

                Pair p1 = new Pair(first1, second1);
                Pair p2 = new Pair(first2, second2);

                string result = p1.IsGreaterThan(p2)
                    ? $"{p1} больше {p2}"
                    : $"{p1} не больше {p2}";

                MessageBox.Show(result, "Результат сравнения");
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите корректные целые числа.", "Ошибка ввода");
            }
        }

        private void btnAbout_Click(object sender, RoutedEventArgs e)
        {

            MessageBox.Show("Разработчик: Глухова Арина\n" +
                          "Практическая работа №5\n" +
                          "Задание: Сравнение пар чисел по заданному критерию.");
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}