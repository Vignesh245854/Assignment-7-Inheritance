using CellphoneAccountsSystem.Model;

namespace CellphoneAccountsSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AccountManager accountManager = new AccountManager();
            bool running = true;

            while (running)
            {
                Console.WriteLine("Cellphone Account System:");
                Console.WriteLine("1. Add PayAsYouGo Account");
                Console.WriteLine("2. Add Contract Account");
                Console.WriteLine("3. Display All Accounts");
                Console.WriteLine("4. Search Account by Cellphone Number");
                Console.WriteLine("5. Exit");
                Console.Write("Enter your choice: ");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        // Add PayAsYouGo Account
                        Console.Write("Enter Cellphone Number: ");
                        string payAsYouGoNumber = Console.ReadLine();

                        Console.Write("Enter Total Call Time (in minutes): ");
                        double payAsYouGoCallTime = double.Parse(Console.ReadLine());

                        Console.Write("Enter Total Cost: ");
                        double payAsYouGoCost = double.Parse(Console.ReadLine());

                        Console.Write("Enter Call Type (C for Callmore, P for Peak, A for Any time): ");
                        string payAsYouGoCallType = Console.ReadLine();

                        PayAsYouGoAccount payAsYouGoAccount = new PayAsYouGoAccount(payAsYouGoNumber, payAsYouGoCallTime, payAsYouGoCost, payAsYouGoCallType);
                        accountManager.AddAccount(payAsYouGoAccount);
                        break;

                    case 2:
                        // Add Contract Account
                        Console.Write("Enter Cellphone Number: ");
                        string contractNumber = Console.ReadLine();

                        Console.Write("Enter Total Call Time (in minutes): ");
                        double contractCallTime = double.Parse(Console.ReadLine());

                        Console.Write("Enter Total Cost: ");
                        double contractCost = double.Parse(Console.ReadLine());

                        Console.Write("Enter Account Holder Name: ");
                        string accountHolderName = Console.ReadLine();

                        Console.Write("Enter Address: ");
                        string address = Console.ReadLine();

                        Console.Write("Enter Contract Length (in months): ");
                        int contractLength = int.Parse(Console.ReadLine());

                        ContractAccount contractAccount = new ContractAccount(contractNumber, contractCallTime, contractCost, accountHolderName, address, contractLength);
                        accountManager.AddAccount(contractAccount);
                        break;

                    case 3:
                        // Display all accounts
                        accountManager.DisplayAllAccounts();
                        break;

                    case 4:
                        // Search account by cellphone number
                        Console.Write("Enter Cellphone Number to search: ");
                        string searchNumber = Console.ReadLine();
                        accountManager.SearchAccountByNumber(searchNumber);
                        break;

                    case 5:
                        // Exit the program
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }
    }
}