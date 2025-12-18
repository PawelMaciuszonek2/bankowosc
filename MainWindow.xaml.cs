using System.Windows;

namespace ATM_App
{
    public partial class MainWindow : Window
    {
        private decimal _balance = 100.00m;
        private string _correctPin = "1234";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginClick(object sender, RoutedEventArgs e)
        {
            if (PinInput.Password == _correctPin)
            {
                LoginPanel.Visibility = Visibility.Collapsed;
                AtmPanel.Visibility = Visibility.Visible;
                UpdateUI();
            }
            else
            {
                MessageBox.Show("Niepoprawny PIN!", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                PinInput.Clear();
            }
        }
        private void WithdrawClick(object sender, RoutedEventArgs e)
        {
            if (decimal.TryParse(AmountInput.Text, out decimal amount))
            {
                if (amount <= 0)
                {
                    MessageBox.Show("Kwota musi być większa od 0.");
                }
                else if (amount > _balance)
                {
                    MessageBox.Show("Niewystarczające środki na koncie!");
                }
                else
                {
                    _balance -= amount;
                    MessageBox.Show($"Pobrano {amount:C}");
                    UpdateUI();
                }
            }
            else { MessageBox.Show("Wpisz poprawną liczbę."); }
        }

        private void DepositClick(object sender, RoutedEventArgs e)
        {
            if (decimal.TryParse(AmountInput.Text, out decimal amount) && amount > 0)
            {
                _balance += amount;
                MessageBox.Show($"Wpłacono {amount:C}");
                UpdateUI();
            }
            else { MessageBox.Show("Wpisz poprawną kwotę wpłaty."); }
        }
        private void UpdateUI()
        {
            BalanceTxt.Text = $"Saldo: {_balance:N2} PLN";
            AmountInput.Clear();
        }

        private void LogoutClick(object sender, RoutedEventArgs e)
        {
            AtmPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
            PinInput.Clear();
        }
    }
}