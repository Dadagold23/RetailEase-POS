namespace NEXTEP.Gateway.API.Models.Orders
{
    /// <summary>
    /// Order discount record
    /// </summary>
    public class OrderDiscount
    {
        /// <summary>
        /// Name of the discount
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Amount of the discount
        /// </summary>
        public string Amount { get; set; }
    }
}