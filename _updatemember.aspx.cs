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

public partial class _updatemember : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (HttpContext.Current.Session["LoginID"] != null)
        {

        }
        else
        {
            Response.Redirect("Default.aspx");
        }

        if (!IsPostBack)
        {
            if (HttpContext.Current.Session["LoginID"] != null)
            {
                HttpCookie redirect = HttpContext.Current.Request.Cookies["redirect"];

                txt_login.ReadOnly = true;
                txt_fname.ReadOnly = true;
                txt_lname.ReadOnly = true;
                member memberupdate = new member();
                DataTable dt = new DataTable();
                dt = memberupdate.GetMemberDetail();
                txt_fname.Text = dt.Rows[0]["mefname"].ToString();
                txt_lname.Text = dt.Rows[0]["melname"].ToString();
                txt_login.Text = dt.Rows[0]["melogin"].ToString();
                txt_email.Text = dt.Rows[0]["meemail"].ToString();
                txt_address.Text = dt.Rows[0]["meaddress"].ToString();
                txt_address1.Text = dt.Rows[0]["meaddress1"].ToString();

            }
            else
            {
                Response.Redirect("Default.aspx");
            }
        }
    }
    protected void btn_update_Click(object sender, EventArgs e)
    {
        member updatemember = new member();
        updatemember.UpdateMember(txt_fname.Text, txt_lname.Text, txt_login.Text, txt_email.Text, txt_address.Text, txt_address1.Text);
        lbl_status.Text = "Update Successful!";
    }
}
