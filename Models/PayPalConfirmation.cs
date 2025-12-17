using System;
using System.ComponentModel.DataAnnotations;
using DeckMaster.ViewModels;

namespace DeckMaster.Models
{
    /// <summary>
    /// Represents the data passed to the PayPal confirmation view.
    /// </summary>
    public class PayPalConfirmation
    {
        [EmailAddress]
        public string PayerEmail { get; set; }

        [DataType(DataType.Currency)]
        public string Currency { get; set; }
        public string TransactionId { get; set; }
        public string Amount { get; set; }
        public string PayerName { get; set; }
        public DateTime TransactionDate { get; set; }
        public bool PaymentSuccessful { get; set; }
    }
}

