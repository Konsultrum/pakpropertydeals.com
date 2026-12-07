<%@ Control Language="C#" AutoEventWireup="true" CodeFile="_login.ascx.cs" Inherits="_login" %>

  
        <asp:Panel ID="pnl_signout" runat="server" Width="100%" Visible="false">
                <asp:Label ID="lbl_msg" runat="server" ForeColor="white"></asp:Label>
                <asp:LinkButton CausesValidation="false" ID="lnk_updateaccount" runat="server" ForeColor="white"  OnClick="lnk_updateaccount_Click">Update Account</asp:LinkButton>
                <asp:LinkButton CausesValidation="false" ID="lnk_cp" runat="server" ForeColor="white"  OnClick="lnk_cp_Click">Control Panel</asp:LinkButton>
                <asp:LinkButton ID="lnk_signout" runat="server" ForeColor="white"  OnClick="lnk_signout_Click"
                    CausesValidation="False">Sign Out</asp:LinkButton></asp:Panel>
            <asp:Panel ID="pnl_login" runat="server" Width="100%">
                <asp:Label ID="lbl_error" runat="server" ForeColor="Red"></asp:Label>
              
                <asp:Label ID="lbl_login" runat="server"  ForeColor="white" >Login:</asp:Label>
                <asp:TextBox ID="txt_login" runat="server" BorderStyle="Solid" BorderWidth="1" style="width:100px"></asp:TextBox>
                <asp:Label ID="lbl_pass" runat="server"  ForeColor="white" >Password</asp:Label>
                <asp:TextBox ID="txt_pass" runat="server"  BorderStyle="Solid" BorderWidth="1"  TextMode="Password" style="width:100px"> </asp:TextBox>
                <asp:Button ID="btn_login" runat="server" Text="Login" style="width:100px" CssClass="buttono" OnClick="btn_login_Click" />
              <asp:LinkButton ID="lnk_signup" runat="server"  ForeColor="white"  OnClick="lnk_signup_Click"
                    CausesValidation="False">Register Here!</asp:LinkButton>
            </asp:Panel>