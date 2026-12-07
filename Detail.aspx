<%@ Page Language="C#" MasterPageFile="~/new.master" AutoEventWireup="true" CodeFile="Detail.aspx.cs" Inherits="Detail" Title="Untitled Page" %>

<%@ Register Src="_search.ascx" TagName="_search" TagPrefix="uc2" %>

<%@ Register Src="_searchbox.ascx" TagName="_searchbox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:_searchbox ID="_searchbox1" runat="server" />

    
        <table cellspacing="5">
        <tr>
            <td align="left" valign="top" style="background-color:#ffffff">
<br />    
    
    <asp:Label ID="lbl_content" runat="server"></asp:Label>
                    
                
            </td>
        </tr>
    </table>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="ContentPlaceHolder2">
</asp:Content>

