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
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Encodings.Web;
using System.Security.AccessControl;

namespace KonyvekAsztAlk
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Konyv> konyvek = new List<Konyv>();
        public MainWindow()
        {
            InitializeComponent();
            Load();
        }

        public void Load() 
        {
            try
            {
                string k = File.ReadAllText("konyvek.json");
                konyvek = JsonSerializer.Deserialize<List<Konyv>>(k);
                KonyvDataGrid.ItemsSource = konyvek;

            }
            catch (Exception e)
            {
                MessageBox.Show("Hiba" + e.Message);
            }
        }

        public void Kiir()
        {
            var options = new JsonSerializerOptions 
            { 
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string falj = JsonSerializer.Serialize(konyvek, options);
            File.WriteAllText("konyvek.json", falj);
        }

        private void HozzaadasButton_Click(object sender, RoutedEventArgs e)
        {
            string cim = CimTextBox.Text;
            List<string> szerzok = new List<string>(SzerzokTextBox.Text.Split(","));
            string kiadoNev = KiadoNevTextBox.Text;
            int kiadasEv = int.Parse(KiadoKiadasiEvTextBox.Text);
            string orszag = KiadoOrszagTextBox.Text;
            Kiado kiado = new Kiado(kiadoNev, kiadasEv, orszag);
            int oldalszam = int.Parse(OldalszamTextBox.Text);
            List<string> kategoriak = new List<string>(KategoriakTextBox.Text.Split(","));
            int ar = int.Parse(ArTextBox.Text);
            bool elkeszult = ElkeszultRadioButton.IsChecked == true;
            Konyv ujKonyv = new Konyv(cim, szerzok, kiado, oldalszam, kategoriak, ar, elkeszult);
            konyvek.Add(ujKonyv);
            KonyvDataGrid.Items.Refresh();
            Kiir();
        }
        private void TorlesButton_Click(object sender, RoutedEventArgs e)
        {
            if (KonyvDataGrid.SelectedItem is Konyv kivalasztottKonyv)
            {
                konyvek.Remove(kivalasztottKonyv);
                KonyvDataGrid.Items.Refresh();
                Kiir();
            }
        }

    }
}