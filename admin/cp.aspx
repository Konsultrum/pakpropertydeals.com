<%@ Page Language="C#" AutoEventWireup="true" CodeFile="cp.aspx.cs" Inherits="cp" %>

<%@ Register Assembly="FredCK.FCKeditorV2" Namespace="FredCK.FCKeditorV2" TagPrefix="FCKeditorV2" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>cpanel</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:TextBox ID="txt_title" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_title"
                ErrorMessage="Title Required"></asp:RequiredFieldValidator><br />
            <FCKeditorV2:FCKeditor ID="FCKeditor1" runat="server" BasePath="/fckeditor/">
            </FCKeditorV2:FCKeditor>
            <br />
            <asp:CheckBox ID="chk_delete" runat="server" Text="Can Delete" />
            <asp:Button ID="btn_add" runat="server" Text="Create Page" OnClick="btn_add_Click" />
            <hr />
            <asp:GridView ID="gv_links" AutoGenerateColumns="False" runat="server" BackColor="White"
                BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px" CellPadding="3" GridLines="Horizontal"
                Width="100%" OnRowCommand="gv_links_RowCommand" OnRowDataBound="gv_links_RowDataBound">
                <FooterStyle BackColor="#B5C7DE" ForeColor="#4A3C8C" />
                <RowStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" />
                <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="#F7F7F7" />
                <PagerStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" HorizontalAlign="Right" />
                <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#F7F7F7" />
                <AlternatingRowStyle BackColor="#F7F7F7" />
                <Columns>
                    <asp:TemplateField HeaderText="Title">
                        <ItemTemplate>
                            <%# DataBinder.Eval(Container, "DataItem.major_title") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Link">
                        <ItemTemplate>
                            <%# DataBinder.Eval(Container, "DataItem.Link") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Ref #">
                        <ItemTemplate>
                            <%# DataBinder.Eval(Container, "DataItem.major_id")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Can Be Deleted">
                        <ItemTemplate>
                            <%# DataBinder.Eval(Container, "DataItem.major_delete")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Select">
                        <ItemTemplate>
                            <asp:LinkButton ID="LinkButton1" CommandArgument='<%# Eval("major_id") %>' CommandName="Delete"
                                runat="server">
         Delete</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>
