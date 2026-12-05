using System;
using System.Collections.Generic;

namespace PersonalExpenseTrackerV1
{
    
    internal class Transaction
    {
        public string Type;
        public decimal Amount;
        public string Category;
        public string Note;
        public DateTime Date;

        public Transaction(string type, decimal amount, string category, string note)
        {
            Type = type;
            Amount = amount;
            Category = category;
            Note = note;
            Date = DateTime.Now;
        }
    }

    class Program
    {
        private static List<Transaction> transactions = new List<Transaction>();

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("================================");
                Console.WriteLine("     PERSONAL EXPENSE TRACKER");
                Console.WriteLine("================================");
                Console.WriteLine("1. Add income");
                Console.WriteLine("2. Add expense");
                Console.WriteLine("3. View all transactions");
                Console.WriteLine("4. View financial summary");
                Console.WriteLine("0. Exit");
                Console.WriteLine("--------------------------------");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddTransaction("Income");
                        break;
                    case "2":
                        AddTransaction("Expense");
                        break;
                    case "3":
                        ViewTransactions();
                        break;
                    case "4":
                        ViewSummary();
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        Pause();
                        break;
                }
            }

            Console.WriteLine("Thank you for using Personal Expense Tracker!");
        }

        private static void AddTransaction(string type)
        {
            Console.Clear();
            Console.WriteLine("ADD " + type.ToUpper());
            Console.WriteLine("------------------------------");

            decimal amount;
            Console.Write("Enter amount: ");
            while (!decimal.TryParse(Console.ReadLine(), out amount) || amount <= 0)
            {
                Console.Write("Please enter a number greater than 0: ");
            }

            Console.Write("Enter category: ");
            string category = Console.ReadLine();
            if (String.IsNullOrWhiteSpace(category))
                category = "Other";

            Console.Write("Enter note (optional): ");
            string note = Console.ReadLine();

            transactions.Add(new Transaction(type, amount, category, note));
            Console.WriteLine(type + " added successfully!");
            Pause();
        }

        private static void ViewTransactions()
        {
            Console.Clear();
            Console.WriteLine("ALL TRANSACTIONS");
            Console.WriteLine("------------------------------");

            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions have been added yet.");
            }
            else
            {
                for (int i = 0; i < transactions.Count; i++)
                {
                    Transaction item = transactions[i];
                    Console.WriteLine((i + 1) + ". " + item.Type
                        + " | " + item.Amount.ToString("0.00")
                        + " | " + item.Category
                        + " | " + item.Date.ToString("yyyy-MM-dd HH:mm"));
                    if (!String.IsNullOrWhiteSpace(item.Note))
                        Console.WriteLine("   Note: " + item.Note);
                }
            }

            Pause();
        }

        private static void ViewSummary()
        {
            decimal totalIncome = 0;
            decimal totalExpenses = 0;

            foreach (Transaction item in transactions)
            {
                if (item.Type == "Income")
                    totalIncome += item.Amount;
                else if (item.Type == "Expense")
                    totalExpenses += item.Amount;
            }

            Console.Clear();
            Console.WriteLine("FINANCIAL SUMMARY");
            Console.WriteLine("------------------------------");
            Console.WriteLine("Total income:   " + totalIncome.ToString("0.00"));
            Console.WriteLine("Total expenses: " + totalExpenses.ToString("0.00"));
            Console.WriteLine("Balance:        " + (totalIncome - totalExpenses).ToString("0.00"));
            Pause();
        }

        private static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Press ENTER to continue...");
            Console.ReadLine();
        }
    }
}
