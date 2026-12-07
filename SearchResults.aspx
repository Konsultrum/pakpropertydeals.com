<%@ Page Language="C#" MasterPageFile="~/new.master" AutoEventWireup="true"
    CodeFile="SearchResults.aspx.cs" Inherits="SearchResults" Title="Search Results :: Pak Property Deals . Com" %>
<%@ Register Src="_search.ascx" TagName="_search" TagPrefix="uc1" %>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
    &nbsp;<uc1:_search ID="_search1" runat="server" />

</asp:Content>

<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="ContentPlaceHolder2">
</asp:Content>
