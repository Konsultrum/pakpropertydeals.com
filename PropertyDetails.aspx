<%@ Page Language="C#" MasterPageFile="~/new.master" AutoEventWireup="true" CodeFile="PropertyDetails.aspx.cs"
    Inherits="PropertyDetails" %>

<%@ Register Src="_search.ascx" TagName="_search" TagPrefix="uc2" %>
<%@ Register Src="_searchbox.ascx" TagName="_searchbox" TagPrefix="uc1" %>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
    <uc1:_searchbox ID="_searchbox1" runat="server" />
    <br />
    <br />
    <table cellspacing="10" width="100%">
        <tr>
            <td align="left" colspan="2">
                <table width="100%">
                    <tr>
                        <td align="left">
                            <asp:Label ID="lbl_location" runat="server" Text="Label"
                                Font-Size="Large"></asp:Label></td>
                        <td align="left" rowspan="4">
                            <table width="100%">
                                <tr>
                                    <td>
                                        <asp:Label ID="lbl_cname" runat="server" Text="Label" CssClass="darkheading12px"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lbl_cdetail" runat="server" Text="Label"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lbl_cemail" runat="server" CssClass="links"></asp:Label></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td align="left">
                            <asp:Label ID="lbl_title" runat="server" Text="Label"></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="left">
                            <asp:Label ID="lbl_detail" runat="server" Text="Label"></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="left">
                            <asp:Label ID="lbl_feature" runat="server" Text="Label"></asp:Label></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="2" align="center">
                <table width="600">
                    <tr>
                        <td>
                            <asp:ImageButton ID="ImageButton1" runat="server" Width="100px" OnClick="ImageButton1_Click">
                            </asp:ImageButton></td>
                        <td>
                            <asp:ImageButton ID="ImageButton2" runat="server" Width="100px" OnClick="ImageButton2_Click">
                            </asp:ImageButton></td>
                        <td>
                            <asp:ImageButton ID="ImageButton3" runat="server" Width="100px" OnClick="ImageButton3_Click">
                            </asp:ImageButton></td>
                        <td>
                            <asp:ImageButton ID="ImageButton4" runat="server" Width="100px" OnClick="ImageButton4_Click">
                            </asp:ImageButton></td>
                        <td>
                            <asp:ImageButton ID="ImageButton5" runat="server" Width="100px" OnClick="ImageButton5_Click">
                            </asp:ImageButton></td>
                        <td>
                            <asp:ImageButton ID="ImageButton6" runat="server" Width="100px" OnClick="ImageButton6_Click">
                            </asp:ImageButton></td>
                    </tr>
                </table>
                <asp:Image ID="img_main" runat="server"></asp:Image>
            </td>
        </tr>
        <tr>
            <td>
            </td>
            <td>
            </td>
        </tr>
        <tr>
            <td>
            </td>
            <td>
            </td>
        </tr>
    </table>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="ContentPlaceHolder2">
    &nbsp;
</asp:Content>
