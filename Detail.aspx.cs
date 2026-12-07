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

public partial class Detail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        int id = 0;

        if (Request.QueryString["id"] == null || Request.QueryString["id"].Trim() == "")
        {
            id = 0;
            lbl_content.Text = "<h1>Sorry Requested Page Not Found</h1>";
        }
        else
        {
            id = int.Parse(Request.QueryString.Get("id"));
            major m = new major();
            MajorInfo mi = m.GetMajorData(id);
            this.Title = mi.major_title;
            lbl_content.Text = mi.major_detail;
        }
    }
}
