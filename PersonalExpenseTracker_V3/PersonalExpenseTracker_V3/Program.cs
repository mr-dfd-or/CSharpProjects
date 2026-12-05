
using System;
using System.Collections.Generic;
using System.IO;

namespace PersonalExpenseTrackerV3
{
    internal class Transaction
    {
        public string Type;
        public decimal Amount;
        public string Category;
        public string Note;
        public DateTime Date;

        public Transaction(string type, decimal amount,
            string category, string note)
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
        private static List<Transaction> transactions =
            new List<Transaction>();

        private static string filePath = "transactions.txt";

        static void Main(string[] args)
        {
            LoadTransactions();

            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("================================");
                Console.WriteLine("    PERSONAL EXPENSE TRACKER");
                Console.WriteLine("              V3");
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

                    case "5":
                        EditTransaction();
                        break;

                    case "6":
                        DeleteTransaction();
                        break;

                    case "0":
                        SaveTransactions();
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        Pause();
                        break;
                }
            }

            Console.WriteLine("Thank you for using V3!");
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

            transactions.Add(
                new Transaction(type, amount, category, note));

            SaveTransactions();

            Console.WriteLine("Transaction added successfully!");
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

                Console.WriteLine(
                    (i + 1) + ". " + item.Type +
                    " | Amount: " + item.Amount.ToString("0.00") +
                    " | Category: " + item.Category +
                    " | Date: " + item.Date.ToString("yyyy-MM-dd HH:mm"));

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

            int index = GetTransactionIndex(
                "Enter transaction number to edit: ");

            Transaction item = transactions[index];

            Console.Write("New amount (blank to keep): ");
            string amountInput = Console.ReadLine();

            decimal newAmount;

            if (amountInput != "" &&
                decimal.TryParse(amountInput, out newAmount) &&
                newAmount > 0)
            {
                item.Amount = newAmount;
            }

            Console.Write("New category (blank to keep): ");
            string newCategory = Console.ReadLine();

            if (!String.IsNullOrWhiteSpace(newCategory))
                item.Category = newCategory;

            Console.Write("New note (blank to keep): ");
            string newNote = Console.ReadLine();

            if (!String.IsNullOrWhiteSpace(newNote))
                item.Note = newNote;

            SaveTransactions();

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

            int index = GetTransactionIndex(
                "Enter transaction number to delete: ");

            transactions.RemoveAt(index);

            SaveTransactions();

            Console.WriteLine("Transaction deleted successfully!");
            Pause();
        }

        private static void ViewSummary()
        {
            Console.Clear();
            Console.WriteLine("FINANCIAL SUMMARY");

            decimal income = 0;
            decimal expenses = 0;

            foreach (Transaction item in transactions)
            {
                if (item.Type == "Income")
                    income += item.Amount;
                else
                    expenses += item.Amount;
            }

            Console.WriteLine("Total Income: " +
                income.ToString("0.00"));

            Console.WriteLine("Total Expenses: " +
                expenses.ToString("0.00"));

            Console.WriteLine("Balance: " +
                (income - expenses).ToString("0.00"));

            Pause();
        }

        private static void SaveTransactions()
        {
            try
            {
                List<string> lines = new List<string>();

                foreach (Transaction item in transactions)
                {
                    string line =
                        item.Type + "|" +
                        item.Amount.ToString(
                            System.Globalization.CultureInfo.InvariantCulture) + "|" +
                        item.Category.Replace("|", "/") + "|" +
                        (item.Note == null ? "" : item.Note.Replace("|", "/"))
                            .Replace("\r", " ").Replace("\n", " ") + "|" +
                        item.Date.Ticks.ToString();

                    lines.Add(line);
                }

                File.WriteAllLines(filePath, lines.ToArray());
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not save transactions: " +
                    ex.Message);
            }
        }

        private static void LoadTransactions()
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    File.WriteAllText(filePath, "");
                    return;
                }

                string[] lines = File.ReadAllLines(filePath);

                foreach (string line in lines)
                {
                    string[] parts = line.Split('|');

                    if (parts.Length == 5)
                    {
                        decimal amount;
                        long ticks;

                        if (decimal.TryParse(parts[1],
                            System.Globalization.NumberStyles.Number,
                            System.Globalization.CultureInfo.InvariantCulture,
                            out amount) &&
                            long.TryParse(parts[4], out ticks))
                        {
                            Transaction item = new Transaction(
                                parts[0],
                                amount,
                                parts[2],
                                parts[3]);

                            item.Date = new DateTime(ticks);

                            transactions.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not load transactions: " +
                    ex.Message);
                Pause();
            }
        }

        private static decimal GetPositiveAmount(string prompt)
        {
            decimal amount;

            Console.Write(prompt);

            while (!decimal.TryParse(Console.ReadLine(), out amount)
                || amount <= 0)
            {
                Console.Write("Enter a valid positive amount: ");
            }

            return amount;
        }

        private static int GetTransactionIndex(string prompt)
        {
            int number;

            Console.Write(prompt);

            while (!int.TryParse(Console.ReadLine(), out number)
                || number < 1 || number > transactions.Count)
            {
                Console.Write("Choose a valid transaction number: ");
            }

            return number - 1;
        }

        private static string GetTextOrDefault(string defaultValue)
        {
            string input = Console.ReadLine();

            if (String.IsNullOrWhiteSpace(input))
                return defaultValue;

            return input;
        }

        private static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }
    }
}
