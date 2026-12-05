                using System;
using System.Collections.Generic;

namespace PersonalExpenseTrackerV2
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
                Console.WriteLine("             V2");
                Console.WriteLine("================================");
                Console.WriteLine("1. Add income");
                Console.WriteLine("2. Add expense");
                Console.WriteLine("3. View transactions");
                Console.WriteLine("4. Financial summary");
                Console.WriteLine("5. Edit transaction");
                Console.WriteLine("6. Delete transaction");
                Console.WriteLine("0. Exit");
                Console.WriteLine("--------------------------------");
                Console.Write("Choose an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddTransaction("Income"); break;
                    case "2": AddTransaction("Expense"); break;
                    case "3": ViewTransactions(); break;
                    case "4": ViewSummary(); break;
                    case "5": EditTransaction(); break;
                    case "6": DeleteTransaction(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Invalid choice."); Pause(); break;
                }
            }
            Console.WriteLine("Thank you for using Personal Expense Tracker V2!");
        }

        private static void AddTransaction(string type)
        {
            Console.Clear();
            Console.WriteLine("ADD " + type.ToUpper());
            decimal amount = GetPositiveAmount("Enter amount: ");
            Console.Write("Enter category: ");
            string category = GetTextOrDefault("Other");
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
            if (transactions.Count == 0)
                Console.WriteLine("No transactions found.");
            else
                DisplayTransactions();
            Pause();
        }

        private static void DisplayTransactions()
        {
            for (int i = 0; i < transactions.Count; i++)
            {
                Transaction item = transactions[i];
                Console.WriteLine((i + 1) + ". " + item.Type + " | Amount: " + item.Amount.ToString("0.00")
                    + " | Category: " + item.Category + " | Date: " + item.Date.ToString("yyyy-MM-dd HH:mm"));
                if (!String.IsNullOrWhiteSpace(item.Note))
                    Console.WriteLine("   Note: " + item.Note);
            }
        }

        private static void EditTransaction()
        {
            Console.Clear();
            Console.WriteLine("EDIT TRANSACTION");
            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions to edit.");
                Pause();
                return;
            }

            DisplayTransactions();
            int index = GetTransactionIndex("Enter transaction number to edit: ");
            Transaction item = transactions[index];

            Console.WriteLine("Leave a field blank to keep its current value.");
            Console.Write("New amount [" + item.Amount.ToString("0.00") + "]: ");
            string amountText = Console.ReadLine();
            if (!String.IsNullOrWhiteSpace(amountText))
            {
                decimal newAmount;
                while (!decimal.TryParse(amountText, out newAmount) || newAmount <= 0)
                {
                    Console.Write("Enter a number greater than 0: ");
                    amountText = Console.ReadLine();
                }
                item.Amount = newAmount;
            }


Console.Write("New category [" + item.Category + "]: ");
            string newCategory = Console.ReadLine();
            if (!String.IsNullOrWhiteSpace(newCategory))
                item.Category = newCategory;

            Console.Write("New note [" + item.Note + "]: ");
            string newNote = Console.ReadLine();
            if (!String.IsNullOrWhiteSpace(newNote))
                item.Note = newNote;

            Console.WriteLine("Transaction updated successfully!");
            Pause();
        }

        private static void DeleteTransaction()
        {
            Console.Clear();
            Console.WriteLine("DELETE TRANSACTION");
            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions to delete.");
                Pause();
                return;
            }

            DisplayTransactions();
            int index = GetTransactionIndex("Enter transaction number to delete: ");
            Console.Write("Are you sure? (Y/N): ");
            string confirm = Console.ReadLine();
            if (confirm.Equals("Y", StringComparison.OrdinalIgnoreCase))
            {
                transactions.RemoveAt(index);
                Console.WriteLine("Transaction deleted.");
            }
            else
                Console.WriteLine("Deletion cancelled.");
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
                else
                    totalExpenses += item.Amount;
            }

            Console.Clear();
            Console.WriteLine("FINANCIAL SUMMARY");
            Console.WriteLine("Total income:   " + totalIncome.ToString("0.00"));
            Console.WriteLine("Total expenses: " + totalExpenses.ToString("0.00"));
            Console.WriteLine("Balance:        " + (totalIncome - totalExpenses).ToString("0.00"));
            Pause();
        }

        private static decimal GetPositiveAmount(string prompt)
        {
            decimal amount;
            Console.Write(prompt);
            while (!decimal.TryParse(Console.ReadLine(), out amount) || amount <= 0)
                Console.Write("Please enter a number greater than 0: ");
            return amount;
        }

        private static int GetTransactionIndex(string prompt)
        {
            int number;
            Console.Write(prompt);
            while (!int.TryParse(Console.ReadLine(), out number) || number < 1 || number > transactions.Count)
                Console.Write("Choose a valid transaction number: ");
            return number - 1;
        }

        private static string GetTextOrDefault(string defaultValue)
        {
            string text = Console.ReadLine();
            return String.IsNullOrWhiteSpace(text) ? defaultValue : text;
        }

        private static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Press ENTER to continue...");
            Console.ReadLine();
        }
    }
}