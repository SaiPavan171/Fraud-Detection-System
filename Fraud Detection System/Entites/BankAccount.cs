using System.ComponentModel.DataAnnotations;

namespace Fraud_Detection_System.Entites
{
    public class BankAccount
    {
        [Key]
        public int BankAccountId { get; set; }
        [Required]
        public string? BankAccountNumber { get; set; }
        [Required]
        public string? Branch { get; set; }
        public int Balance { get; set; }

        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }


        public int BankId { get; set; }
        public Bank? Bank { get; set; }


     
        public ICollection<Transactions> Transactions { get; set; } =  new List<Transactions>();
    }
}
