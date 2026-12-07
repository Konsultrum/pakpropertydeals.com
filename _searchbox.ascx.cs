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

public partial class _searchbox : System.Web.UI.UserControl
{
    property obj_property;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            obj_property = new property();

            DataTable dt = obj_property.ViewPropertyStatus();
            DataRow dr = dt.NewRow();
            dr["s_id"] = 0;
            dr["s_title"] = "No Perfrance";
            dr["s_visible"] = true;
            dt.Rows.Add(dr);

            cmb_status.DataSource = dt;
            cmb_status.DataTextField = "s_title";
            cmb_status.DataValueField = "s_id";
            cmb_status.DataBind();
            cmb_status.SelectedIndex = cmb_status.Items.Count - 1;



            dt = obj_property.ViewPropertyType();
            dr = dt.NewRow();
            dr["t_id"] = 0;
            dr["t_title"] = "No Preferance";
            dr["t_visible"] = 1;
            dt.Rows.Add(dr);
            cmb_type.DataSource = dt;
            cmb_type.DataTextField = "t_title";
            cmb_type.DataValueField = "t_id";
            cmb_type.DataBind();
            cmb_type.SelectedIndex = cmb_type.Items.Count - 1;




            dt = obj_property.ViewCity();
            dr = dt.NewRow();
            dr["c_id"] = 0;
            dr["c_title"] = "No Preferance";
            dr["c_visible"] = 1;
            dt.Rows.Add(dr);
            cmb_city.DataSource = dt;
            cmb_city.DataTextField = "c_title";
            cmb_city.DataValueField = "c_id";
            cmb_city.DataBind();
            cmb_city.SelectedIndex = cmb_city.Items.Count - 1;


            dt = obj_property.ViewLocation(0);
            dr = dt.NewRow();
            dr["l_id"] = 0;
            dr["l_title"] = "No Preferance";
            dr["l_visible"] = 1;
            dr["l_city_id"] = 0;
            dt.Rows.Add(dr);
            cmb_location.DataSource = dt;
            cmb_location.DataTextField = "l_title";
            cmb_location.DataValueField = "l_id";
            cmb_location.DataBind();
            cmb_location.SelectedIndex = cmb_location.Items.Count - 1;
        }
    }
    protected void cmb_city_SelectedIndexChanged(object sender, EventArgs e)
    {
        obj_property = new property();

        DataTable dt = obj_property.ViewLocation(int.Parse(cmb_city.SelectedValue));
        DataRow dr = dt.NewRow();
        dr["l_id"] = 0;
        dr["l_title"] = "No Preferance";
        dr["l_visible"] = 1;
        dr["l_city_id"] = 0;
        dt.Rows.Add(dr);
        cmb_location.DataSource = dt;
        cmb_location.DataTextField = "l_title";
        cmb_location.DataValueField = "l_id";
        cmb_location.DataBind();
        cmb_location.SelectedIndex = cmb_location.Items.Count - 1;
    }
    protected void btn_search_Click(object sender, EventArgs e)
    {
        string query = "";
        string s_status = cmb_status.SelectedValue;
        string s_type = cmb_type.SelectedValue;
        string s_city = cmb_city.SelectedValue;
        string s_location = cmb_location.SelectedValue;
        string price1 = cmb_price1.SelectedValue;
        string price2 = cmb_price2.SelectedValue;
        string area1 = cmb_area1.SelectedValue;
        string area2 = cmb_area2.SelectedValue;
        string beds = cmb_room.SelectedValue;
        string posted = cmb_date.SelectedValue;

        if (s_status != "0")
        {
            query = query + " and p_status_id = " + s_status + " ";
        }
        if (s_type != "0")
        {
            query = query + " and p_type_id = " + s_type + " ";
        }
        if (s_city != "0")
        {
            query = query + " and p_city_id = " + s_city + " ";
        }
        if (s_location != "0")
        {
            query = query + " and p_location_id = " + s_location + " ";
        }
        if (price1 != "0")
        {
            query = query + " and p_price > " + price1 + " ";
        }
        if (price2 != "0")
        {
            query = query + " and p_price < " + price2 + " ";
        }
        if (area1 != "0")
        {
            query = query + " and p_area > " + area1 + " ";
        }
        if (area2 != "0")
        {
            query = query + " and p_area < " + area2 + " ";
        }
        if (beds != "0")
        {
            if (beds == "5")
            {
                query = query + " and p_rooms > 4 ";
            }
            else
            {
                query = query + " and p_rooms = " + beds + " ";
            }
        }
        if (posted != "0")
        {
            query = query + " and DATEADD(dd," + posted + ",p_date) >= GETDATE() ";
        }
        //obj_property = new property();
        HttpContext.Current.Session["SQuery"] = query;
        Response.Redirect("SearchResults.aspx");
    }
}
