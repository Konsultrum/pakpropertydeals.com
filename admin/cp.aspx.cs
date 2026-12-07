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

public partial class cp : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            major m = new major();
            MajorInfo mi = new MajorInfo();
            DataTable dt = new DataTable();
            if (Request.QueryString["act"] == "update")
            {
                string major_id = Request.QueryString["major_id"];
                mi = m.GetMajorData(int.Parse(major_id));
                txt_title.Text = mi.major_title;
                FCKeditor1.Value = mi.major_detail;
                chk_delete.Checked = mi.major_delete;
                btn_add.Text = "Update Page";

            }
            else
            {
                dt = m.GetMajorData();
                dt.Columns.Add("Link");
                dt.Columns.Add();
                foreach (DataRow dr in dt.Rows)
                {
                    dr["major_title"] = "<a href='http://www.pakpropertydeals.com/cp.aspx?act=update&major_id=" + dr["major_id"] + "'>" + dr["major_title"] + "</a>";
                    dr["Link"] = "http://www.pakpropertydeals.com/Detail.aspx?id=" + dr["major_id"].ToString();
                }
                gv_links.DataSource = dt;
                gv_links.DataBind();
            }
        }


    }
    protected void btn_add_Click(object sender, EventArgs e)
    {
        MajorInfo mi = new MajorInfo();
        major m = new major();
        if (Request.QueryString["act"] == "update")
        {
            mi.major_delete = chk_delete.Checked;
            mi.major_title = txt_title.Text;
            mi.major_detail = FCKeditor1.Value;
            mi.major_id = int.Parse(Request.QueryString["major_id"]);
            m.UpdateMajorData(mi);
            Response.Redirect("http://www.pakpropertydeals.com/cp.aspx");

        }
        else
        {
            mi.major_delete = chk_delete.Checked;
            mi.major_title = txt_title.Text;
            mi.major_detail = FCKeditor1.Value;
            m.SetMajorData(mi);


            DataTable dt = new DataTable();
            dt = m.GetMajorData();
            dt.Columns.Add("Link");
            foreach (DataRow dr in dt.Rows)
            {
                dr["major_title"] = "<a href='http://www.pakpropertydeals.com/cp.aspx?act=update&major_id=" + dr["major_id"] + "'>" + dr["major_title"] + "</a>";
                dr["Link"] = "http://www.pakpropertydeals.com/Detail.aspx?id=" + dr["major_id"].ToString();
            }
            gv_links.DataSource = dt;
            gv_links.DataBind();

        }

    }

    protected void gv_links_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton l = (LinkButton)e.Row.FindControl("LinkButton1");
            l.Attributes.Add("onclick", "javascript:return " +
            "confirm('Are you sure you want to delete this record " +
            DataBinder.Eval(e.Row.DataItem, "major_id") + "')");
        }
    }
    protected void gv_links_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Delete")
        {
            // get the categoryID of the clicked row
            major m = new major();
            int major_id = Convert.ToInt32(e.CommandArgument);
            // Delete the record 
            m.DeleteMajorData(major_id);
            // Implement this on your own :) 

            Response.Redirect("http://www.pakpropertydeals.com/cp.aspx");

        }
    }
}
