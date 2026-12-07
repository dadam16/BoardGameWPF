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

namespace BoardGameWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        List<string> kategoriak = new List<string>() { "stratégiai", "családi", "partijáték" };
        public MainWindow()
        {
            InitializeComponent();
            lb_kategoria.ItemsSource = kategoriak;
        }

        private void btn_felvetel_Click(object sender, RoutedEventArgs e)
        {
            string nev = "Nincs név megadva";
            if(tb_nev.Text != "")
            {
                nev = tb_nev.Text;
            }
            else
            {
                MessageBox.Show("Név megadása kötelező!");
            }

            string kategoria = "Nincs kategória megadva";
            if(lb_kategoria.SelectedItem != null) {
                kategoria = lb_kategoria.SelectedItem.ToString();
            }
            else
            {
                MessageBox.Show("Kategória kiválasztása kötelező!");
            }

            string jatekosSzam = "Nincs játékos szám megadva";
            if(tb_jatekosSzama.Text != "")
            {
                jatekosSzam = tb_jatekosSzama.Text;
            }
            else
            {
                MessageBox.Show("Játékos szám megadása kötelező!");
            }
        }
    }
}