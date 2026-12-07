<%@ Page Language="C#" MasterPageFile="~/new.master" AutoEventWireup="true" CodeFile="Agent.aspx.cs" Inherits="Agent" Title="Untitled Page" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<center><br /><br /><br /><br />

<h1>
    <asp:DataList ID="dl_agents" runat="server" RepeatColumns="4" Width="100%">
    <ItemTemplate >
    <table>
    <tr><td></td></tr>
    <tr><td></td></tr>
    </table>
    
    </ItemTemplate>
    </asp:DataList>
</h1>
<br /><br /><br /><br /></center>
</asp:Content>

