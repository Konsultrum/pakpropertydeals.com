<%@ Control Language="C#" AutoEventWireup="true" CodeFile="_search.ascx.cs" Inherits="_search" %>
<%@ Register Assembly="ComponentArt.Web.UI" Namespace="ComponentArt.Web.UI" TagPrefix="ComponentArt" %>
<table style="width: 100%">
    <tr>
        <td style="background-color: #f1f1f1; padding: 4px; height: 5px" align="right" valign="middle">
        </td>
    </tr>
    <tr>
        <td style="background-color: #0D66B2; background: url(images/searhbg1.jpg) repeat-x;
            height: 98px;" align="left" valign="middle">
            <img alt="Search" src="images/searhbg.jpg" />
        </td>
    </tr>
    <tr>
        <td style="border-color: #0D66B2; border: solid 1px; background: url(images/searchbg.png) repeat-x;
            background-color: #ffffff; background-position: bottom; padding: 4px;" align="left"
            valign="top">
            <br />
            <asp:Label ID="lbl_stitle" runat="server" Text="" Font-Size="Larger"></asp:Label>
            <br />
            <table align="center" cellspacing="3">
                <tr>
                    <td align="left" rowspan="4" style="line-height: 22px">
                        <strong>Status<br />
                        </strong>
                        <asp:DropDownList ID="cmb_status" runat="server" CssClass="selectstyle" Width="120px">
                        </asp:DropDownList><br />
                        <strong>Type<br />
                        </strong>
                        <asp:DropDownList ID="cmb_type" runat="server" CssClass="selectstyle" Width="120px">
                        </asp:DropDownList></td>
                    <td style="height: 43px;" align="left" rowspan="4">
                        <strong>&nbsp;&nbsp;</strong> <strong>&nbsp; </strong>
                    </td>
                    <td align="left" rowspan="4" style="width: 160px; line-height: 22px;">
                        <strong>Rooms<br />
                        </strong>
                        <asp:DropDownList ID="cmb_room" runat="server" CssClass="selectstyle" Width="120px">
                            <asp:ListItem Value="0">None</asp:ListItem>
                            <asp:ListItem Value="1">Single Bed</asp:ListItem>
                            <asp:ListItem Value="2">Double Bed</asp:ListItem>
                            <asp:ListItem Value="3">Three Bed</asp:ListItem>
                            <asp:ListItem Value="4">Four Bed</asp:ListItem>
                            <asp:ListItem Value="5">More Than Four</asp:ListItem>
                        </asp:DropDownList><br />
                        <strong>Added Within<br />
                        </strong>
                        <asp:DropDownList ID="cmb_date" runat="server" CssClass="selectstyle" Width="120px">
                            <asp:ListItem Value="0">None</asp:ListItem>
                            <asp:ListItem Value="7">7 Days</asp:ListItem>
                            <asp:ListItem Value="30">1 Month</asp:ListItem>
                            <asp:ListItem Value="180">6 Months</asp:ListItem>
                        </asp:DropDownList></td>
                    <td align="left" colspan="2" rowspan="4" style="width: 203px; line-height: 22px;"
                        valign="top">
                        <asp:UpdatePanel ID="upd_citylocation" runat="server">
                            <ContentTemplate>
                                <strong>City<br />
                                </strong>
                                <asp:DropDownList CssClass="selectstyle" ID="cmb_city" runat="server" AutoPostBack="True"
                                    OnSelectedIndexChanged="cmb_city_SelectedIndexChanged" Width="200px">
                                </asp:DropDownList><br />
                                <strong>Location<br />
                                </strong>
                                <asp:DropDownList ID="cmb_location" runat="server" CssClass="selectstyle" Width="200px">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <asp:UpdateProgress ID="prg_citylocation" AssociatedUpdatePanelID="upd_citylocation" runat="server">
                        <ProgressTemplate>
                        <img alt="loading" src="images/spinner.gif" />
                        </ProgressTemplate>
                        </asp:UpdateProgress>
                        
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        <strong>Price Range</strong></td>
                    <td align="right">
                    </td>
                    <td align="left" style="width: 160px">
                    </td>
                    <td align="left" colspan="2" style="width: 203px">
                    </td>
                </tr>
                <tr>
                    <td align="left" colspan="2" style="width: 150px;">
                        <asp:DropDownList ID="cmb_price1" runat="server" CssClass="selectstyle" Width="120px">
                            <asp:ListItem Value="0">None</asp:ListItem>
                            <asp:ListItem Value="10000">10,000</asp:ListItem>
                            <asp:ListItem Value="30000">30,000</asp:ListItem>
                            <asp:ListItem Value="40000">40,000</asp:ListItem>
                            <asp:ListItem Value="50000">50,000</asp:ListItem>
                            <asp:ListItem Value="100000">100,000</asp:ListItem>
                            <asp:ListItem Value="300000">300,000</asp:ListItem>
                            <asp:ListItem Value="1000000">1,000,000</asp:ListItem>
                        </asp:DropDownList>&nbsp; to</td>
                    <td align="left" colspan="1" style="width: 160px;">
                        <asp:DropDownList ID="cmb_price2" runat="server" CssClass="selectstyle" Width="120px">
                            <asp:ListItem Value="0">None</asp:ListItem>
                            <asp:ListItem Value="30000">30,000</asp:ListItem>
                            <asp:ListItem Value="40000">40,000</asp:ListItem>
                            <asp:ListItem Value="50000">50,000</asp:ListItem>
                            <asp:ListItem Value="60000">60,000</asp:ListItem>
                            <asp:ListItem Value="100000">100,000</asp:ListItem>
                            <asp:ListItem Value="500000">500,000</asp:ListItem>
                            <asp:ListItem Value="1000000">1,000,000</asp:ListItem>
                            <asp:ListItem Value="3000000">3,000,000</asp:ListItem>
                            <asp:ListItem Value="5000000">5,000,000</asp:ListItem>
                            <asp:ListItem Value="900000000">900,000,000</asp:ListItem>
                        </asp:DropDownList>
                        <strong>PKR</strong></td>
                    <td align="left" colspan="2" style="height: 12px; width: 203px;">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td align="left" style="width: 150px;">
                        <strong>Area Range</strong></td>
                    <td align="left" style="height: 13px">
                    </td>
                    <td align="left" style="width: 160px;">
                    </td>
                    <td align="center" colspan="2" style="height: 13px; width: 203px;">
                    </td>
                </tr>
                <tr>
                    <td align="left" colspan="2" style="width: 150px">
                        <asp:DropDownList ID="cmb_area1" runat="server" CssClass="selectstyle" Width="120px">
                            <asp:ListItem Value="0">None</asp:ListItem>
                            <asp:ListItem Value="225">225</asp:ListItem>
                            <asp:ListItem Value="1125">1125</asp:ListItem>
                            <asp:ListItem Value="2250">2250</asp:ListItem>
                            <asp:ListItem Value="4500">4500</asp:ListItem>
                            <asp:ListItem Value="9000">9000</asp:ListItem>
                            <asp:ListItem Value="18000">18000</asp:ListItem>
                        </asp:DropDownList>&nbsp; to</td>
                    <td align="left" colspan="1" style="width: 160px">
                        <asp:DropDownList ID="cmb_area2" runat="server" CssClass="selectstyle" Width="120px">
                            <asp:ListItem Value="0">None</asp:ListItem>
                            <asp:ListItem Value="225">225</asp:ListItem>
                            <asp:ListItem Value="1125">1125</asp:ListItem>
                            <asp:ListItem Value="2250">2250</asp:ListItem>
                            <asp:ListItem Value="4500">4500</asp:ListItem>
                            <asp:ListItem Value="9000">9000</asp:ListItem>
                            <asp:ListItem Value="18000">18000</asp:ListItem>
                            <asp:ListItem Value="36000">36000</asp:ListItem>
                        </asp:DropDownList>
                        <strong>Sq.Ft</strong></td>
                    <td align="right" colspan="2" style="width: 203px">
                        <asp:Button CssClass="buttono" ID="btn_search" runat="server" Text="Search Property"
                            OnClick="btn_search_Click" CausesValidation="False" /></td>
                </tr>
            </table>
        </td>
    </tr>
</table>
<div style="background: #ffffff;">
    <asp:Repeater ID="Grid1" runat="server">
        <ItemTemplate>
            <table style="background:url(images/propertybg.png); background-repeat:repeat-x; background-color:#F6F8FB; " align="center" width="98%" cellpadding="0" cellspacing="5">
                <tr>
                    <td width="160">
                        <img alt="<%# DataBinder.Eval(Container.DataItem, "p_title") %>" src="propertyimages/<%# DataBinder.Eval(Container.DataItem, "p_image") %>"
                            width="150" />
                    </td>
                    <td>
                        <table style=""
                            cellpadding="0" cellspacing="0" width="100%">
                            <tr>
                                <td style="padding: 5px 5px 5px 5px">
                                    <a style="color: #595959;" href="PropertyDetails.aspx?p_id=<%# DataBinder.Eval(Container.DataItem, "p_id") %>">
                                        <span style="font-size: 14px; font-weight: bold; color: Navy;">
                                            <%# DataBinder.Eval(Container.DataItem, "p_title") %>
                                        </span></a>
                                    <br />
                                    <br />
                                    <span style="font-weight: bold; color: Blue;">
                                        <%# DataBinder.Eval(Container.DataItem, "l_title") %>
                                        -
                                        <%# DataBinder.Eval(Container.DataItem, "c_title") %>
                                    </span>
                                    <br />
                                    <b>
                                        <%# DataBinder.Eval(Container.DataItem, "p_rooms") %>
                                        Rooms</b>
                                </td>
                                <td style="padding: 5px 5px 5px 5px" align="right">
                                    <b>[ PKR
                                        <%# string.Format("{0:n}",DataBinder.Eval(Container.DataItem, "p_price")) %>
                                        ]</b>
                                    <br />
                                    <span style="font-family: verdana; font-size: 11px; color: Red"><b>
                                        <%# DataBinder.Eval(Container.DataItem, "s_title") %>
                                    </b></span><span style="font-family: verdana; font-size: 11px; color: Navy"><b>
                                        <%# DataBinder.Eval(Container.DataItem, "t_title") %>
                                    </b></span>
                                </td>
                            </tr>
                            <tr>
                                <td style="padding: 5px 5px 5px 5px" colspan="2">
                                    <%# DataBinder.Eval(Container.DataItem, "p_detail") %>
                                </td>
                            </tr>
                            <tr>
                                <td style="padding: 5px 5px 5px 5px">
                                    Agent:</td>
                                <td style="padding: 5px 5px 5px 5px" align="right">
                                    <a style="color: #595959;" href="PropertyDetails.aspx?p_id=<%# DataBinder.Eval(Container.DataItem, "p_id") %>">
                                        More</a></td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <hr />
        </ItemTemplate>
    </asp:Repeater>
    <br />
    <center>
        <input type="hidden" id="PageSize" value="15" runat="server" />
        <input type="hidden" id="CurrentPage" value="1" runat="server" />
        <input type="hidden" id="TotalSize" runat="server" />
        <asp:LinkButton CssClass="links" ID="Prev" Text="<< Previous" OnClick="Page_Repeater"
            runat="server" />
        -
        <asp:Label ID="lbl_page" runat="server" Text=""></asp:Label>
        -
        <asp:LinkButton CssClass="links" ID="Next" Text="Next >>" OnClick="Page_Repeater"
            runat="server" />
    </center>
    <br />
</div>
