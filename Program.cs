using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop
{
    class BankAccount
    {
        public string Owner;
        public double Balance;

        public void Deposit(double amount)
        {
            Balance +=amount;
        }

    }
    
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount();
            account.Owner = "Roaa Eltahlawy";
            account.Balance = 100;
            account.Deposit(200);
            Console.WriteLine(account.Balance);
            
        }
    }
}
