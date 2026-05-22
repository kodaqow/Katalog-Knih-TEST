using Katalog_knih.Classes;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace Katalog_knih
{
    public partial class MainWindow : Window
    {
        //seznam knih v katalogu, který bude uchovávat všechny přidané knihy
        private List<Kniha> katalogKnih = new List<Kniha>();

        public MainWindow()
        {
            InitializeComponent();
        }

        //metoda pro zpracování kliknutí na tlačítko "Uložit", která přidá novou knihu do katalogu a aktualizuje zobrazení
        private void BtnUlozit_Click(object sender, RoutedEventArgs e)
        {
            string nazev = TxtNazev.Text.Trim();
            if (string.IsNullOrEmpty(nazev))
            {
                MessageBox.Show("Zadejte název knihy.", "Chyba", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int pocetStran = (int)SldStran.Value;
            bool jePrectena = ChkPrectena.IsChecked == true;
            Kniha novaKniha = new Kniha(nazev, pocetStran, jePrectena);

            katalogKnih.Add(novaKniha);

            TxtNazev.Text = string.Empty;
            SldStran.Value = 200;
            ChkPrectena.IsChecked = false;

            AktualizujKatalog();
        }

        //metoda pro zpracování změny hodnoty posuvníku pro počet stran, která aktualizuje zobrazení aktuálního počtu stran
        private void SldStran_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (RunPocetStran != null)
                RunPocetStran.Text = ((int)SldStran.Value).ToString();
        }

        //metoda pro zpracování změny hodnoty posuvníku pro filtr, která aktualizuje zobrazení aktuálního filtru a aktualizuje zobrazení knih v katalogu podle zadaného filtru
        private void SldFiltr_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (RunFiltr != null)
                RunFiltr.Text = ((int)SldFiltr.Value).ToString();

            AktualizujKatalog();
        }

        //metoda pro aktualizaci zobrazení knih v katalogu podle zadaného filtru, která prochází seznam knih a přidává do zobrazení pouze ty knihy, které mají počet stran větší nebo roven zadanému filtru
        private void AktualizujKatalog()
        {
            int minStran = (int)SldFiltr.Value;
            LstKnihy.Items.Clear();

            foreach (Kniha kniha in katalogKnih)
            {
                if (kniha.PocetStran >= minStran)
                    LstKnihy.Items.Add(kniha);
            }
        }
    }
}