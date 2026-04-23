using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Collections.Generic;

namespace Lab7
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public void BtnOblicz_Click(object source, RoutedEventArgs args)
        {
            string sekwencja = txtDnaInput.Text;
            if (string.IsNullOrWhiteSpace(sekwencja))
            {
                txtWyniki.Text = "Wpisz coś w polu DNA!";
                return;
            }
            sekwencja = sekwencja.ToUpper().Replace(" ", "").Replace("\n", "").Replace("\r", "");

            if (sekwencja.Length < 4)
            {
                txtWyniki.Text = "Sekwencja DNA jest za krótka!";
                return;
            }
            Dictionary<string, int> zliczenia = new Dictionary<string, int>();
            for (int i = 0; i <= sekwencja.Length - 4; i++)
            {
                string fragment = sekwencja.Substring(i, 4);
                if (zliczenia.ContainsKey(fragment))
                    zliczenia[fragment]++;
                else
                    zliczenia.Add(fragment,1);
            }
            string wynik = "Wyniki analizy:\n\n";
            foreach (var element in zliczenia )
            {
                wynik += $"{element.Key}: występuje {element.Value} razy\n";
            }
            txtWyniki.Text = wynik;
        }
    }
}