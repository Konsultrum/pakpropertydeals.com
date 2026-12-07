<%@ Page Language="C#" MasterPageFile="~/new.master" AutoEventWireup="true" CodeFile="_updateproperty.aspx.cs"
    Inherits="_updateproperty" %>

<asp:Content ContentPlaceHolderID="ContentPlaceHolder1" ID="cp1" runat="server">
    <div align="center">
        <br />
        
                <center>
                    <a href="admin.aspx" class="links">View My Current Listings</a> | <a href="_addproperty.aspx"
                        class="links">Add More Listings</a>
                </center>
        
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <table border="0" align="center" cellpadding="2" cellspacing="0" style="background-color:White; width:100%">
                    <tr valign="baseline">
                        <td colspan="2" align="left" nowrap="nowrap" >
                          <h3>Update Property</h3>  
                        </td>
                    </tr>
                    <tr valign="baseline">
                        <td align="right" valign="top" nowrap="nowrap">
                            &nbsp;Reference #</td>
                        <td align="left">
                            &nbsp;<asp:Label ID="lbl_ref" runat="server" Text="Label"></asp:Label></td>
                    </tr>
                    <tr valign="baseline">
                        <td align="right" valign="top" nowrap="nowrap">
                            City/Location:</td>
                        <td align="left">
                            <asp:DropDownList ID="dp_city" runat="server" AutoPostBack="True" CssClass="selectstyle"
                                OnSelectedIndexChanged="dp_city_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:DropDownList ID="dp_location" runat="server" CssClass="selectstyle">
                            </asp:DropDownList></td>
                    </tr>
                    <tr valign="baseline">
                        <td align="right" valign="top" nowrap="nowrap">
                            Property Status:</td>
                        <td align="left">
                            <asp:DropDownList ID="dp_status" runat="server" CssClass="selectstyle">
                            </asp:DropDownList>Property Type:
                            <asp:DropDownList ID="dp_type" runat="server" CssClass="selectstyle">
                            </asp:DropDownList></td>
                    </tr>
                    <tr valign="baseline">
                        <td width="157" align="right" valign="top" nowrap="nowrap">
                            Property Title
                        </td>
                        <td width="353" align="left">
                            <asp:TextBox ID="txt_atitle" runat="server" CssClass="textboxes"></asp:TextBox></td>
                    </tr>
                    <tr valign="baseline">
                        <td nowrap="nowrap" align="right" valign="top">
                            Details:</td>
                        <td align="left">
                            <asp:TextBox ID="txt_adetail" runat="server" CssClass="textboxes"></asp:TextBox></td>
                    </tr>
                    <tr valign="baseline">
                        <td align="right" valign="top" nowrap="nowrap">
                            # of Rooms:
                        </td>
                        <td align="left">
                            <asp:DropDownList ID="dp_rooms" runat="server" CssClass="selectstyle">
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
                            <asp:DropDownList ID="dp_baths" runat="server" CssClass="selectstyle">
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
                        <td align="left">
                            <asp:TextBox ID="txt_aarea" runat="server" CssClass="textboxes"></asp:TextBox>
                            <asp:DropDownList ID="dp_areaunit" runat="server" CssClass="selectstyle">
                                <asp:ListItem Value="Sqft">Square Feet</asp:ListItem>
                                <asp:ListItem Value="Kanal">Kanal</asp:ListItem>
                                <asp:ListItem Value="Marla">Marla</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr valign="baseline">
                        <td align="right" valign="top" nowrap="nowrap">
                            Price:</td>
                        <td align="left">
                            <asp:TextBox ID="txt_aprice" runat="server" CssClass="textboxes"></asp:TextBox></td>
                    </tr>
                    <tr valign="baseline">
                        <td align="right" valign="top" nowrap="nowrap">
                            Date Added:
                        </td>
                        <td align="left">
                            &nbsp;<asp:Calendar ID="cal_adateadded" runat="server" BackColor="White" BorderColor="White"
                                BorderWidth="1px" Font-Names="Verdana" Font-Size="9pt" ForeColor="Black" Height="190px"
                                NextPrevFormat="FullMonth" Width="350px">
                                <SelectedDayStyle BackColor="#333399" ForeColor="White" />
                                <TodayDayStyle BackColor="#CCCCCC" />
                                <OtherMonthDayStyle ForeColor="#999999" />
                                <NextPrevStyle Font-Bold="True" Font-Size="8pt" ForeColor="#333333" VerticalAlign="Bottom" />
                                <DayHeaderStyle Font-Bold="True" Font-Size="8pt" />
                                <TitleStyle BackColor="White" BorderColor="Black" BorderWidth="4px" Font-Bold="True"
                                    Font-Size="12pt" ForeColor="#333399" />
                            </asp:Calendar>
                        </td>
                    </tr>
                    <tr valign="baseline">
                        <td align="left" valign="top" nowrap="nowrap">
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;</td>
                    </tr>
                    <tr valign="baseline">
                        <td align="left" valign="top" nowrap="nowrap" bgcolor="#E5ECF4" class="darkheading12px">
                            Contact Information
                        </td>
                        <td bgcolor="#E5ECF4" align="left">
                            &nbsp;</td>
                    </tr>
                    <tr valign="baseline">
                        <td align="right" valign="top" nowrap="nowrap">
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;</td>
                    </tr>
                    <tr valign="baseline">
                        <td align="right" valign="top" nowrap="nowrap">
                            Contact Name:
                        </td>
                        <td align="left">
                            <asp:TextBox ID="txt_aname" runat="server" CssClass="textboxes"></asp:TextBox></td>
                    </tr>
                    <tr valign="baseline">
                        <td align="right" valign="top" nowrap="nowrap">
                            Contact Phone:
                        </td>
                        <td align="left">
                            <asp:TextBox ID="txt_aphone" runat="server" CssClass="textboxes"></asp:TextBox></td>
                    </tr>
                    <tr valign="baseline">
                        <td align="right" valign="top" nowrap="nowrap">
                            Contact Email:
                        </td>
                        <td align="left">
                            <asp:TextBox ID="txt_aemail" runat="server" CssClass="textboxes"></asp:TextBox></td>
                    </tr>
                    <tr valign="baseline">
                        <td align="right" valign="top" nowrap="nowrap">
                            Contact Fax:
                        </td>
                        <td align="left">
                            <asp:TextBox ID="txt_afax" runat="server" CssClass="textboxes"></asp:TextBox></td>
                    </tr>
                    <tr valign="baseline">
                        <td align="right" valign="top" nowrap="nowrap">
                            Contact Mobile:
                        </td>
                        <td align="left">
                            <asp:TextBox ID="txt_amobile" runat="server" CssClass="textboxes"></asp:TextBox></td>
                    </tr>
                    <tr valign="baseline">
                        <td align="right" valign="top" nowrap="nowrap">
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;<asp:Label ID="lbl_msg" runat="server"></asp:Label></td>
                    </tr>
                    <tr valign="baseline">
                        <td align="right" valign="top" nowrap="nowrap">
                            &nbsp;</td>
                        <td align="left">
                            <asp:Button ID="btn_updateproperty" runat="server" Text="Update Property" CssClass="buttonb"
                                OnClick="btn_updateproperty_Click" /></td>
                    </tr>
                    <tr valign="baseline">
                        <td align="right" valign="top" nowrap="nowrap">
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;</td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
