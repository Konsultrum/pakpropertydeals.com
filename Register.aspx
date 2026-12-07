<%@ Page Language="C#" MasterPageFile="~/new.master" AutoEventWireup="true" CodeFile="Register.aspx.cs"
    Inherits="Register" %>

<asp:Content ContentPlaceHolderID="ContentPlaceHolder1" ID="cp1" runat="server">
       <asp:Label ID="lbl_status" runat="server" ForeColor="Red"></asp:Label>
       <asp:Panel ID="pnl_register" runat="server"> 
    <br />
    <table cellpadding="0" cellspacing="0" border="0" width="100%">
        <tr>
            <td colspan="2" class="header">
                <b>Free registration</b></td>
        </tr>
        <tr>
            <td width="15">
                &nbsp;</td>
            <td>
                Registered members have the opportunity of adding listings, contacting other site
                members and accessing their contact information.<br />
                Registration is easy and takes just a couple of minutes.</td>
        </tr>
    </table>
    <hr />
    
    <table cellpadding="0" cellspacing="0" border="0" width="100%">
        <tr>
            <td colspan="2" style="height: 20px" class="subheader">
                <b>Profile details</b></td>
        </tr>
        <tr>
            <td width="12">
                &nbsp;</td>
            <td>
                <table cellpadding="3" cellspacing="0" border="0" width="100%">
                    <tr>
                        <td width="25%">
                            Name:&nbsp;<font class="error">*</font></td>
                        <td width="30%">
                    <asp:TextBox ID="txt_fname" runat="server" CssClass="textboxes"></asp:TextBox></td>
                        <td align="left" width="45%">
                            &nbsp;<asp:RequiredFieldValidator ID="fname" runat="server" ErrorMessage="'First Name' must not be left blank."
                        Display="dynamic" ControlToValidate="txt_fname"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr>
                        <td>
                            Last name:&nbsp;<font class="error">*</font></td>
                        <td>
                    <asp:TextBox ID="txt_lname" runat="server" CssClass="textboxes"></asp:TextBox></td>
                        <td align="left">
                            &nbsp;<asp:RequiredFieldValidator ID="lname" runat="server" ErrorMessage="'Last Name' must not be left blank."
                        Display="dynamic" ControlToValidate="txt_lname"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr>
                        <td>
                            E-mail:&nbsp;<font class="error">*</font></td>
                        <td>
                    <asp:TextBox ID="txt_email" runat="server" CssClass="textboxes"></asp:TextBox></td>
                        <td align="left" class="hint" rowspan="1">
                            <asp:RegularExpressionValidator
                            ID="email1" runat="server" ErrorMessage="Must use a valid email address." Display="Dynamic"
                            ControlToValidate="txt_email" ValidationExpression="[\w\.-]+(\+[\w-]*)?@([\w-]+\.)+[\w-]+"></asp:RegularExpressionValidator>
                    <asp:RequiredFieldValidator ID="email" runat="server" ErrorMessage="'Email' must not be left blank."
                        Display="dynamic" ControlToValidate="txt_email"></asp:RequiredFieldValidator>Email will be used for sending you system notifications and alerts only. E-mail
                            address won't be visible for site members.</td>
                    </tr>
                    <tr>
                        <td>
                            Phone:</td>
                        <td>
                    <asp:TextBox ID="txt_address1" runat="server" TextMode="MultiLine"></asp:TextBox></td>
                        <td align="left">
                            &nbsp;<asp:RequiredFieldValidator ID="address1" runat="server" ErrorMessage="'Shippment Address' must not be left blank."
                        Display="dynamic" ControlToValidate="txt_address1"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr>
                        <td>
                    Login Name: <font class="error">*</font></td>
                        <td>
                    <asp:TextBox ID="txt_login" runat="server" CssClass="textboxes"></asp:TextBox></td>
                        <td align="left" class="hint" rowspan="1">
                    <asp:RequiredFieldValidator ID="login" runat="server" ErrorMessage="'Login Name' must not be left blank."
                        Display="dynamic" ControlToValidate="txt_login"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr>
                        <td>
                            Password:&nbsp;<font class="error">*</font></td>
                        <td>
                    <asp:TextBox ID="txt_password" runat="server" CssClass="textboxes" TextMode="Password"></asp:TextBox></td>
                        <td align="left" class="hint" rowspan="2">
                            Ensures secure access to your profile. Should contain 4-10 letters and/or numbers.<asp:RequiredFieldValidator ID="password" runat="server" ErrorMessage="'Password' must not be left blank."
                        Display="dynamic" ControlToValidate="txt_password"></asp:RequiredFieldValidator>
                    <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txt_password"
                        ControlToValidate="txt_cpassword" ErrorMessage="Password and Confirmed Password Dont Match"></asp:CompareValidator>
                    <asp:RequiredFieldValidator ID="cpassword" runat="server" ErrorMessage="'Confirm Password' must not be left blank."
                        Display="dynamic" ControlToValidate="txt_cpassword"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr>
                        <td>
                            Confirm password:&nbsp;<font class="error">*</font></td>
                        <td>
                    <asp:TextBox ID="txt_cpassword" runat="server" CssClass="textboxes" TextMode="Password"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td valign="top" style="padding-top: 6px;">
                            <b>I register as</b>:&nbsp;<font class="error">*</font></td>
                        <td colspan="2">
                            <table cellpadding="0" cellspacing="0" border="0" width="100%" class="reg_user_type">
                                <tr>
                                    <td colspan=2>
                                        <input type="radio" name="user_type" value="1" onclick="DivVision(this.value); DialogShow(this.value); CompanyShow(this.value); " /></td>
                                  
                                        Private person&nbsp;&nbsp;<span id="user_type_err" class="error" style="display: none;">&nbsp;*</span></td>
                                </tr>
                                <tr>
                                    <td colspan=2>
                                        <input type="radio" name="user_type" value="2" onclick="" /></td>
                                      <lable for="user_type" >Real Estate agency</lable> </td>
                                </tr>
                                <tr id="company_block" style="display: none;">
                                    <td colspan="2" style="padding-top: 5px; padding-bottom: 5px;">
                    <asp:TextBox ID="txt_address" runat="server" CssClass="textboxes" TextMode="MultiLine"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="address" runat="server" ErrorMessage="'Parmanent Address' must not be left blank."
                        Display="dynamic" ControlToValidate="txt_address"></asp:RequiredFieldValidator></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td width="12">
                &nbsp;</td>
            <td>
                <table cellpadding="0" cellspacing="0" border="0" style="padding-top: 0px; margin-left: 3px;
                    margin-top: 0px;">
                    <tr>
                        <td valign="top" style="padding-right: 2px;">
                            <input type="checkbox" value="1" name="show_info" id="show_info" /></td>
                        <td>
                            Show my contact info to other members</td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td width="12">
                &nbsp;</td>
            <td>
                <table cellpadding="0" cellspacing="3" border="0">
                    <tr>
                        <td valign="top">
                            <input type="checkbox" value="1" name="agree" id="agree" /></td>
                        <td>
                            I have read and agree to <a href="#"
                                target="_blank">Terms & Conditions</a>. I am at least 18 years old.</td>
                    </tr>
                </table>
            </td>
        </tr>
       
        <tr>
            <td colspan="2">
                &nbsp;</td>
        </tr>
        <tr>
            <td colspan="2" style="padding-left: 17px">
                &nbsp;<asp:Button ID="btn_signup" runat="server" CssClass="buttonb" Text="Register" OnClick="btn_signup_Click">
                    </asp:Button>
       </td>
        </tr>
    </table>
    <center>
        &nbsp;</center>

    </asp:Panel>
</asp:Content>
