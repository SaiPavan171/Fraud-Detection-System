using Fraud_Detection_System.Entites;
using Microsoft.EntityFrameworkCore;
using System.Transactions;

namespace Fraud_Detection_System.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<Bank> Bank {  get; set; }
        public DbSet<FraudDetection> FraudDetection { get; set; }
        public DbSet<BankAccount> BankAccounts { get; set; } 
      
       public  DbSet<Customer> Customers { get; set; }
        public  DbSet<Transactions> Transactions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=FraudDetection;Trusted_Connection=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            // one customer have many transactions
            modelBuilder.Entity<Transactions>()
                .HasOne(a => a.Customer)
                .WithMany(a => a.Transactions)
                .HasForeignKey(c => c.CustomerId)
                .OnDelete(DeleteBehavior.NoAction);
            // one bank acc have many transactions
            modelBuilder.Entity<Transactions>()
               .HasOne(a => a.BankAccount)
               .WithMany(a => a.Transactions)
               .HasForeignKey(c => c.BankAccountId)
               .OnDelete(DeleteBehavior.NoAction);

            //one bank - > many bank accounts
            modelBuilder.Entity<BankAccount>()
                .HasOne(a=>a.Bank)
                .WithMany(b=>b.BankAccounts)
                .HasForeignKey(c=>c.BankId)
                .OnDelete(DeleteBehavior.NoAction);
            //one customer -> many Frauds
            modelBuilder.Entity<FraudDetection>()
                .HasOne(a=>a.Customer)
                .WithMany(b=>b.FraudDetections)
                .HasForeignKey(c=>c.CustomerId)
                .OnDelete(DeleteBehavior.NoAction);

            //one customer -> many bank accounts 
            modelBuilder.Entity<BankAccount>()
                .HasOne(a=>a.Customer)
                .WithMany(b=>b.BankAccounts)
                .HasForeignKey(c=>c.CustomerId)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
