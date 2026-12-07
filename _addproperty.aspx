<%@ Page Language="C#" MasterPageFile="~/new.master" AutoEventWireup="true" CodeFile="_addproperty.aspx.cs" Inherits="_addproperty" Title="Untitled Page" %>

<%@ Register Src="_addproperty.ascx" TagName="_addproperty" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">



 <table width="98%" align="center"  style="background-color:#ffffff">
        <tr>
            <td align="center" valign="top">
             <br />
   
    <a href="admin.aspx"  class="links" >View My Current Listings</a> | <a href="_addproperty.aspx" class="links" >Add More Listings</a>
    
            </td>
        </tr>
        <tr>
        <td>


    <uc1:_addproperty ID="_addproperty1" runat="server" />
        
        </td>
        </tr>
    </table>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" Runat="Server">
</asp:Content>

