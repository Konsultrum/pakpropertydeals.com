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

public partial class _login : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //lnk_signup.OnClientClick = "javascript:popup_window=window.open('_addmember.aspx','popup_window','width=550,height=450,scrollbars=1');popup_window.focus();return false;";
       // lnk_updateaccount.OnClientClick = "javascript:popup_window=window.open('_updatemember.aspx','popup_window','width=550,height=450,scrollbars=1');popup_window.focus();return false;";

       

            try
            {
                if (HttpContext.Current.Session["Login"] != null)
                {
                    lbl_msg.Text = "Welcome! " + HttpContext.Current.Session["Name"].ToString();
                    pnl_login.Visible = false;
                    pnl_signout.Visible = true;
                }
                else
                {
                    pnl_login.Visible = true;
                    pnl_signout.Visible = false;
                }
            }
            catch
            {

            }
        
    }
    protected void btn_login_Click(object sender, EventArgs e)
    {
        member m = new member();
        if (m.MemberAuthentication(txt_login.Text, txt_pass.Text))
        {
            if (bool.Parse(HttpContext.Current.Session["Agent"].ToString()))
            {
                lbl_msg.Text = "Sucssessfull signin admin";
                pnl_login.Visible = false;
                pnl_signout.Visible = true;

            }
            else
            {
                lbl_msg.Text = "Sucssessfull signin member";

                pnl_login.Visible = false;
                pnl_signout.Visible = true;
            }
        }
        else
        {
            pnl_login.Visible = true;
            pnl_signout.Visible = false;
            lbl_error.Text = "Invalid Login Or Password! Please Try Again";

        }
    }
    protected void lnk_signout_Click(object sender, EventArgs e)
    {
        pnl_login.Visible = true;
        pnl_signout.Visible = false;
        lbl_error.Text = "Signout Successfull!";
        HttpContext.Current.Session.Abandon();
        Response.Redirect("Default.aspx");
    }
    protected void lnk_cp_Click(object sender, EventArgs e)
    {
        Response.Redirect("admin.aspx");
    }
    protected void lnk_signup_Click(object sender, EventArgs e)
    {

        Response.Redirect("Register.aspx");
    }
    protected void lnk_updateaccount_Click(object sender, EventArgs e)
    {

        Response.Redirect("_updatemember.aspx");
    }
}
