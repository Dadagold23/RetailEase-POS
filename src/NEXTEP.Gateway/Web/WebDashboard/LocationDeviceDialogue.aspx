<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LocationDeviceDialogue.aspx.cs" Inherits="NEXTEP.Gateway.Web.WebDashboard.LocationDeviceDialogue" %>

<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<!doctype html>
<html>
<head id="headLocationDeviceDialogue" runat="server">
    <meta charset="utf-8" />
    <meta name="description" content="Dialogue for changing notes tied to this device." />
    <link href="~/Style/site2015.css?2017" rel="stylesheet" type="text/css" />
    <style type="text/css">
        /* Hide the horizontal scroll bar.*/
        body * {
            overflow-x: hidden !important;
        }
        /* Style links the same whether they have been visited or not. */
        a:link, a:visited, a:hover, a:active {
            color: blue;
            text-decoration: none;
        }
        /* When the user hovers over the link, underline it. */
        a:hover {
            text-decoration: underline;
        }
        /* Fill the window. */
        div#tabDetails, table.editorContainer  {
            width: 100%;
            height: 100%;
        }
        table.editorContainer tr td {
            vertical-align: top;
        }
        /* Put the button on the right. */
        input#btnAddNote {
            float: right;
        }
        #txtNote {
            width: 96%;
            height: 50%;
            border: 0px;
            margin: 0px;
        }
    </style>

    <script type="text/javascript">

        document.getElementById("txtNote").focus();

    // These functions are copied from RestartDialogue
    function CloseAndRebind(args) {
        GetRadWindow().BrowserWindow.refreshGrid(args);
        GetRadWindow().close();
    }
    function GetRadWindow() {
        var oWindow = null;
        if (window.radWindow) oWindow = window.radWindow; //Will work in Moz in all cases, including clasic dialog
        else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow; //IE (and Moz as well)

        return oWindow;
    }
    function btnRemove_Click(noteId) {
        // Set a hidden input for what note to remove.
        document.getElementById("NoteIdToRemove").value = noteId;

        // Simulate a click on the remove button.
        document.getElementById("Remove").click();
    }
    </script>
</head>
<body>
  <form id="frmLocationDevice" runat="server">
        <div style="display: none">
            <input type="hidden" id="NoteIdToRemove" name="NoteIdToRemove" />
            <asp:Button ID="Remove" runat="server" OnClick="btnRemove_Click" />
        </div>
        <div id="tabDetails">
            <table class="editorContainer">
                <tbody>
                    <tr>
                        <td>
                            <div id="body" class="labelText">
                                <asp:Label ID="lblStatus" runat="server" Text="Non-NEXTEP Equipment on this device"></asp:Label>
                                <asp:repeater id="rptr" runat="server">
	                                <itemtemplate>
                                        <%#"(" + Eval("LastChangedDate") + ")&nbsp;" + Eval("LastChangedUserName") + ":&nbsp;" + Eval("NoteText") %>
                                       <a href="#" class="removeLink" onclick="btnRemove_Click(<%# Eval("NoteId") %>)">[remove]</a><br />
                                    </itemtemplate>
                                </asp:repeater>
                                <asp:TextBox ID="txtNote" runat="server" TextMode="MultiLine" BorderStyle="solid" BorderWidth="1px" BorderColor="black"></asp:TextBox>
                                <asp:Button ID="btnAddNote" CssClass="normalButton" runat="server" Text="Add Note" OnClick="btnAddNote_Click"></asp:Button>
                                
                                <!-- Per creative hide the cancel button. -->
                                <!--<asp:Button ID="btnCancel" CssClass="normalButton" runat="server" Text="Cancel" OnClick="btnCancel_Click" OnClientClick="btnCancel_Click();"></asp:Button>-->
                            </div>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </form>
</body>
</html>
