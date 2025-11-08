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
            string transaction;
            if (transactionCount < transactionHistory.Length)
            {
                transaction = $"Talletus: +{amount} euroa";
                transactionHistory[transactionCount] = transaction;
                transactionCount++;
            }
        }

        public bool Withdraw(double amount)
        {
            if (amount <= 0)
                return false;

            if (balance<amount)
                return false;

            balance -= amount;
            
            string transaction;
            if (transactionCount <= transactionHistory.Length)
            {
                transaction = $"Nosto: -{amount} euroa";
                transactionHistory[transactionCount] = transaction;
                transactionCount++;
            }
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
            for (int i = 0; i <= transactionCount; i++)
            {
                if (transactionHistory[i] != null)
                {
                    Console.WriteLine($"  {i + 1}. {transactionHistory[i]}");
                }
            }
        }
    }
}
