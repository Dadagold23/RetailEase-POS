using System.Collections.Generic;

namespace NEXTEP.Gateway.Web.PublishedMenuItems
{
    public class MenuNode
    {
        public string ContinueMenuId { get; set; }
        public string MenuId { get; set; }
        public List<MenuItem> MenuItems { get; set; }
        public bool IsOnValidPath { get; set; }
        public List<string> ParentPaths { get; set; }

        public MenuNode()
        {
            IsOnValidPath = false;
            MenuItems = new List<MenuItem>();
            ParentPaths = new List<string>();
        }

        public bool IsOnNewMenuPath(string parentPathMenuId)
        {
            return !ParentPaths.Contains(parentPathMenuId);
        }

    }
}
