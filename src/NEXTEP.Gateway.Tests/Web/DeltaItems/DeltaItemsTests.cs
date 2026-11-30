using NEXTEP.Gateway.Web;
using System.Collections.Generic;
using Xunit;
using static Xunit.Assert;

namespace Gateway.Web.Tests
{
    public class DeltaItemsTests
    {
        private DeltaItemsForPublishing _deltaItems;
        private List<string> _testXML;

        private void SetupDeltaItems(List<string> sessionList, List<string> trackedList)
        {
            _deltaItems = new DeltaItemsForPublishing(sessionList, trackedList);
        }

        public DeltaItemsTests()
        {
            _testXML = new List<string>() { "<ITEM posid=\"TestPOSID\"></ITEM>" };
        }

        [Fact(DisplayName = "GetUpdatedDeltaList(): Session is null, and tracked list is null. Return Null.")]
        public void SessionIsNull_TrackedIsNull_SessionWillBeSetToNull()
        {
            SetupDeltaItems(null, null);
            Null(_deltaItems.GetUpdatedDeltaList());
        }
        [Fact(DisplayName = "GetUpdatedDeltaList(): SessionIsEmptyList and Tracked is empty list. Return null.")]
        public void SessionIsEmpty_TrackedIsEmpty_ReturnNull() 
        {
            SetupDeltaItems(new List<string>(), new List<string>());
            Null(_deltaItems.GetUpdatedDeltaList());
        }

        [Fact(DisplayName = "GetUpdatedDeltaList(): Session is null and tracked list is not null. Return tracked list.")]
        public void SessionIsNull_TrackedIsNotNull_ReturnListOfOne()
        {
            SetupDeltaItems(null, _testXML);
            Single(_deltaItems.GetUpdatedDeltaList());
        }
        [Fact(DisplayName = "GetUpdatedDeltaList(): Session is not null. Tracked is null. Return session list.")]
        public void SesisonHasOne_TrackedListIsNull_ReturnSesisonList()
        {
            SetupDeltaItems(_testXML, null);
            Single(_deltaItems.GetUpdatedDeltaList());
        }

        [Fact(DisplayName = "GetUpdatedDeltaList(): Session is not null and tracked list is not null. Both unique items. Return list of two items.")]
        public void SessionHasOne_TrackedHasOne_ReturnListOfTwo()
        {
            SetupDeltaItems(new List<string>() { "<ITEM posid=\"TestPOSID2\"></ITEM>" }, _testXML);
            Equal(2, _deltaItems.GetUpdatedDeltaList().Count);
        }

        [Fact(DisplayName = "GetUpdatedDeltaList(): Session and Tracked have the same item. Return unique item with no duplicate.")]
        public void BothHaveTheSameItem_ReturnUniqueList()
        {
            SetupDeltaItems(_testXML, _testXML);
            Single(_deltaItems.GetUpdatedDeltaList());
        }
    }
}
