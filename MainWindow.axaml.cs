using Avalonia.Controls;
using Avalonia.Interactivity;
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
            }
            else
            {
                txtWyniki.Text = $"Twoje DNA to: {sekwencja}\nAnaliza...";
            }
        }
    }
}