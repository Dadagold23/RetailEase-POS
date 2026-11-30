using Order = NEXTEP.Gateway.OrderProcess;
using NEXTEP.Gateway.OrderProcess.Item;
using Xunit;
using static Xunit.Assert;

namespace Common.API.Tests
{
	public class OrderProcessTests
	{
		private readonly Order.OrderProcess _parentProcess;
		private readonly Order.OrderProcess _childProcess;
		private ItemCollection _basicItemCollection;
		private Price _basicPrice;
		private Item _basicItem;

		private void SetupBasicItemCollection(int testPrice, string identifier)
		{
			ResetPrivateVariables();

			_basicPrice.ItemPrice = testPrice;
			_basicItem.Prices.Add(identifier, _basicPrice);
			_basicItemCollection.Add(identifier, _basicItem);
		}
		private void SetupMultipleBasicItems(int count, int priceMultiplier, bool localOverride)
		{
			ResetPrivateVariables();
			for (int i = 1; i <= count; i++)
			{
				if (!localOverride)
				{
					_basicPrice.ItemPrice = i * priceMultiplier;
				}
				else
				{
					_basicPrice.ItemPrice = 0;
				}

				_basicItem.Prices.Add(i.ToString(), _basicPrice);
				_basicItemCollection.Add(i.ToString(), _basicItem);

				_basicItem = new Item();
				_basicPrice = new Price();
				_basicItem.Prices = new PriceCollection();
			}
		}
		private void ResetPrivateVariables()
		{
			_basicItemCollection = new ItemCollection(null);
			_basicPrice = new Price();
			_basicItem = new Item
			{
				Prices = new PriceCollection()
			};
		}

		public OrderProcessTests()
		{
			_parentProcess = new Order.OrderProcess();
			_childProcess = new Order.OrderProcess();

		}

		[Fact(DisplayName = "OverrideChildItemPrices(): When parent has no items to pull prices from then child is unchanged.")]
		public void ParentHasNoItems_ChildGetsNoOverrides()
		{
			SetupBasicItemCollection(1, "1");
			_parentProcess.Items = null;
			_childProcess.Items = _basicItemCollection;

			_parentProcess.OverrideChildItemPrices(_childProcess, false);
			Equal(1, _childProcess.Items["1"].Prices["1"].ItemPrice);
			Empty(_childProcess.ChangedItems);
		}

		[Fact(DisplayName = "OverrideChildItemPrices(): When child has no items then parent cannot override prices.")]
		public void ChildHasNoItems_ChildGetsNoOverride()
		{
			SetupBasicItemCollection(1, "1");
			_parentProcess.Items = _basicItemCollection;
			_childProcess.Items = null;

			_parentProcess.OverrideChildItemPrices(_childProcess, false);
			Null(_childProcess.Items);
			Empty(_childProcess.ChangedItems);
		}

		[Fact(DisplayName = "OverrideChildItemPrices(): When child has no matching items then override nothing.")]
		public void ChildHasNoMatchingItems_ReturnWithNotChanges()
		{
			SetupBasicItemCollection(1, "1");
			_parentProcess.Items = _basicItemCollection;
			SetupBasicItemCollection(2, "2");
			_childProcess.Items = _basicItemCollection;

			_parentProcess.OverrideChildItemPrices(_childProcess, false);
			Equal(2, _childProcess.Items["2"].Prices["2"].ItemPrice);
			Empty(_childProcess.ChangedItems);
		}

		[Fact(DisplayName = "OverrideChildItemPrice(): Child and Parent have a matching item. Override child item price.")]
		public void WhenThereIsAMatchingItem_OverrideChildPrice()
		{
			SetupBasicItemCollection(1, "1");
			_parentProcess.Items = _basicItemCollection;
			SetupBasicItemCollection(2, "1");
			_childProcess.Items = _basicItemCollection;

			_parentProcess.OverrideChildItemPrices(_childProcess, false);
			Equal(1, _childProcess.Items["1"].Prices["1"].ItemPrice);
			Single(_childProcess.ChangedItems);
		}

		[Fact(DisplayName = "OverridChildItemPrice(): Child and Parent have multiple matching items. Override child item prices.")]
		public void MultipleMatchingItems_OverrideChildItemPricesFromCorporatePrices()
		{
			SetupMultipleBasicItems(5, 5, false);
			_parentProcess.Items = _basicItemCollection;
			SetupMultipleBasicItems(5, 5, true);
			_childProcess.Items = _basicItemCollection;

			_parentProcess.OverrideChildItemPrices(_childProcess, false);

			Equal(5, _childProcess.Items["1"].Prices["1"].ItemPrice);
			Equal(10, _childProcess.Items["2"].Prices["2"].ItemPrice);
			Equal(15, _childProcess.Items["3"].Prices["3"].ItemPrice);
			Equal(20, _childProcess.Items["4"].Prices["4"].ItemPrice);
			Equal(25, _childProcess.Items["5"].Prices["5"].ItemPrice);
			Equal(5, _childProcess.ChangedItems.Count);
		}

		[Fact(DisplayName = "OverrideChildItemPrices(): Child is a corporate level order process. Add parent items to child list.")]
		public void ChildIsACorpLevelOrderProcess_AddMatchingParentItemsToChildItemList()
		{
			SetupMultipleBasicItems(5, 5, false);
			_parentProcess.Items = _basicItemCollection;
			SetupMultipleBasicItems(1, 5, true);
			_childProcess.Items = _basicItemCollection;

			_parentProcess.OverrideChildItemPrices(_childProcess, true);
			Equal(5, _childProcess.Items.Count);
		}
	}
}
