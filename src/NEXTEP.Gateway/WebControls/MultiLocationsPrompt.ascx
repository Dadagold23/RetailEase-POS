<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MultiLocationsPrompt.ascx.cs" Inherits="NEXTEP.Gateway.WebControls.MultiLocationsPrompt" %>

 <table style="width: 400px; height: 200px; vertical-align:top" >
    <tr>
        <td style="text-align:left; vertical-align:top" >
            <asp:Label ID="lblAvailableLocations" runat="server" Text="Available Locations" CssClass="labelText"></asp:Label>
            <br />
            <asp:ListBox ID="lbAvailableLocations" runat="server" Width="180px" Height="200px" SelectionMode="Multiple" CssClass="dataText"></asp:ListBox>
        </td>
        <td>
            <asp:Button id="btnAddAll" CausesValidation="false" runat="server" Text=">>" 
                BorderStyle="Solid" BorderWidth="1px"  Font-Size="8pt" 
                ForeColor="#284775" BackColor="#FFFBFF" BorderColor="#CCCCCC" Width="50px" OnClick="btnAddAll_Click" />
            <br />
            <asp:Button ID="btnAdd" CausesValidation="false" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC"
                BorderStyle="Solid" BorderWidth="1px"  Font-Size="8pt"
                ForeColor="#284775" Text=">" Width="50px" OnClick="btnAdd_Click" />
            <br />
            <asp:Button ID="btnRemove" CausesValidation="false" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC" BorderStyle="Solid"
                BorderWidth="1px"  Font-Size="8pt" ForeColor="#284775"
                Text="<" Width="50px" OnClick="btnRemove_Click" />
            <br />
            <asp:Button ID="btnRemoveAll" CausesValidation="false" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC"
                BorderStyle="Solid" BorderWidth="1px"  Font-Size="8pt"
                ForeColor="#284775" OnClick="btnRemoveAll_Click" Text="<<" Width="50px" />
        </td>
        <td style="text-align:left; vertical-align:top" >
            <asp:Label ID="lblSelectedLocations" runat="server" CssClass="labelText" Text="Selected Locations"></asp:Label>
            <br />
            <asp:ListBox ID="lbSelectedLocations" runat="server" Width="180px" Height="200px" SelectionMode="Multiple" CssClass="dataText"></asp:ListBox>
        </td>
    </tr>
</table>