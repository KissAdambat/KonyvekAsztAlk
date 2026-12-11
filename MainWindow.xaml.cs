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
    }
}