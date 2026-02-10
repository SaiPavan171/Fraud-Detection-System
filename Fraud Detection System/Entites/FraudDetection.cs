using System.ComponentModel.DataAnnotations;

namespace Fraud_Detection_System.Entites
{
    public class FraudDetection
    {
        [Key]
        public int FraudId { get; set; }

        public string? FraudName { get; set; }



        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
    }
}
