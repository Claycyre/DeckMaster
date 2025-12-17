using System.ComponentModel.DataAnnotations;

namespace DeckMaster.Models
{
    public class Transaction
    {
        public string Amount { get; set; }
        public int Id { get; set; }
        public string TransactionId { get; set; }
        public string PayerName { get; set; }
        public DateTime TransactionDate { get; set; }
    }
}
