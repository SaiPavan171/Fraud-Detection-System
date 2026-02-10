using System.ComponentModel.DataAnnotations;

namespace Fraud_Detection_System.Entites
{
    public class Bank
    {
        [Key]
        public int BankId { get; set; }
        public string? BankName { get; set; }


        public ICollection<BankAccount> BankAccounts { get; set; } = new List<BankAccount>();
    }
}
