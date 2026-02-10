using Fraud_Detection_System.Context;
using Fraud_Detection_System.Entites;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Net.Http.Headers;

public class Program
{
   static async Task  Main(string[ ] args)
    {
        Console.WriteLine("                                    Welcome To Fraud Detection System");
        AppDbContext context = new AppDbContext();
        var status = true;
        while (status)
        {
            Console.WriteLine();
            Console.WriteLine("Available Options Are: ");
            Console.WriteLine("1.Add Customer: ");
            Console.WriteLine("2.Add Bank Account");
            Console.WriteLine("3.Deposit Amount");
            Console.WriteLine("4.Withdraw Amount");
            Console.WriteLine("5.Transfering AMount");
            Console.WriteLine("6.Filter Account");
            Console.WriteLine("7.Most Frequent Top 10 Customer");
            Console.WriteLine("8.Add Bank ");
            Console.WriteLine("9.Total Frauds ");
            Console.WriteLine("10.Check Frauds By Transactions");
            Console.WriteLine("11.Exit");
            Console.WriteLine();
            Console.WriteLine("Enter Your Choice: ");
            if(!int.TryParse(Console.ReadLine(),out int choice))
            {
                Console.WriteLine("Invalid Data");
                break;
            }
            switch (choice)
            {
                case 8:
                    Console.WriteLine("Adding Bank");
                    await AddBankAsync(context);
                    break;
                case 11:
                    Console.WriteLine("Exiting....");
                    status = false;
                    break;
                case 9:
                    Console.WriteLine("Total Frauds");
                    await FraudsAsync(context);
                    break;
                case 10:
                    Console.WriteLine("Checking Frauds");
                    await CheckFrauds(context);
                    break;
                case 1:
                    Console.WriteLine("Adding Customer");
                    await AddCustomerAsync(context);
                    break;
                case 2:
                    Console.WriteLine("Adding Bank Account");
                    await AddBankAccountAsync(context);
                    break;
                case 3:
                    Console.WriteLine("Depositing Amount");
                    await DepositAmountAsync(context);
                    break;
                case 4:
                    Console.WriteLine("Withdrawing AMount");
                    await WithdrawAmountAsync(context);
                    break;
                case 5:
                    Console.WriteLine("Transfer Amoount");
                    await TransferAmountAsync(context);
                    break;
                case 6:
                    Console.WriteLine("Filtering Accounts");
                    await FilterAccountAsync(context);
                    break;
                case 7:
                    Console.WriteLine("Top 10 Customers");
                    await TopTenAsync(context);
                    break;
            }


        }
    }
    static async Task CheckFrauds(AppDbContext context)
    {
        var grouped = await context.Transactions
            .Where(z=>z.TransferDate==DateTime.Today)
            .GroupBy(a => a.CustomerId)
            .Select(c => new
            {
                customerId= c.Key,
                Count = c.Count()

            }).ToListAsync();
        foreach (var group in grouped)
        {
            if (group.Count >= 3)
            {
                var fraud = new FraudDetection { FraudName = "Morethan 3 Transactions a Day", CustomerId = group.customerId };
                await context.FraudDetection.AddAsync(fraud);
            }
        }
        await context.SaveChangesAsync();
        Console.WriteLine("Frauds Checked and Recorded!");
    }
    static async Task FraudsAsync(AppDbContext context)
    {
        var frauds = await context.FraudDetection
            .GroupBy(a => a.CustomerId)
            .Select(b => new
            {
                customerId = b.Key,
                TotalFrauds = b.Count()
            }).ToListAsync();
        foreach(var item in frauds)
        {
            var customer = await context.Customers.FirstOrDefaultAsync(a => a.CustomerId == item.customerId);
            Console.WriteLine($"Customer Name : {customer!.CustomerName}  Total Frauds : {item.TotalFrauds}");
        }
        
    }
    static async Task AddBankAsync(AppDbContext context)
    {
        Console.WriteLine("Enter Bank Name :");
        var name = Console.ReadLine();
        if (string.IsNullOrEmpty(name)) 
        {
            Console.WriteLine("Bank name Can not be Empty!");
            return;
        }
        var bank = new Bank { BankName = name};
        await context.Bank.AddAsync(bank);
        Console.WriteLine(context.Entry(bank).State);
        await context.SaveChangesAsync();

        Console.WriteLine("Bank Added Successfully!");
    }
    static async Task FilterAccountAsync(AppDbContext context)
    {
        Console.WriteLine("Enter Property Name :");
        var name = Console.ReadLine();
        if (string.IsNullOrEmpty(name))
        {
            Console.WriteLine("Name Can not be Null!");
            return;
        }
        Console.WriteLine("Enter Value :");
        object value =Convert.ToInt32( Console.ReadLine());
        var accounts = await context.BankAccounts.Where(Filter(name, value!)).ToListAsync();
        foreach(var acc in accounts)
        {
            Console.WriteLine($"Account Id :{acc.BankAccountId} Account Number:{acc.BankAccountNumber}    Amount  :{acc.Balance} ");
        }
    }
    static Expression<Func<BankAccount,bool>> Filter(string propertyName , object value)
    {
        var para = Expression.Parameter(typeof(BankAccount), "b");
        var property = Expression.Property(para, propertyName);
        object converted;
        if (property.Type == typeof(string))
        {
             converted = value.ToString()!;
            var constant = Expression.Constant(converted);
            var comparision = Expression.Equal(property, constant);
            return Expression.Lambda<Func<BankAccount, bool>>(comparision, para);
        }
        else if (property.Type == typeof(int))
        {
            converted = Convert.ToInt32(value);
            var constant = Expression.Constant(converted);
            var comparision = Expression.GreaterThanOrEqual(property, constant);
            return Expression.Lambda<Func<BankAccount, bool>>(comparision, para);

        }
        else
        {
            throw new NotSupportedException("Type not Found!");
        }
           
        
    }
    static async Task TopTenAsync(AppDbContext context)
    {
        var grouped = await context.Transactions
            .GroupBy(b => b.CustomerId)
            .Select(c => new
            {
                customerId = c.Key,
                TotalTransactions = c.Count()
            })
            .OrderByDescending(e=>e.TotalTransactions)
            .Take(10)
            .ToListAsync();
        foreach (var group in grouped)
        {
            var customer = await context.Customers.FirstOrDefaultAsync(a => a.CustomerId == group.customerId);
            Console.WriteLine($"Customer Name :{customer!.CustomerName}     Total Transactions : {group.TotalTransactions} ");
        }

    }
    static async Task TransferAmountAsync(AppDbContext context)
    {
       
        Console.WriteLine("Enter From Account Id :");
        if (!int.TryParse(Console.ReadLine(), out int from))
        {
            Console.WriteLine("Invalid Data");
            return;
        }
        var fromacc = await context.BankAccounts.FirstOrDefaultAsync(a => a.BankAccountId == from);
        if (fromacc == null)
        {
            Console.WriteLine("No Such Bank Account Found!");
            return;
        }
        Console.WriteLine("Enter To Account Id :");
        if (!int.TryParse(Console.ReadLine(), out int to))
        {
            Console.WriteLine("Invalid Data");
            return;
        }
        var toacc = await context.BankAccounts.FirstOrDefaultAsync(a => a.BankAccountId == to);
        if (fromacc == null)
        {
            Console.WriteLine("No Such Bank Account Found!");
            return;
        }
        Console.WriteLine("Enter Amount to Transfer : ");
        if (!int.TryParse(Console.ReadLine(), out int amount))
        {
            Console.WriteLine("Invalid Data");
            return;
        }
        if (amount > fromacc.Balance)
        {
            Console.WriteLine("You Can not Transfer More Than u have ");
            return;
        }
        if (amount > 5000)
        {
            var fraud = new FraudDetection { FraudName = "Tried to Transfer More Than 5000", CustomerId = fromacc.CustomerId };
            await context.FraudDetection.AddAsync(fraud);
        }
        fromacc.Balance -= amount;
        toacc!.Balance += amount;
        var transaction = new Transactions { TransferDate = DateTime.Today, Status = "Transfer",CustomerId = fromacc.CustomerId, BankAccountId = fromacc.BankAccountId, Amount = amount, TransferredFrom = fromacc.BankAccountNumber, TransferredTo = toacc.BankAccountNumber };
        await context.Transactions.AddAsync(transaction);
        Console.WriteLine(context.Entry(transaction).State);
        await context.SaveChangesAsync();
       
        Console.WriteLine("Transfered Sucessfully!");
    }
    static async Task WithdrawAmountAsync( AppDbContext context)
    {
        Console.WriteLine("Enter Customer Id :");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid Data");
            return;
        }
        var customer = await context.Customers.FirstOrDefaultAsync(a => a.CustomerId == id);
        if (customer == null)
        {
            Console.WriteLine("No Such Customer Found!");
            return;
        }
        var account = await context.BankAccounts.FirstOrDefaultAsync(a => a.CustomerId == id);
        if (account == null)
        {
            Console.WriteLine("This Customer Doesn't Have any Account");
            return;
        }
        Console.WriteLine("Enter Amount To Withdraw :");
        if (!int.TryParse(Console.ReadLine(), out int amount))
        {
            Console.WriteLine("Invalid Data");
            return;
        }
        if (amount > account.Balance)
        {
            Console.WriteLine("You Can not Withdraw More than u have :");
            return;
        }
        if (amount > 5000)
        {
            var fraud = new FraudDetection { FraudName = "Try to Withdrawn More Than 5000", CustomerId = id };
            await context.FraudDetection.AddAsync(fraud);
        }
        account.Balance -= amount;
        var transaction = new Transactions { TransferDate = DateTime.Today, CustomerId = customer.CustomerId, BankAccountId = account.BankAccountId, Amount = amount, TransferredFrom = "", TransferredTo = "" ,Status="Withdrawn"};
        await context.Transactions.AddAsync(transaction);
        Console.WriteLine(context.Entry(transaction).State);
        await context.SaveChangesAsync();
     
        Console.WriteLine("Withdrawn Sucessfully!");

    }
    static async Task DepositAmountAsync( AppDbContext context)
    {
        Console.WriteLine("Enter Customer Id :");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid Data");
            return;
        }
        var customer = await context.Customers.FirstOrDefaultAsync(a => a.CustomerId == id);
        if (customer == null)
        {
            Console.WriteLine("No Such Customer Found!");
            return;
        }
        var account = await context.BankAccounts.FirstOrDefaultAsync(a => a.CustomerId == id);
        if (account == null)
        {
            Console.WriteLine("This Customer Doesn't Have any Account");
            return;
        }
        Console.WriteLine("Enter Amount :");
        if (!int.TryParse(Console.ReadLine(), out int amount))
        {
            Console.WriteLine("Invalid Data");
            return;
        }
        if (amount <= 0)
        {
            Console.WriteLine("Amount Must be Greater Than Zero :");
            return;
        }
        if(amount > 5000) 
        {
            var fraud = new FraudDetection { FraudName ="Try to Deposited More Than 5000", CustomerId = id};
            await context.FraudDetection.AddAsync(fraud);
        }
        account.Balance += amount;
        var transaction = new Transactions { TransferDate=DateTime.Today, CustomerId=customer.CustomerId,BankAccountId= account.BankAccountId,Amount=amount,TransferredFrom="",TransferredTo="",Status = "Deposited"};
        await context.Transactions.AddAsync(transaction);
        Console.WriteLine(context.Entry(transaction).State);
        await context.SaveChangesAsync();
        
        Console.WriteLine("Deposited Sucessfully!");

    }
    static async Task AddBankAccountAsync(AppDbContext context)
    {
        Console.WriteLine("Enter Customer Id :");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid Data");
            return;
        }
        var customer = await context.Customers.FirstOrDefaultAsync(a=>a.CustomerId == id);
        if (customer == null)
        {
            Console.WriteLine("No Such Customer Found!");
            return;
        }
        Console.WriteLine("Enter Bank Id :");
        if (!int.TryParse(Console.ReadLine(), out int bankid))
        {
            Console.WriteLine("Invalid Data");
            return;
        }
        var bank = await context.Bank.FirstOrDefaultAsync(a=>a.BankId==bankid)  ;
        if(bank == null)
        {
            Console.WriteLine("No Such Bank Found!");
            return;
        }
        Console.WriteLine("Enter BankAccount Number:");
        var number = Console.ReadLine();
        if (string.IsNullOrEmpty(number))
        {
            Console.WriteLine("Name Cannot be Empty!");
            return;
        }
        var account = await context.BankAccounts.FirstOrDefaultAsync(a=>a.BankAccountNumber== number)   ;
        if(account != null)
        {
            Console.WriteLine("Bank Account Already Presented!");
            return;
        }
        account = new BankAccount {  BankAccountNumber = number ,CustomerId=id,BankId= bankid, Branch="Hoodie",Balance =500};
        bank.BankAccounts.Add(account);
        await context.BankAccounts.AddAsync(account);
        Console.WriteLine(context.Entry(account).State);
        await context.SaveChangesAsync();
       
        Console.WriteLine("BankAccount Added Successfully!");
    }
    static async  Task AddCustomerAsync(AppDbContext context)
    {
        Console.WriteLine("Enter Customer Name:");
        var name = Console.ReadLine();
        if (string.IsNullOrEmpty(name))
        {
            Console.WriteLine("Name Cannot be Empty!");
            return;
        }
        Console.WriteLine("Enter Customer Email:");
        var email = Console.ReadLine();
        if (string.IsNullOrEmpty(email))
        {
            Console.WriteLine("Email Cannot be Empty!");
            return;
        }
        Console.WriteLine("Enter Customer Country:");
        var country = Console.ReadLine();
        if (string.IsNullOrEmpty(country))
        {
            Console.WriteLine("Country Cannot be Empty!");
            return;
        }
        var customer = new Customer { CustomerName = name ,CustomerEmail=email,Country =country}; ;
        await context.Customers.AddAsync(customer);
        Console.WriteLine(context.Entry(customer).State);
        await context.SaveChangesAsync();
       
        Console.WriteLine("Customer Added Successfully!");
    }
}