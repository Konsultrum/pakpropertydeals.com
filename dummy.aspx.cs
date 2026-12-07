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

public partial class dummy : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        property obj_property;
        PropertyInfo pi;
        for (int i = 1; i <= 700; i++)
        {
            Random r=new Random();
            pi = new PropertyInfo();
            pi.p_id = 0;
            pi.p_title = (i % 7) + " kanal Double Storey House for Sale " + i;
            pi.p_detail = (i % 7) + "kanal Double Storey House for Sale. House available for sale on Main Ibn-e-Sina Road, G-10/3, Islamabad. House is double storey and plot size is 500 square yards.";
            pi.p_rooms = 3;
            pi.p_baths = 4;
            pi.p_area = ""+((i%7) * 4500) ;
            pi.p_location_id = (i%76)+1;
            pi.p_city_id =1;
            pi.p_status_id = 2;
            pi.p_type_id = 1;
            pi.p_price = ((i%7) * 100000000);
            pi.p_date = System.DateTime.Now.AddDays(i-700);
            pi.p_image = "none.jpg";
            pi.p_image1 = "none.jpg";
            pi.p_image2 = "none.jpg";
            pi.p_image3 = "none.jpg";
            pi.p_image4 = "none.jpg";
            pi.p_image5 = "none.jpg";
            pi.p_visible = true;
            pi.p_contactname = "Sarmad Mahmood";
            pi.p_contactphone = "2100822";
            pi.p_contactemail = "sarmad811pk@yahoo.com";
            pi.p_contactfax = "2100822 (23)";
            pi.p_contactmobile = "0345 512 0811";
            pi.p_member_id = 1;

            obj_property = new property();

           // obj_property.AddProperty(pi);
        }
    }
}
