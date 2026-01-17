namespace BugProject
{
    public class SimpleAccount
    {
        public string ownerName;
        public double balance;
        private string[] transactionHistory;
        private int transactionCount;

        public SimpleAccount(string name, double initialBalance)
        {
            ownerName = name;
            balance = initialBalance;
            transactionHistory = new string[10];
            transactionCount = 0;
        }

        public void Deposit(double amount)
        {
            if (amount <= 0)
                return;

            balance += amount;
            
            if (transactionCount >= transactionHistory.Length)
            {
                Array.Resize(ref transactionHistory, transactionHistory.Length + 10);
            }
            
            string transaction = $"Talletus: +{amount:F2} €";
            transactionHistory[transactionCount] = transaction;
            transactionCount++;
        }

        public bool Withdraw(double amount)
        {
            if (amount <= 0)
                return false;

            if (balance < amount)
                return false;

            balance -= amount;

            if (transactionCount >= transactionHistory.Length)
            {
                Array.Resize(ref transactionHistory, transactionHistory.Length + 10);
            }
            
            string transaction = $"Nosto: -{amount:F2} €";
            transactionHistory[transactionCount] = transaction;
            transactionCount++;

            return true;
        }

        public double GetBalance()
        {
            return balance;
        }

        public void ShowBalance()
        {
            Console.WriteLine($"Tilinomistaja: {ownerName}");
            Console.WriteLine($"Saldo: {balance:F2} €");
        }

        public void ShowTransactionHistory()
        {
            Console.WriteLine("Tapahtumahistoria:");
            if (transactionCount == 0)
            {
                Console.WriteLine("  Ei tapahtumia.");
                return;
            }

            for (int i = 0; i < transactionCount; i++)
            {
                if (!string.IsNullOrEmpty(transactionHistory[i]))
                {
                    Console.WriteLine($"  {i + 1}. {transactionHistory[i]}");
                }
            }
        }
    }
}
