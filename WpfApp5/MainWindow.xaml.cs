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

namespace WpfApp5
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
        private void FinishTest_Click(object sender, RoutedEventArgs e)
        {
            int score = 0;

            if (Q1_A2.IsChecked == true) score++;
            if (Q2_A2.IsChecked == true) score++;
            if (Q3_A2.IsChecked == true) score++;
            if (Q4_A1.IsChecked == true) score++;
            if (Q5_A2.IsChecked == true) score++;
            if (Q6_A2.IsChecked == true) score++;
            if (Q7_A1.IsChecked == true) score++;
            if (Q8_A2.IsChecked == true) score++;
            if (Q9_A1.IsChecked == true) score++;
            if (Q10_A3.IsChecked == true) score++;
            if (Q11_A1.IsChecked == true) score++;
            if (Q12_A1.IsChecked == true) score++;
            if (Q13_A1.IsChecked == true) score++;
            if (Q14_A1.IsChecked == true) score++;
            if (Q15_A1.IsChecked == true) score++;

            ResultText.Text = $"Ваш результат: {score} из 15";
        }
    }
}