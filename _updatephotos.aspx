<%@ Page Language="C#" MasterPageFile="~/new.master" AutoEventWireup="true" CodeFile="_updatephotos.aspx.cs"
    Inherits="_updatephotos" %>

<asp:Content ContentPlaceHolderID="ContentPlaceHolder1" ID="cp1" runat="server">
<br />
                <center>
                    <a href="admin.aspx" class="links">View My Current Listings</a> | <a href="_addproperty.aspx"
                        class="links">Add More Listings</a>
                </center>
    <table width="100%" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
        background-color: #ffffff">
        <tr>
            <td>
                <br>
                <table width="300" border="0" cellspacing="0" cellpadding="0" align="center" bgcolor="#FFFFFF">
                    <tr>
                        <td align="center" valign="bottom">
                            <asp:Label ID="Label1" runat="server"></asp:Label><br />
                            <asp:Image ID="Image1" runat="server" Height="150px" /></td>
                        <td align="center" valign="bottom">
                            <asp:Label ID="Label2" runat="server"></asp:Label><br />
                            <asp:Image ID="Image2" runat="server" Height="150px" /></td>
                    </tr>
                    <tr>
                        <td>
                            <input name="p_image" type="file" class="textboxes" id="p_image" runat="server" /></td>
                        <td>
                            <input name="p_image1" type="file" class="textboxes" id="p_image1" runat="server" /></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table width="300" border="0" cellspacing="0" cellpadding="0" align="center" bgcolor="#FFFFFF">
                    <tr>
                        <td align="center" valign="bottom">
                            <asp:Label ID="Label3" runat="server"></asp:Label><br />
                            <asp:Image ID="Image3" runat="server" Height="150px" /></td>
                        <td align="center" valign="bottom">
                            <asp:Label ID="Label4" runat="server"></asp:Label><br />
                            <asp:Image ID="Image4" runat="server" Height="150px" /></td>
                    </tr>
                    <tr>
                        <td>
                            <input name="p_image2" type="file" class="textboxes" id="p_image2" runat="server"></td>
                        <td>
                            <input name="p_image3" type="file" class="textboxes" id="p_image3" runat="server"></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table width="300" border="0" cellspacing="0" cellpadding="0" align="center" bgcolor="#FFFFFF">
                    <tr>
                        <td align="center" valign="bottom">
                            <asp:Label ID="Label5" runat="server"></asp:Label><br />
                            <asp:Image ID="Image5" runat="server" Height="150px" /></td>
                        <td align="center" valign="bottom">
                            <asp:Label ID="Label6" runat="server"></asp:Label><br />
                            <asp:Image ID="Image6" runat="server" Height="150px" /></td>
                    </tr>
                    <tr>
                        <td>
                            <input name="p_image4" type="file" class="textboxes" id="p_image4" runat="server"></td>
                        <td>
                            <input name="p_image5" type="file" class="textboxes" id="p_image5" runat="server"></td>
                    </tr>
                </table>
            </td>
            <tr>
                <td align="center" valign="middle">
                    <asp:Button ID="btn_upload" runat="server" Text="Upload Photos" OnClick="btn_upload_Click" /><br>
                    &nbsp; &nbsp;&nbsp;&nbsp;
                    <br>
                    <br>
                </td>
            </tr>
    </table>
</asp:Content>
