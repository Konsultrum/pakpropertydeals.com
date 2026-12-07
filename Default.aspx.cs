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

public partial class _Default : System.Web.UI.Page
{
    
    protected void Page_Load(object sender, EventArgs e)
    {
        

            major m = new major();
            MajorInfo mi = m.GetMajorData(1);
            this.Title = mi.major_title;
            lbl_content.Text = mi.major_detail;

    }

  
    
}
