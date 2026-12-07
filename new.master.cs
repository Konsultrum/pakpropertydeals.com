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

public partial class new1 : System.Web.UI.MasterPage
{
    property obj_property;
    protected void Page_Load(object sender, EventArgs e)
    {

        obj_property = new property();
        Rotator1.DataSource = obj_property.ViewTop10FeaturedProperty(" ");
        Rotator1.DataBind();
    }


}
