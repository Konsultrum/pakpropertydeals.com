<%@ Page Language="C#" AutoEventWireup="true" CodeFile="fp.aspx.cs" Inherits="fp" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Featured Ad Management</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
   <asp:GridView ID="gv_searchproperty" runat="server" GridLines="None" AutoGenerateColumns="False"
    ShowHeader="False" Width="100%" CellPadding="4" ForeColor="#333333" OnRowDataBound="gv_searchproperty_RowDataBound"
    OnRowDeleting="gv_searchproperty_RowDeleting">
    <Columns>
        <asp:BoundField DataField="p_id" />
        <asp:TemplateField HeaderText="Details">
            <ItemTemplate>
                <table width="100%" border="0" cellspacing="0" cellpadding="2" style="border: solid 1px;
                    border-color: #cccccc">
                    <tr>
                        <td bgcolor="#EFEFEF">
                            <table width="100%" border="0" cellspacing="0" cellpadding="2">
                                <tr>
                                    <td align="left" valign="top">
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
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField>
            <ItemTemplate>
                <asp:ImageButton ID="lnk_update" runat="server" ImageUrl="images/edit.jpg" CssClass="links" />
                <asp:ImageButton ID="lnk_photo" runat="server" ImageUrl="images/photo.jpg" CssClass="links" />
                <asp:ImageButton ID="lnk_delete" runat="server" ImageUrl="images/delete.jpg" CommandName="Delete"
                    CssClass="links" />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
    <PagerSettings Position="TopAndBottom" />
</asp:GridView>
    </div>
    </form>
</body>
</html>
