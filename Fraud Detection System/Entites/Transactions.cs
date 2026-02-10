using System.ComponentModel.DataAnnotations;

namespace Fraud_Detection_System.Entites
{
    public class Transactions
    {
        [Key]
        public int TransactionId { get; set; }
        public int Amount { get; set; }
        public DateTime TransferDate { get; set; }
        [Required]
        public string? TransferredFrom { get; set; }
        [Required]
        public string? TransferredTo { get; set; }
        [Required]
        public string? Status { get; set; }
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }


        public int BankAccountId { get; set; }  
        public BankAccount? BankAccount { get; set; }
    }


}
