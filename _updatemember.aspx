<%@ Page Language="C#" MasterPageFile="~/new.master" AutoEventWireup="true" CodeFile="_updatemember.aspx.cs"
    Inherits="_updatemember" %>

<asp:Content ContentPlaceHolderID="ContentPlaceHolder1" ID="cp1" runat="server">
    <table align="center" cellspacing="0" cellpadding="2" style="background-color: White"
        width="100%" border="0">
        <tr>
            <td colspan="2">
                <br />
                <center>
                    <a href="admin.aspx" class="links">View My Current Listings</a> | <a href="_addproperty.aspx"
                        class="links">Add More Listings</a>
                </center>
                <h3>
                    <br />
                    &nbsp; Update Your Information</h3>
            </td>
        </tr>
        <tr>
            <td valign="top" align="right">
            </td>
            <td>
                <asp:Label ID="lbl_status" runat="server"></asp:Label><br>
                ( * ) Required Field</td>
        </tr>
        <tr>
            <td valign="top" align="right">
                First Name</td>
            <td>
                <asp:TextBox ID="txt_fname" runat="server" CssClass="textboxes"></asp:TextBox>
                <br>
                <asp:RequiredFieldValidator ID="fname" runat="server" ControlToValidate="txt_fname"
                    Display="dynamic" ErrorMessage="'First Name' must not be left blank."></asp:RequiredFieldValidator></td>
        </tr>
        <tr>
            <td valign="top" align="right">
                Last Name</td>
            <td>
                <asp:TextBox ID="txt_lname" runat="server" CssClass="textboxes"></asp:TextBox>
                <br>
                <asp:RequiredFieldValidator ID="lname" runat="server" ControlToValidate="txt_lname"
                    Display="dynamic" ErrorMessage="'Last Name' must not be left blank."></asp:RequiredFieldValidator></td>
        </tr>
        <tr>
            <td valign="top" align="right">
            </td>
            <td>
            </td>
        </tr>
        <tr>
            <td valign="top" align="right" style="height: 26px; width: 144px;">
                Login Name</td>
            <td style="height: 26px">
                <asp:TextBox ID="txt_login" runat="server" CssClass="textboxes"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="right">
            </td>
            <td>
            </td>
        </tr>
        <tr>
            <td valign="top" align="right">
                Email</td>
            <td>
                <asp:TextBox ID="txt_email" runat="server" CssClass="textboxes"></asp:TextBox>*
                <asp:RegularExpressionValidator ID="email1" runat="server" ControlToValidate="txt_email"
                    Display="Dynamic" ErrorMessage="Must use a valid email address." ValidationExpression="[\w\.-]+(\+[\w-]*)?@([\w-]+\.)+[\w-]+"></asp:RegularExpressionValidator>
                <asp:RequiredFieldValidator ID="email" runat="server" ControlToValidate="txt_email"
                    Display="dynamic" ErrorMessage="'Email' must not be left blank."></asp:RequiredFieldValidator></td>
        </tr>
        <tr>
            <td valign="top" align="right">
                Old Permanent Address</td>
            <td>
                <asp:TextBox ID="txt_address" runat="server" CssClass="textboxes" TextMode="MultiLine"></asp:TextBox><asp:RequiredFieldValidator
                    ID="address" runat="server" ControlToValidate="txt_address" Display="dynamic"
                    ErrorMessage="'Address' must not be left blank."></asp:RequiredFieldValidator></td>
        </tr>
        <tr>
            <td valign="top" align="right">
                Phones / Fax Numbers</td>
            <td>
                <asp:TextBox ID="txt_address1" runat="server" CssClass="textboxes" TextMode="MultiLine"></asp:TextBox><asp:RequiredFieldValidator
                    ID="address1" runat="server" ControlToValidate="txt_address1" Display="dynamic"
                    ErrorMessage="Give Atleast one phone number"></asp:RequiredFieldValidator></td>
        </tr>
        <tr>
            <td valign="top" align="right">
            </td>
            <td>
            </td>
        </tr>
        <tr>
            <td valign="top" align="right" height="8">
            </td>
            <td height="8">
                <asp:Button ID="btn_update" runat="server" CssClass="buttonb" Text="Update Account"
                    OnClick="btn_update_Click"></asp:Button></td>
        </tr>
    </table>
</asp:Content>
