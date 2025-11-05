namespace Task10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //BankAccount account = new BankAccount(1, "Gunay Huseynli", 1000m);
            //account.ShowBalance();
            //account.Deposit(500);
            //account.Withdraw(200m);
                BankAccount account = new BankAccount(1, "Gunay Huseynli", 1000m);
                account.ShowBalance();
            try
            {
                account.Deposit(500);
                
            }
               
            catch (InvalidDepositException ex)
            {
                Console.WriteLine($"Xeta:{ex.Message}");
            }
            try
            {
                account.Withdraw(200m);
            }
            catch (InvalidWithdrawException ex)
            {
                Console.WriteLine($"Xeta:{ex.Message}");
            }
            catch (InsufficientFundsException ex)
            {
                Console.WriteLine($"Xeta:{ex.Message}");
            }
            ///////////////////////////////////////////////////////////////////////////////////////////
            try
            {
                account.Deposit(-450);
            }
            catch (InvalidDepositException ex)
            {
                Console.WriteLine($"xeta:{ex.Message}"); 
            }
            try
            {
                account.Withdraw(20000000);
            }
            catch (InsufficientFundsException ex)
            {

                Console.WriteLine($"Xeta:{ex.Message}");
            }








        }
    }
}
