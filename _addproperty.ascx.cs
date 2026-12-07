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

public partial class _addproperty : System.Web.UI.UserControl
{
    property obj_property;
    protected void Page_Load(object sender, EventArgs e)
    {

       
        if (!IsPostBack)
        { 
            lbl_adcount.Text = HttpContext.Current.Session["QuotaUsed"].ToString() + 
            " Ad slots are used out of "+ HttpContext.Current.Session["Quota"].ToString();

            obj_property = new property();

            dp_status.DataSource = obj_property.ViewPropertyStatus();
            dp_status.DataTextField = "s_title";
            dp_status.DataValueField = "s_id";
            dp_status.DataBind();
            dp_status.SelectedIndex = 0;




            dp_type.DataSource = obj_property.ViewPropertyType();
            dp_type.DataTextField = "t_title";
            dp_type.DataValueField = "t_id";
            dp_type.DataBind();
            dp_type.SelectedIndex = 0;



            dp_city.DataSource = obj_property.ViewCity();
            dp_city.DataTextField = "c_title";
            dp_city.DataValueField = "c_id";
            dp_city.DataBind();





            dp_location.DataSource = obj_property.ViewLocation(1);
            dp_location.DataTextField = "l_title";
            dp_location.DataValueField = "l_id";
            dp_location.DataBind();

            txt_aname.Text = HttpContext.Current.Session["Name"].ToString();
            txt_aphone.Text = HttpContext.Current.Session["Address"].ToString();
            txt_aemail.Text = HttpContext.Current.Session["Email"].ToString();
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
    protected void btn_aaddproperty_Click(object sender, EventArgs e)
    {
        lbl_msg.Text = "Proccessing...";
        PropertyInfo pi = new PropertyInfo();
        pi.p_id =0;
        pi.p_title = txt_atitle.Text;
        pi.p_detail = txt_adetail.Text;
        pi.p_rooms = int.Parse(dp_rooms.SelectedValue);
        pi.p_baths=int.Parse(dp_baths.SelectedValue);
        pi.p_area=txt_aarea.Text;
        pi.p_location_id=int.Parse(dp_location.SelectedValue);
        pi.p_city_id=int.Parse(dp_city.SelectedValue);
        pi.p_status_id=int.Parse(dp_status.SelectedValue);
        pi.p_price=decimal.Parse(txt_aprice.Text);
        pi.p_date = System.DateTime.Now ;//cal_adateadded.SelectedDate;
        pi.p_image="none.jpg";
        pi.p_image1="none.jpg";
        pi.p_image2="none.jpg";
        pi.p_image3 = "none.jpg";
        pi.p_image4 = "none.jpg";
        pi.p_image5 = "none.jpg";
        if (chk_hot.Checked)
        {
            pi.p_featured = "#FFF4BC";
        }
        else
        {
            pi.p_featured = "#ffffff";
        }
        pi.p_type_id=int.Parse(dp_type.SelectedValue);
        pi.p_visible=true;
        pi.p_contactname=txt_aname.Text;
        pi.p_contactphone=txt_aphone.Text;
        pi.p_contactemail=txt_aemail.Text;
        pi.p_contactfax=txt_afax.Text;
        pi.p_contactmobile=txt_amobile.Text;
        pi.p_member_id = int.Parse(HttpContext.Current.Session["LoginID"].ToString());

        obj_property = new property();

        if (obj_property.AddProperty(pi))
        {
            lbl_msg.Text = "Property Added Successfully!";
            HttpContext.Current.Session["QuotaUsed"] = int.Parse(HttpContext.Current.Session["QuotaUsed"].ToString()) + 1;
            lbl_adcount.Text = HttpContext.Current.Session["QuotaUsed"].ToString() +
            " Ad slots are used out of " + HttpContext.Current.Session["Quota"].ToString();

            Response.Redirect(Request.Url.ToString());
        }
        else
        {
            lbl_msg.Text = "Problem Adding Property";
        }
        //txt_aarea.Text=string.Empty;
        //txt_adetail.Text = string.Empty;
        //txt_atitle.Text = string.Empty;
        //txt_aprice.Text = string.Empty;
        
       // UpdatePanel UpdatePanel3 = (UpdatePanel)this.Parent.FindControl("UpdatePanel3");
       // UpdatePanel3.Update();
                



    }
}
