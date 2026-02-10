using System.ComponentModel.DataAnnotations;

namespace Fraud_Detection_System.Entites
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }
        [Required]
        public string? CustomerName { get; set; }
        [Required,EmailAddress]
        public string? CustomerEmail { get; set; }
        [Required]
        public string?  Country { get; set; }



        public ICollection<BankAccount> BankAccounts { get; set; } = new List<BankAccount>();   

        public ICollection<Transactions> Transactions { get; set; } = new List<Transactions>(); 

        public ICollection<FraudDetection> FraudDetections = new List<FraudDetection>();

    }
}
