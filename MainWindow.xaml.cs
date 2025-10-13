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

namespace TriangleProgram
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

        public void hideAndMove()
        {
            fSide.Visibility = Visibility.Hidden;
            sSide.Visibility = Visibility.Hidden;
            tSide.Visibility = Visibility.Hidden;
        }

        private void resultButton_Click(object sender, RoutedEventArgs e)
        {
            double a, b, c;

            if (double.TryParse(fSide.Text, out a) && double.TryParse(sSide.Text, out b) && double.TryParse(tSide.Text, out c))
            {
                if (a + b < c || a + c < b || b + c < a || a <= 0 || b <= 0 || c <= 0)
                {
                    hideAndMove();
                    textForUser.Text = "Такого треугольника не существует";
                }
                else if (a == b && b == c && a == c)
                {
                    hideAndMove();
                    textForUser.Text = "Треугольник равносторонний";
                }
                else if (a == b || b == c || a == c)
                {
                    hideAndMove();
                    textForUser.Text = "Треугольник равнобедренный";
                }
                else
                {
                    hideAndMove();
                    textForUser.Text = "Треугольник разносторонний";
                }
            } else
            {
                MessageBox.Show("Ошибка преобразования в цифры");
            }
        }
    }
}
