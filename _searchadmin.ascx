<%@ Control Language="C#" AutoEventWireup="true" CodeFile="_searchadmin.ascx.cs"
    Inherits="_searchadmin" %>
<br />
<h3>
    My Current Listings</h3>
<span style="width: 10px; height: 10px; background-color: #fff54c; border: 1px solid #cccccc">
    &nbsp;&nbsp; </span>&nbsp;&nbsp; Featured/Hot <span style="width: 10px; height: 10px;
        background-color: #ffffff; border: 1px solid #cccccc">&nbsp;&nbsp; </span>
&nbsp;&nbsp; Classified<br />
<br />
<asp:Repeater ID="gv_searchproperty" runat="server" OnItemDataBound="gv_searchproperty_ItemDataBound"
    OnItemCommand="gv_searchproperty_ItemCommand">
    <ItemTemplate>
        <table width="100%" border="0" cellspacing="4" cellpadding="2" style="border: solid 1px;
            border-color: #cccccc; background-color: <%# DataBinder.Eval(Container, "DataItem.p_featured") %>">
            <tr>
                <td align="left" valign="middle">
                    <a href='PropertyDetails.aspx?p_id=<%# DataBinder.Eval(Container, "DataItem.p_id") %>'
                        class="links"><strong>
                            <%# DataBinder.Eval(Container, "DataItem.p_title") %>
                        </strong></a>[
                    <%# DataBinder.Eval(Container, "DataItem.s_title") %>
                    ]
                </td>
                <td align="right">
                    <strong>Price [RS]:
                        <%# DataBinder.Eval(Container, "DataItem.p_price") %>
                    </strong>
                </td>
                <td style="width: 100px; text-align: right;">
                    <a href="_updateproperty.aspx?p_id=<%# DataBinder.Eval(Container, "DataItem.p_id") %>">
                        <asp:Image ID="img_update" runat="server" ImageUrl="images/edit.jpg" /></a>
                    <a href="_updatephotos.aspx?p_id=<%# DataBinder.Eval(Container, "DataItem.p_id") %>">
                        <asp:Image ID="img_photo" runat="server" ImageUrl="images/photo.jpg" /></a>
                    <asp:ImageButton ID="lnk_delete" CausesValidation="false" runat="server" ImageUrl="images/delete.jpg"
                        OnClientClick="return confirm('Are you sure you want to Remove This Property')" />
                </td>
            </tr>
        </table>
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
