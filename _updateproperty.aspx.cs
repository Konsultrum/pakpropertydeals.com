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

public partial class _updateproperty : System.Web.UI.Page
{
    int p_id; 
    property obj_property;
    PropertyInfo pi;
    protected void Page_Load(object sender, EventArgs e)
    {

        if (HttpContext.Current.Session["LoginID"] != null)
        {

            if (!IsPostBack)
            {

                obj_property = new property();
                pi = new PropertyInfo();
                p_id = 0;

                if (Request.QueryString["p_id"] == null || Request.QueryString["p_id"].Trim() == "")
                {
                    p_id = 0;
                }
                else
                {
                    p_id = int.Parse(Request.QueryString.Get("p_id"));
                }
                pi = obj_property.ViewPropertyDetail(p_id);


                dp_status.DataSource = obj_property.ViewPropertyStatus();
                dp_status.DataTextField = "s_title";
                dp_status.DataValueField = "s_id";
                dp_status.DataBind();

                dp_type.DataSource = obj_property.ViewPropertyType();
                dp_type.DataTextField = "t_title";
                dp_type.DataValueField = "t_id";
                dp_type.DataBind();


                dp_city.DataSource = obj_property.ViewCity();
                dp_city.DataTextField = "c_title";
                dp_city.DataValueField = "c_id";
                dp_city.DataBind();


                dp_location.DataSource = obj_property.ViewLocation(1);
                dp_location.DataTextField = "l_title";
                dp_location.DataValueField = "l_id";
                dp_location.DataBind();

                lbl_ref.Text = p_id.ToString();
                for (int i = 0; i < dp_city.Items.Count; i++)
                {
                    if (dp_city.Items[i].Value == pi.p_city_id.ToString())
                        dp_city.SelectedIndex = i;
                }

                dp_location.DataSource = obj_property.ViewLocation(int.Parse(dp_city.SelectedValue));
                dp_location.DataTextField = "l_title";
                dp_location.DataValueField = "l_id";
                dp_location.DataBind();

                for (int i = 0; i < dp_location.Items.Count; i++)
                {
                    if (dp_location.Items[i].Value == pi.p_location_id.ToString())
                        dp_location.SelectedIndex = i;
                }
                for (int i = 0; i < dp_status.Items.Count; i++)
                {
                    if (dp_status.Items[i].Value == pi.p_status_id.ToString())
                        dp_status.SelectedIndex = i;
                }
                for (int i = 0; i < dp_type.Items.Count; i++)
                {
                    if (dp_type.Items[i].Value == pi.p_type_id.ToString())
                        dp_type.SelectedIndex = i;
                }

                dp_baths.SelectedIndex = pi.p_baths;
                dp_rooms.SelectedIndex = pi.p_rooms;


                txt_atitle.Text = pi.p_title;
                txt_adetail.Text = pi.p_detail;
                txt_aarea.Text = pi.p_area;
                txt_aprice.Text = pi.p_price.ToString();
                cal_adateadded.SelectedDate = pi.p_date;
                txt_aname.Text = pi.p_contactname;
                txt_aphone.Text = pi.p_contactphone;
                txt_amobile.Text = pi.p_contactmobile;
                txt_afax.Text = pi.p_contactfax;
                txt_aemail.Text = pi.p_contactemail;
            }
        }
         
            else
            {
                Response.Redirect("Default.aspx");
            }

    }
    protected void dp_city_SelectedIndexChanged(object sender, EventArgs e)
    {
        obj_property = new property();
        dp_location.DataSource = obj_property.ViewLocation(int.Parse(dp_city.SelectedValue));
        dp_location.DataTextField = "l_title";
        dp_location.DataValueField = "l_id";
        dp_location.DataBind();
    }
    protected void btn_updateproperty_Click(object sender, EventArgs e)
    {
        PropertyInfo pi = new PropertyInfo();
        p_id = 0;

        if (Request.QueryString["p_id"] == null || Request.QueryString["p_id"].Trim() == "")
        {
            p_id = 0;
        }
        else
        {
            p_id = int.Parse(Request.QueryString.Get("p_id"));
        }
        pi.p_id = p_id;
        pi.p_title = txt_atitle.Text;
        pi.p_detail = txt_adetail.Text;
        pi.p_rooms = int.Parse(dp_rooms.SelectedValue);
        pi.p_baths = int.Parse(dp_baths.SelectedValue);
        pi.p_area = txt_aarea.Text; 
        pi.p_city_id = int.Parse(dp_city.SelectedValue);
        pi.p_location_id = int.Parse(dp_location.SelectedValue);
        pi.p_status_id = int.Parse(dp_status.SelectedValue);
        pi.p_price = decimal.Parse(txt_aprice.Text);
        pi.p_date = cal_adateadded.SelectedDate;
        pi.p_image = "none.jpg";
        pi.p_image1 = "none.jpg";
        pi.p_image2 = "none.jpg";
        pi.p_image3 = "none.jpg";
        pi.p_image4 = "none.jpg";
        pi.p_image5 = "none.jpg";
        pi.p_type_id = int.Parse(dp_type.SelectedValue);
        pi.p_visible = true;
        pi.p_contactname = txt_aname.Text;
        pi.p_contactphone = txt_aphone.Text;
        pi.p_contactemail = txt_aemail.Text;
        pi.p_contactfax = txt_afax.Text;
        pi.p_contactmobile = txt_amobile.Text;
        pi.p_member_id = int.Parse(HttpContext.Current.Session["LoginID"].ToString());

        obj_property = new property();

        if (obj_property.UpdateProperty(pi))
            lbl_msg.Text = "Property Updated Successfully!";
        else
            lbl_msg.Text = "Problem Updating Property";
    }
}
