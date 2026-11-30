using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.API
{
    /// <summary>
    /// This class is used to encapsulate common properties of inventory items specified on purchase orders and in receive inventory.
    /// </summary>
    public class InventoryItemOrder : IEquatable<InventoryItemOrder>
    {
        public Guid InventoryClassId { get; set; }
        public decimal Cost { get; set; }
        public decimal Quantity { get; set; }
        public string Name { get; set; }

        public bool Equals(InventoryItemOrder other)
        {

            //Check whether the compared object is null.
            if (Object.ReferenceEquals(other, null)) return false;

            //Check whether the compared object references the same data.
            if (Object.ReferenceEquals(this, other)) return true;

            //Check whether the products' properties are equal.
            return InventoryClassId.Equals(other.InventoryClassId) && Cost.Equals(other.Cost) && Quantity.Equals(other.Quantity) && Name.Equals(other.Name);
        }

        // If Equals() returns true for a pair of objects 
        // then GetHashCode() must return the same value for these objects.
        public override int GetHashCode()
        {
            int hashInventoryClassId = InventoryClassId.GetHashCode();

            int hashCost = Cost.GetHashCode();

            int hashQuantity = Quantity.GetHashCode();

            int hashName = Name.GetHashCode();

            //Calculate the hash code for the inventory item order.
            return hashInventoryClassId ^ hashCost ^ hashQuantity ^ hashName;
        }

    }
}
