using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CellphoneAccountsSystem.Model
{
    public class CallManagement
    {
        public string CellphoneNumber { get; set; }
        public double TotalCallTime { get; set; }
        public double TotalCost { get; set; }

        public virtual void DisplayAccountDetails()
        {
            Console.WriteLine($"Cellphone Number: {CellphoneNumber}");
            Console.WriteLine($"Total Call Time: {TotalCallTime} minutes");
            Console.WriteLine($"Total Cost: ${TotalCost}");
        }
    }

    // Derived class for PayAsYouGo accounts
    public class PayAsYouGoAccount : CallManagement
    {
        public string CallType { get; set; } // Callmore(C), Peak(P), or Any Time(A)

        public PayAsYouGoAccount(string cellphoneNumber, double totalCallTime, double totalCost, string callType)
        {
            CellphoneNumber = cellphoneNumber;
            TotalCallTime = totalCallTime;
            TotalCost = totalCost;
            CallType = callType;
        }

        public override void DisplayAccountDetails()
        {
            base.DisplayAccountDetails();
            Console.WriteLine($"Call Type: {CallType} (C=Callmore, P=Peak, A=Any time)");
        }
    }

    // Derived class for Contract accounts
    public class ContractAccount : CallManagement
    {
        public string AccountHolderName { get; set; }
        public string Address { get; set; }
        public int ContractLengthMonths { get; set; }

        public ContractAccount(string cellphoneNumber, double totalCallTime, double totalCost, string accountHolderName, string address, int contractLengthMonths)
        {
            CellphoneNumber = cellphoneNumber;
            TotalCallTime = totalCallTime;
            TotalCost = totalCost;
            AccountHolderName = accountHolderName;
            Address = address;
            ContractLengthMonths = contractLengthMonths;
        }

        public override void DisplayAccountDetails()
        {
            base.DisplayAccountDetails();
            Console.WriteLine($"Account Holder: {AccountHolderName}");
            Console.WriteLine($"Address: {Address}");
            Console.WriteLine($"Contract Length: {ContractLengthMonths} months");
        }
    }

    // Class to manage all accounts
    public class AccountManager
    {
        private List<CallManagement> accounts;

        public AccountManager()
        {
            accounts = new List<CallManagement>();
        }

        // Add a new account to the list
        public void AddAccount(CallManagement account)
        {
            accounts.Add(account);
        }

        // Display all accounts
        public void DisplayAllAccounts()
        {
            if (accounts.Count == 0)
            {
                Console.WriteLine("No accounts available.");
                return;
            }

            foreach (var account in accounts)
            {
                account.DisplayAccountDetails();
                Console.WriteLine("----------------------------");
            }
        }

        // Search for an account by cellphone number
        public void SearchAccountByNumber(string cellphoneNumber)
        {
            var account = accounts.Find(a => a.CellphoneNumber == cellphoneNumber);
            if (account != null)
            {
                account.DisplayAccountDetails();
            }
            else
            {
                Console.WriteLine("Account not found.");
            }
        }
    }
}
