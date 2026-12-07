<%@ Control Language="C#" AutoEventWireup="true" CodeFile="_addproperty.ascx.cs"
    Inherits="_addproperty" %>
<table border="0" align="center" cellpadding="2" cellspacing="0" style="background-color: white">
    <tr valign="baseline">
        <td colspan="2" align="left" nowrap="nowrap">
            <br />
            <b>&nbsp; &nbsp; &nbsp; <h3>Add Property</h3></b><br />
        </td>
    </tr>
    <tr valign="baseline">
        <td align="right" valign="top" nowrap="nowrap">
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr valign="baseline">
        <td align="right" valign="top" nowrap="nowrap">
            City/Location:</td>
        <td>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <asp:DropDownList CssClass="selectstyle" ID="dp_city" runat="server" AutoPostBack="True"
                        OnSelectedIndexChanged="dp_city_SelectedIndexChanged" Width="200px">
                    </asp:DropDownList>
                    <asp:DropDownList ID="dp_location" runat="server" CssClass="selectstyle" Width="200px">
                    </asp:DropDownList>
                </ContentTemplate>
            </asp:UpdatePanel>
            <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
                <ProgressTemplate>
                    Please Wait...
                </ProgressTemplate>
            </asp:UpdateProgress>
        </td>
    </tr>
    <tr valign="baseline">
        <td align="right" valign="top" nowrap="nowrap">
            Property Status:</td>
        <td>
            <asp:DropDownList ID="dp_status" runat="server" CssClass="selectstyle">
            </asp:DropDownList>Property Type:
            <asp:DropDownList ID="dp_type" runat="server" CssClass="selectstyle">
            </asp:DropDownList></td>
    </tr>
    <tr valign="baseline">
        <td width="157" align="right" valign="top" nowrap="nowrap">
            Property Title
        </td>
        <td width="353">
            <asp:TextBox ID="txt_atitle" runat="server" CssClass="textboxes" MaxLength="950"
                EnableViewState="False"></asp:TextBox>*<asp:RequiredFieldValidator ID="RequiredFieldValidator1"
                    runat="server" ControlToValidate="txt_atitle" ErrorMessage="Title Required"></asp:RequiredFieldValidator></td>
    </tr>
    <tr valign="baseline">
        <td nowrap="nowrap" align="right" valign="top">
            Details:</td>
        <td>
            <asp:TextBox ID="txt_adetail" runat="server" TextMode="MultiLine" EnableViewState="False"></asp:TextBox>*<asp:RequiredFieldValidator
                ID="RequiredFieldValidator2" runat="server" ControlToValidate="txt_adetail" ErrorMessage="Detail Required"></asp:RequiredFieldValidator></td>
    </tr>
    <tr valign="baseline">
        <td align="right" valign="top" nowrap="nowrap">
            # of Rooms:
        </td>
        <td>
            <asp:DropDownList ID="dp_rooms" runat="server" CssClass="selectstyle" EnableViewState="False">
                <asp:ListItem Value="0">0</asp:ListItem>
                <asp:ListItem Value="1">1</asp:ListItem>
                <asp:ListItem Value="2">2</asp:ListItem>
                <asp:ListItem Value="3">3</asp:ListItem>
                <asp:ListItem Value="4">4</asp:ListItem>
                <asp:ListItem Value="5">5</asp:ListItem>
                <asp:ListItem Value="6">6</asp:ListItem>
                <asp:ListItem Value="7">7</asp:ListItem>
                <asp:ListItem Value="8">8</asp:ListItem>
                <asp:ListItem Value="9">9</asp:ListItem>
                <asp:ListItem Value="10">10</asp:ListItem>
                <asp:ListItem Value="11">11</asp:ListItem>
                <asp:ListItem Value="12">12</asp:ListItem>
                <asp:ListItem Value="13">13</asp:ListItem>
                <asp:ListItem Value="14">14</asp:ListItem>
                <asp:ListItem Value="15">15</asp:ListItem>
                <asp:ListItem Value="16">16</asp:ListItem>
                <asp:ListItem Value="17">17</asp:ListItem>
                <asp:ListItem Value="18">18</asp:ListItem>
                <asp:ListItem Value="19">19</asp:ListItem>
                <asp:ListItem Value="20">20</asp:ListItem>
                <asp:ListItem Value="21">21</asp:ListItem>
                <asp:ListItem Value="22">22</asp:ListItem>
                <asp:ListItem Value="23">23</asp:ListItem>
                <asp:ListItem Value="24">24</asp:ListItem>
                <asp:ListItem Value="25">25</asp:ListItem>
                <asp:ListItem Value="26">26</asp:ListItem>
                <asp:ListItem Value="27">27</asp:ListItem>
                <asp:ListItem Value="28">28</asp:ListItem>
            </asp:DropDownList>
            # of Baths:
            <asp:DropDownList ID="dp_baths" runat="server" CssClass="selectstyle" EnableViewState="False">
                <asp:ListItem Value="0">0</asp:ListItem>
                <asp:ListItem Value="1">1</asp:ListItem>
                <asp:ListItem Value="2">2</asp:ListItem>
                <asp:ListItem Value="3">3</asp:ListItem>
                <asp:ListItem Value="4">4</asp:ListItem>
                <asp:ListItem Value="5">5</asp:ListItem>
                <asp:ListItem Value="6">6</asp:ListItem>
                <asp:ListItem Value="7">7</asp:ListItem>
                <asp:ListItem Value="8">8</asp:ListItem>
                <asp:ListItem Value="9">9</asp:ListItem>
                <asp:ListItem Value="10">10</asp:ListItem>
                <asp:ListItem Value="11">11</asp:ListItem>
                <asp:ListItem Value="12">12</asp:ListItem>
                <asp:ListItem Value="13">13</asp:ListItem>
                <asp:ListItem Value="14">14</asp:ListItem>
                <asp:ListItem Value="15">15</asp:ListItem>
                <asp:ListItem Value="16">16</asp:ListItem>
                <asp:ListItem Value="17">17</asp:ListItem>
                <asp:ListItem Value="18">18</asp:ListItem>
                <asp:ListItem Value="19">19</asp:ListItem>
                <asp:ListItem Value="20">20</asp:ListItem>
                <asp:ListItem Value="21">21</asp:ListItem>
                <asp:ListItem Value="22">22</asp:ListItem>
                <asp:ListItem Value="23">23</asp:ListItem>
                <asp:ListItem Value="24">24</asp:ListItem>
                <asp:ListItem Value="25">25</asp:ListItem>
                <asp:ListItem Value="26">26</asp:ListItem>
                <asp:ListItem Value="27">27</asp:ListItem>
                <asp:ListItem Value="28">28</asp:ListItem>
            </asp:DropDownList>
        </td>
    </tr>
    <tr valign="baseline">
        <td align="right" valign="top" nowrap="nowrap">
            Area::</td>
        <td>
            <asp:TextBox ID="txt_aarea" runat="server" CssClass="textboxes" EnableViewState="False"></asp:TextBox>
            <asp:DropDownList ID="dp_areaunit" runat="server" CssClass="selectstyle" EnableViewState="False">
                <asp:ListItem Value="Sqft">Square Feet</asp:ListItem>
                <asp:ListItem Value="Kanal">Kanal</asp:ListItem>
                <asp:ListItem Value="Marla">Marla</asp:ListItem>
            </asp:DropDownList>
            *<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txt_aarea"
                ErrorMessage="Area Required"></asp:RequiredFieldValidator>
            <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="txt_aarea"
                ErrorMessage="Only Numbers Accepted (Enter 0 for unknown)" MaximumValue="9999999999999999999999999"
                MinimumValue="0"></asp:RangeValidator></td>
    </tr>
    <tr valign="baseline">
        <td align="right" valign="top" nowrap="nowrap">
            Price:</td>
        <td>
            <asp:TextBox ID="txt_aprice" runat="server" CssClass="textboxes" EnableViewState="False"></asp:TextBox>*<asp:RequiredFieldValidator
                ID="RequiredFieldValidator4" runat="server" ControlToValidate="txt_aprice" ErrorMessage="Price Reqired"></asp:RequiredFieldValidator>
            <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="txt_aprice"
                ErrorMessage="Only Numbers Accepted (Enter 0 For Negotiatable)" MaximumValue="9999999999999999999999999999"
                MinimumValue="0"></asp:RangeValidator></td>
    </tr>
    <tr valign="baseline">
        <td align="left" valign="top" nowrap="nowrap">
            &nbsp;</td>
        <td>
            &nbsp;<asp:CheckBox ID="chk_hot" runat="server" ForeColor="Red" Text="Make it Hot" /></td>
    </tr>
    <tr valign="baseline">
        <td colspan="2">
            <b>&nbsp; &nbsp; &nbsp; Contact Information</b></td>
    </tr>
    <tr valign="baseline">
        <td align="right" valign="top" nowrap="nowrap">
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr valign="baseline">
        <td align="right" valign="top" nowrap="nowrap">
            Contact Name:
        </td>
        <td>
            <asp:TextBox ID="txt_aname" runat="server" CssClass="textboxes" EnableViewState="False"></asp:TextBox>*<asp:RequiredFieldValidator
                ID="RequiredFieldValidator5" runat="server" ControlToValidate="txt_aname" ErrorMessage="Contact Name Reqired"></asp:RequiredFieldValidator></td>
    </tr>
    <tr valign="baseline">
        <td align="right" valign="top" nowrap="nowrap">
            Contact Phone:
        </td>
        <td>
            <asp:TextBox ID="txt_aphone" runat="server" CssClass="textboxes" EnableViewState="False"></asp:TextBox>*<asp:RequiredFieldValidator
                ID="RequiredFieldValidator6" runat="server" ControlToValidate="txt_aphone" ErrorMessage="Contact Phone Required"></asp:RequiredFieldValidator></td>
    </tr>
    <tr valign="baseline">
        <td align="right" valign="top" nowrap="nowrap">
            Contact Email:
        </td>
        <td>
            <asp:TextBox ID="txt_aemail" runat="server" CssClass="textboxes" EnableViewState="False"></asp:TextBox>*<asp:RequiredFieldValidator
                ID="RequiredFieldValidator7" runat="server" ControlToValidate="txt_aemail" ErrorMessage="Email Required"></asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_aemail"
                ErrorMessage="Enter a Valid Email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator></td>
    </tr>
    <tr valign="baseline">
        <td align="right" valign="top" nowrap="nowrap">
            Contact Fax:
        </td>
        <td>
            <asp:TextBox ID="txt_afax" runat="server" CssClass="textboxes" EnableViewState="False"></asp:TextBox></td>
    </tr>
    <tr valign="baseline">
        <td align="right" valign="top" nowrap="nowrap">
            Contact Mobile:
        </td>
        <td>
            <asp:TextBox ID="txt_amobile" runat="server" CssClass="textboxes" EnableViewState="False"></asp:TextBox></td>
    </tr>
    <tr valign="baseline">
        <td align="right" valign="top" nowrap="nowrap">
            &nbsp;</td>
        <td>
            &nbsp;<asp:Label ID="lbl_msg" runat="server" EnableViewState="False"></asp:Label></td>
    </tr>
    <tr valign="baseline">
        <td align="right" valign="top" nowrap="nowrap">
            &nbsp;</td>
        <td>
            <asp:Button ID="btn_aaddproperty" runat="server" Text="Add Property" OnClick="btn_aaddproperty_Click"
                CssClass="buttono" EnableViewState="False" />
            <asp:Label ID="lbl_adcount" runat="server" EnableViewState="False"></asp:Label></td>
    </tr>
    <tr valign="baseline">
        <td align="right" valign="top" nowrap="nowrap">
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
</table>
