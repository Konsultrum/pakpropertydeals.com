using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

public partial class fp : System.Web.UI.Page
{
    property obj_property;
    protected void Page_Load(object sender, EventArgs e)
    {
        HttpContext.Current.Session["LoginID"] = 0;
        if (!IsPostBack)
        {
            obj_property = new property();
            gv_searchproperty.DataSource = obj_property.ViewSearchedProperty(" ");
            gv_searchproperty.DataBind();


        }
    }
    protected void gv_searchproperty_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            ImageButton MyLink = e.Row.Cells[2].FindControl("lnk_update") as ImageButton;
            MyLink.OnClientClick = "javascript:popup_window=window.open('_updateproperty.aspx?p_id=" + e.Row.Cells[0].Text + "','popup_window','width=550,height=650,scrollbars=1');popup_window.focus(); return false;";
            ImageButton MyLink1 = e.Row.Cells[2].FindControl("lnk_photo") as ImageButton;
            MyLink1.OnClientClick = "javascript:popup_window=window.open('_updatephotos.aspx?p_id=" + e.Row.Cells[0].Text + "','popup_window','width=550,height=650,scrollbars=1');popup_window.focus(); return false;";
            ImageButton MyLink2 = e.Row.Cells[2].FindControl("lnk_delete") as ImageButton;
            MyLink2.Attributes.Add("onclick", "return confirm('Are you sure you want to Remove This Property')");
        }


    }
    protected void gv_searchproperty_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        property deleteproperty = new property();
        deleteproperty.RemoveProperty(int.Parse(gv_searchproperty.Rows[e.RowIndex].Cells[0].Text));
        obj_property = new property();

        gv_searchproperty.DataSource = obj_property.ViewSearchedProperty(" and p_member_id=" + HttpContext.Current.Session["LoginID"].ToString());
        gv_searchproperty.DataBind();
    }
}
