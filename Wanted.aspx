<%@ Page Language="C#" MasterPageFile="~/new.master" AutoEventWireup="true" CodeFile="Wanted.aspx.cs" Inherits="Wanted" Title="Untitled Page" %>

<%@ Register Src="_search.ascx" TagName="_search" TagPrefix="uc1" %>

<%@ Register Src="_searchbox.ascx" TagName="_searchbox" TagPrefix="uc2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:_search ID="_search1" runat="server" />
    
    
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="ContentPlaceHolder2">
    &nbsp;
</asp:Content>

