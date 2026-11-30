using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NEXTEP.Gateway.WebControls
{
    /// <summary>
    /// Custom override of the SiteMapPath control. This override gives us the ability to change the text that is rendered on the breadcrumbs per user session
    /// </summary>
    [DefaultProperty("Text")]
    [ToolboxData("<{0}:SiteMapPath runat=server></{0}:SiteMapPath>")]
    public class SiteMapPath : System.Web.UI.WebControls.SiteMapPath
    {
        protected override void RenderContents(HtmlTextWriter output)
        {
            string renderedContents = String.Empty;
            SiteMapNode workingNode = null;
            StringBuilder renderedSiteMapNodeItem = null;
            System.IO.StringWriter sw = null;
            HtmlTextWriter siteMapNodeWriter = null;
            string originalRender = null;

            for (int i = base.Controls.Count; i > 0; i--)
            {
                SiteMapNodeItem siteMapNodeItem = (SiteMapNodeItem)base.Controls[i - 1];
                //get the current SiteMap node
                switch (siteMapNodeItem.ItemType)
                {
                    case SiteMapNodeItemType.Current:
                        workingNode = SiteMap.CurrentNode;
                        break;
                    case SiteMapNodeItemType.Root:
                        workingNode = null; //SiteMap.RootNode;
                        break;
                    case SiteMapNodeItemType.PathSeparator:
                        break;
                    case SiteMapNodeItemType.Parent:
                        workingNode = workingNode.ParentNode;
                        break;
                }

                if (workingNode != null && GetNodeVisible(workingNode))
                {
                    if (siteMapNodeItem.ItemType == SiteMapNodeItemType.PathSeparator && i <= 1)
                    {
                        //render out any special icon
                    }
                    else if (i <= 2)
                    {

                    }
                    else
                    {
                        //render the child control as it normally would be rendered
                        renderedSiteMapNodeItem = new StringBuilder();
                        sw = new System.IO.StringWriter(renderedSiteMapNodeItem);
                        siteMapNodeWriter = new HtmlTextWriter(sw);
                        siteMapNodeItem.RenderControl(siteMapNodeWriter);
                        originalRender = renderedSiteMapNodeItem.ToString();

                        if (workingNode != null && siteMapNodeItem.ItemType != SiteMapNodeItemType.PathSeparator)
                        {
                            originalRender = originalRender.Replace(">" + workingNode.Title + "<", ">" + GetNodeTitle(workingNode) + "<");
                        }

                        renderedContents = originalRender + renderedContents;
                    }
                }
            }

            output.Write(renderedContents);
        }

        private bool GetNodeVisible(SiteMapNode siteMapNode)
        {
            //if the session is set for this then use it, else use the default text
            if (SiteMapVisibility.ContainsKey(siteMapNode.Key))
            {
                return SiteMapVisibility[siteMapNode.Key];
            }
            else
            {
                return true;
            }
        }

        private string GetNodeTitle(SiteMapNode siteMapNode)
        {
            //if the session is set for this then use it, else use the default text
            if (SiteMapTitles.ContainsKey(siteMapNode.Key))
            {
                return SiteMapTitles[siteMapNode.Key];
            }
            else
            {
                return siteMapNode.Title;
            }
        }

        /// <summary>
        /// override the current node text from the sitemap 
        /// This text will be specific to the current session
        /// </summary>
        /// <param name="title"></param>
        public void SetCurrentNodeTitle(string title)
        {
            SiteMapTitles[SiteMap.CurrentNode.Key] = title;
        }


        public void SetSitePathNodeVisibility(string key, bool visible)
        {
            try
            {
                if (!SiteMapVisibility.ContainsKey(key))
                {
                    SiteMapVisibility.Add(key, visible);
                }

                SiteMapVisibility[key] = visible;
            }
            catch
            {}
        }


        private System.Collections.Generic.Dictionary<string, string> SiteMapTitles
        {
            get
            {
                System.Collections.Generic.Dictionary<string, string> siteMapTitles = (System.Collections.Generic.Dictionary<string, string>)HttpContext.Current.Session["SiteMapPath_CustomSiteMap"];

                if (siteMapTitles == null)
                {
                    siteMapTitles = new Dictionary<string, string>();
                    HttpContext.Current.Session["SiteMapPath_CustomSiteMap"] = siteMapTitles;
                }

                return siteMapTitles;
            }
        }

        private System.Collections.Generic.Dictionary<string, bool> SiteMapVisibility
        {
            get
            {
                System.Collections.Generic.Dictionary<string, bool> siteMapVisible = (System.Collections.Generic.Dictionary<string, bool>)HttpContext.Current.Session["SiteMapPath_siteMapVisible"];

                if (siteMapVisible == null)
                {
                    siteMapVisible = new Dictionary<string, bool>();
                    HttpContext.Current.Session["SiteMapPath_siteMapVisible"] = siteMapVisible;
                }

                return siteMapVisible;
            }
        }

        public void ClearAllSiteMapTitles()
        {
            SiteMapTitles.Clear();
        }
    }
}
