using NEXTEP.Gateway.Web.PublishedMenuItems;
using Xunit;
using static Xunit.Assert;

namespace NEXTEP.Gateway.Tests.Web.MenuManagement
{
    public class MenuNodeTests
    {
        private MenuNode _node;

        public MenuNodeTests()
        {
            _node = new MenuNode();
        }

        [Fact(DisplayName = "MenuNode does not have parent in its path list. Return TRUE.")]
        public void ParentIdIsNotInMenuNodePathList_ReturnTrue()
        {
            True(_node.IsOnNewMenuPath("1"));
        }
        [Fact(DisplayName = "MenuNode has a parent path id in its list, but it is not the one passed in. Returns TRUE.")]
        public void NodeHasDifferentParentInList_ReturnTrue()
        {
            _node.ParentPaths.Add("1");
            True(_node.IsOnNewMenuPath("2"));
        }
        [Fact(DisplayName = "MenuNode has the parent path id in its list. Return FALSE.")]
        public void NodeHasParentPathIdInList_ReturnFalse()
        {
            _node.ParentPaths.Add("1");
            False(_node.IsOnNewMenuPath("1"));
        }
    }
}
