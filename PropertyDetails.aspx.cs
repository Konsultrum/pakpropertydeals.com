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

public partial class PropertyDetails : System.Web.UI.Page
{ 
    PropertyInfo pi = new PropertyInfo();
    protected void Page_Load(object sender, EventArgs e)
    {

        
            int p_id = 0;
            if (Request.QueryString["p_id"] == "" || Request.QueryString["p_id"] == null)
            {
            }
            else
            {
                p_id = int.Parse(Request.QueryString["p_id"]);
            }
            
            property obj_property = new property();
            pi = obj_property.ViewPropertyDetail(p_id);

            double area=double.Parse(pi.p_area);

            lbl_location.Text = pi.p_location + ", " + pi.p_city + 
                " <font size=2 color=\"#ff3300\">[ PKR "+pi.p_price+" ]</font>";

            
            lbl_title.Text = pi.p_title;
            lbl_detail.Text = pi.p_detail;
            lbl_feature.Text = "<br><b>Property Status:<font color=RED>" + pi.p_status +
                "</font></b><br> Property Features:<br><font color=BLUE> Area: " + Math.Round(area, 2) +
                " Sq.ft / "+Math.Round((area/4500),2)+
                " Kanal / "+Math.Round((area/225),2) + " Marla</font><br>"+
                " <font color=\"#666666\">Number of Rooms: " + pi.p_rooms+
                " Number of Baths: " + pi.p_baths+ "</font>";

            lbl_cname.Text = pi.p_contactname;
            lbl_cdetail.Text = "Phone: " + pi.p_contactphone +
                        "<br> Mobile: " + pi.p_contactmobile+
                        "<br> Fax: "+pi.p_contactfax;
            lbl_cemail.Text = "<a href='mailto:" + pi.p_contactemail + "'>" + pi.p_contactemail + "</a>";


            img_main.ImageUrl = "propertyimages/" + pi.p_image;
            ImageButton1.ImageUrl = "propertyimages/" + pi.p_image;
            ImageButton2.ImageUrl = "propertyimages/" + pi.p_image1;
            ImageButton3.ImageUrl = "propertyimages/" + pi.p_image2;
            ImageButton4.ImageUrl = "propertyimages/" + pi.p_image3;
            ImageButton5.ImageUrl = "propertyimages/" + pi.p_image4;
            ImageButton6.ImageUrl = "propertyimages/" + pi.p_image5;

            this.Title = pi.p_title+" :: Pak Property Deals . Com";
    }
    protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
    {
        
        img_main.ImageUrl = "propertyimages/" + pi.p_image;
    }
    protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
    {
        img_main.ImageUrl = "propertyimages/" + pi.p_image1;
    }
    protected void ImageButton3_Click(object sender, ImageClickEventArgs e)
    {
        img_main.ImageUrl = "propertyimages/" + pi.p_image2;
    }
    protected void ImageButton4_Click(object sender, ImageClickEventArgs e)
    {
        img_main.ImageUrl = "propertyimages/" + pi.p_image3;
    }
    protected void ImageButton5_Click(object sender, ImageClickEventArgs e)
    {
        img_main.ImageUrl = "propertyimages/" + pi.p_image4;
    }
    protected void ImageButton6_Click(object sender, ImageClickEventArgs e)
    {
        img_main.ImageUrl = "propertyimages/" + pi.p_image5;
    }
}
