namespace NEXTEP.Gateway.API.Models.Orders
{
    /// <summary>
    /// Hold data about the order payment record.
    /// </summary>
    public class OrderPayment
    {
        /// <summary>
        /// Account name of the payment.
        /// </summary>
        public string AccountName { get; set; }
        /// <summary>
        /// Remaining balance, if applicable payment was used.
        /// </summary>
        public string RemainingBalance { get; set; }
        /// <summary>
        /// Amount charged for the tender type.
        /// </summary>
        public string AmountCharged { get; set; }
        /// <summary>
        /// Account number of the tender.
        /// </summary>
        public string AccountNumber { get; set; }
        /// <summary>
        /// Name of the tender.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Usage of the tender.
        /// </summary>
        public string Usage { get; set; }
        /// <summary>
        /// Is the tender a card?
        /// </summary>
        public bool IsCard { get; set; }
        /// <summary>
        /// Is the tender a counter?
        /// </summary>
        public bool IsCounter { get; set; }
        /// <summary>
        /// Is the tender a loyalty?
        /// </summary>
        public bool IsLoyalty { get; set; }
        /// <summary>
        /// Is the tender cash?
        /// </summary>
        public bool IsCash { get; set; }
    }
}