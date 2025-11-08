namespace BugProject
{
    public class BankApplication
    {
        private SimpleAccount? currentAccount;

        public void Run()
        {
            Console.WriteLine("=== PANKKISOVELLUS ===");
            Console.WriteLine();

            bool running = true;

            while (running)
            {
                try
                {
                    ShowMenu();
                    string? choice = Console.ReadLine();

                    if (choice == null)
                    {
                        Console.WriteLine("Virheellinen syöte. Yritä uudelleen.");
                        continue;
                    }

                    switch (choice)
                    {
                    case "1":
                        CreateAccount();
                        break;
                    case "2":
                        DepositMoney();
                        break;
                    case "3":
                        WithdrawMoney();
                        break;
                    case "4":
                        ShowBalance();
                        break;
                    case "5":
                        ShowTransactionHistory();
                        break;
                    case "6":
                        running = false;
                        Console.WriteLine("Kiitos käynnistä! Näkemiin!");
                        break;
                    default:
                        if (choice == "lopeta" || choice == "LOPETA")
                        {
                            running = false;
                            Console.WriteLine("Kiitos käynnistä! Näkemiin!");
                        }
                        else
                        {
                            Console.WriteLine("Virheellinen valinta. Valitse 1-6.");
                        }
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Tapahtui virhe: {ex.Message}");
                    Console.WriteLine("Palataan päävalikkoon...");
                }

                Console.WriteLine();
            }
        }
        

        private void ShowMenu()
        {
            Console.WriteLine("Valitse toiminto:");
            Console.WriteLine("1. Luo uusi tili");
            Console.WriteLine("2. Talleta rahaa");
            Console.WriteLine("3. Nosta rahaa");
            Console.WriteLine("4. Näytä saldo");
            Console.WriteLine("5. Näytä tapahtumahistoria");
            Console.WriteLine("6. Lopeta");
            Console.Write("Valintasi: ");
        }

        private void CreateAccount()
        {
            Console.Write("Syötä tilinomistajan nimi: ");
            string? name = Console.ReadLine();
      

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Tilin luonti epäonnistui! Nimi ei voi olla tyhjä.");
                return;
            }

            Console.Write("Syötä alkusaldo: ");
            string? balanceInput = Console.ReadLine();

            if (double.TryParse(balanceInput, out double initialBalance))
            {
                currentAccount = new SimpleAccount(name, initialBalance);
                Console.WriteLine($"Tili luotu onnistuneesti!");
            }
            else
            {
                Console.WriteLine("Virheellinen saldomäärä!");
            }
        }

        private void DepositMoney()
        {
            if (currentAccount == null)
            {
                Console.WriteLine("Sinulla ei ole tiliä! Luo tili ensin.");
                return;
            }

            Console.Write("Syötä talletettava summa: ");
            string? amountInput = Console.ReadLine();

            if (double.TryParse(amountInput, out double amount))
            {
                if (amount <= 0)
                {
                    Console.WriteLine("Summa ei voi olla nolla tai negatiivinen.");
                    return;
                }

                double balance = currentAccount.GetBalance();
                if (balance <= 1000 && amount < 10)
                {
                    Console.WriteLine("Minimitalletus on 10 euroa, ellei saldo ole yli 1000 €.");
                    return;
                }

                currentAccount.Deposit(amount);
                Console.WriteLine($"Talletettu {amount:F2} €.");
            }
            else
            {
                Console.WriteLine("Virheellinen summa!");
            }
        }


        private void WithdrawMoney()
        {
            if (currentAccount == null)
            {
                Console.WriteLine("Sinulla ei ole tiliä! Luo tili ensin.");
                return;
            }

            Console.Write("Syötä nostettava summa: ");
            string? amountInput = Console.ReadLine();

            if (double.TryParse(amountInput, out double amount))
            {
                bool success = currentAccount.Withdraw(amount);
                if (success)
                {
                    Console.WriteLine($"Nostettu {amount} euroa.");
                }
                else
                {
                    Console.WriteLine("Nosto epäonnistui! Tarkista saldo.");
                }
            }
            else
            {
                Console.WriteLine("Virheellinen summa!");
            }
        }

        private void ShowBalance()
        {
            if (currentAccount == null)
            {
                Console.WriteLine("Sinulla ei ole tiliä! Luo tili ensin.");
                return;
            }

            currentAccount.ShowBalance();
        }

        private void ShowTransactionHistory()
        {
            if (currentAccount == null)
            {
                Console.WriteLine("Sinulla ei ole tiliä! Luo tili ensin.");
                return;
            }

            currentAccount.ShowTransactionHistory();
        }
    }
}
