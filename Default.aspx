<%@ Page Language="C#" MasterPageFile="~/new.master" AutoEventWireup="true"
    CodeFile="Default.aspx.cs" Inherits="_Default" Title="Sell Buy Rent Homes & Properties In Pakistan Real Estate - Pak Property Deals . com" %>


<%@ Register Src="_searchbox.ascx" TagName="_searchbox" TagPrefix="uc1" %>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
        <uc1:_searchbox ID="_searchbox1" runat="server" />
        
    <table cellspacing="5">
        <tr>
            <td align="left" valign="top" style="background-color:#ffffff"><br />
    <asp:Label ID="lbl_content" runat="server"></asp:Label>
                
                
            </td>
        </tr>
    </table>

</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="ContentPlaceHolder2">
    &nbsp;
</asp:Content>
<asp:Content ID="Content3" runat="server" ContentPlaceHolderID="ContentPlaceHolder3">
</asp:Content>
