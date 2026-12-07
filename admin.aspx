<%@ Page Language="C#" MasterPageFile="~/new.master" AutoEventWireup="true" CodeFile="admin.aspx.cs" Inherits="admin" %>

<%@ Register Src="_searchadmin.ascx" TagName="_searchadmin" TagPrefix="uc3" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
   
    <table width="98%" align="center"  style="background-color:#ffffff">
        <tr>
            <td align="center" valign="top">
             <br />
   
    <a href="admin.aspx"  class="links" >View My Current Listings</a> | <a href="_addproperty.aspx" class="links" >Add More Listings</a>
    
            </td>
        </tr>
        <tr>
        <td>
        
        
            <uc3:_searchadmin ID="_searchadmin1" runat="server" />
        </td>
        </tr>
    </table>
    
    
    </asp:Content>

