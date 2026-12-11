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
            if (KonyvDataGrid.SelectedItem is Konyv k)
            {
                konyvek.Remove(k);
                KonyvDataGrid.Items.Refresh();
                Kiir();
            }
        }
        private void kivalaszt(object sender, SelectionChangedEventArgs e)
        {
            if (KonyvDataGrid.SelectedItem is Konyv k)
            {
                CimTextBox.Text = k.cim;
                SzerzokTextBox.Text = string.Join(", ", k.szerzok);
                KiadoNevTextBox.Text = k.kiado.nev;
                KiadoKiadasiEvTextBox.Text = k.kiado.kiadas_ev.ToString();
                KiadoOrszagTextBox.Text = k.kiado.orszag;
                OldalszamTextBox.Text = k.oldalszam.ToString();
                KategoriakTextBox.Text = string.Join(", ", k.kategoriak);
                ArTextBox.Text = k.ar.ToString();
                ElkeszultRadioButton.IsChecked = k.elkeszult;
                NemElkeszultRadioButton.IsChecked = !k.elkeszult;
            }
        }
        private void ModositasButton_Click(object sender, RoutedEventArgs e)
        {
            if (KonyvDataGrid.SelectedItem is Konyv k)
            {
                k.cim = CimTextBox.Text;
                k.szerzok = new List<string>(SzerzokTextBox.Text.Split(","));
                k.kiado.nev = KiadoNevTextBox.Text;
                k.kiado.kiadas_ev = int.Parse(KiadoKiadasiEvTextBox.Text);
                k.kiado.orszag = KiadoOrszagTextBox.Text;
                k.oldalszam = int.Parse(OldalszamTextBox.Text);
                k.kategoriak = new List<string>(KategoriakTextBox.Text.Split(","));
                k.ar = int.Parse(ArTextBox.Text);
                k.elkeszult = ElkeszultRadioButton.IsChecked == true;
                KonyvDataGrid.Items.Refresh();
                Kiir();
            }
        }
    }
}