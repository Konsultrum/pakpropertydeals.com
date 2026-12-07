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

public partial class Register : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
      
       
    }
    protected void btn_signup_Click(object sender, EventArgs e)
    {
        member addmember = new member();
        if (!(addmember.MemberLoginCheck(txt_login.Text)))
            {

                addmember.AddMember(txt_fname.Text, txt_lname.Text, txt_login.Text, txt_password.Text, txt_email.Text, txt_address.Text, txt_address1.Text);
                pnl_register.Visible = false;
                lbl_status.Text = @"Account Successfully Created! <br> Please Close this Window 
 And login form the login panel";
            
            //Response.Redirect("LoginThank.aspx?redirect=loginpage");
            }
            else
            {
                lbl_status.Text = "Login Name Allready Exists! Please Change and try Again!";
            }
    }
}
