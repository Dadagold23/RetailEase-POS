using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Web.LocationMaintenance
{
    public partial class LogBookEditForm : NEXTEP.Gateway.WebControls.BaseUserControl
    {
        private object _dataItem = null;

        protected void Page_Load(object sender, EventArgs e)
        {
			
        }        
        
        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {
            this.DataBinding += new System.EventHandler(this.LogBookEditForm_DataBinding);
            base.OnInit(e);
        }

        #endregion

        public object DataItem
        {
            get
            {
                return this._dataItem;
            }
            set
            {
                this._dataItem = value;
            }
        }

        public string EntryId
        {
            get
            {
                return hfEntryId.Value;
            }
        }

        public string TransactionId
        {
            get
            {
                return hfTransactionID.Value;
            }
        }

        public string Notes
        {
            get
            {
                return txtNote.Text;
            }
        }

        public bool IsSupportNeeded
        {
            get
            {
                return cbxSupportFlag.Checked;
            }
        }


        protected void LogBookEditForm_DataBinding(object sender, System.EventArgs e)
        {
            object LogbookEntryID = DataBinder.Eval(DataItem, "LogbookEntryID");
            object LogbookTransactionID = DataBinder.Eval(DataItem, "LogbookTransactionID");
            object LogbookEntryNote = DataBinder.Eval(DataItem, "LogbookEntryNote");
            object LogbookSupportNeeded = DataBinder.Eval(DataItem, "LogbookSupportNeeded");

            btnSave.CommandName = "PerformInsert";

            if (LogbookEntryNote != DBNull.Value)
            {
                txtNote.Text = LogbookEntryNote.ToString();
            }

            if (LogbookSupportNeeded != DBNull.Value)
            {
                bool bIsSupportNeeded = false;
                Boolean.TryParse(LogbookSupportNeeded.ToString(), out bIsSupportNeeded);

                cbxSupportFlag.Checked = bIsSupportNeeded;
            }

            if (LogbookEntryID != DBNull.Value)
            {
                hfEntryId.Value = LogbookEntryID.ToString();
                btnSave.CommandName = "Update";
            }

            if (LogbookTransactionID != DBNull.Value)
            {
                hfTransactionID.Value = LogbookTransactionID.ToString();
            }
        }

        /// <summary>
        /// returns non empty if there is a validation error with the entry controls
        /// </summary>
        /// <returns></returns>
        public string GetValidationError()
        {
            if (Page.IsValid)
            {
                if (string.IsNullOrEmpty(txtNote.Text))
                {
                    return "Please enter a value for notes.";
                }
            }
            else
            {
                return "invalid";
            }


            return string.Empty;
        }

    }
}