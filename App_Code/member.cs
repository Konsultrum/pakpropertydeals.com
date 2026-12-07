using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for member
/// </summary>
public class member
{
    protected SqlConnection con;
    protected SqlCommand cmd;
    protected SqlDataAdapter da;
    protected DataTable dt;

	public member()
	{

	}

    public bool ChangePass(string pass)
    {
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd = new SqlCommand("change_password", con);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.Add(new SqlParameter("@meid", SqlDbType.Int));
        cmd.Parameters["@meid"].Value = HttpContext.Current.Session["LoginID"].ToString();
        cmd.Parameters.Add(new SqlParameter("@mepassword", SqlDbType.NVarChar, 50));
        cmd.Parameters["@mepassword"].Value = pass;

        con.Open();
        cmd.ExecuteNonQuery();
        con.Close();
        return true;
    }
    public bool MemberAuthentication(string str_login, string str_pass)
    {
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd = new SqlCommand("login_ft_member", con);
        cmd.CommandType = CommandType.StoredProcedure;
        da = new SqlDataAdapter();
        da.SelectCommand = cmd;
        da.SelectCommand.Parameters.Add(new SqlParameter("@melogin", SqlDbType.NVarChar, 50));
        da.SelectCommand.Parameters["@melogin"].Value = str_login;
        da.SelectCommand.Parameters.Add(new SqlParameter("@mepassword", SqlDbType.NVarChar, 50));
        da.SelectCommand.Parameters["@mepassword"].Value = str_pass;
        dt = new DataTable("dt");
        con.Open();
        da.Fill(dt);
        con.Close();
        if (dt.Rows.Count > 0)
        {

             ///meid,
             ///mefname
             ///melname
             ///mecredit
             ///melogin
             ///meemail
             ///meaddress
             ///meaddress1
             ///mepassword
             ///medatecreated
             ///medateupdated
             ///meagent
             ///m_quota
             ///m_hotquota
             ///quota_used
            
            HttpContext.Current.Session["LoginID"] = dt.Rows[0]["meid"].ToString();
            HttpContext.Current.Session["Password"] = dt.Rows[0]["mepassword"].ToString();
            HttpContext.Current.Session["Login"] = dt.Rows[0]["melogin"].ToString();
            HttpContext.Current.Session["Name"] = dt.Rows[0]["mefname"].ToString() + " " + dt.Rows[0]["melname"].ToString();
            HttpContext.Current.Session["Agent"] = dt.Rows[0]["meagent"].ToString();
            HttpContext.Current.Session["Email"] = dt.Rows[0]["meemail"].ToString();
            HttpContext.Current.Session["Address"] = dt.Rows[0]["meaddress"].ToString();
            HttpContext.Current.Session["Address1"] = dt.Rows[0]["meaddress1"].ToString();
            HttpContext.Current.Session["DateCreated"] = dt.Rows[0]["medatecreated"].ToString();
            HttpContext.Current.Session["DateUpdated"] = dt.Rows[0]["medateupdated"].ToString();
            HttpContext.Current.Session["Quota"] = dt.Rows[0]["m_quota"].ToString();
            HttpContext.Current.Session["HotQuota"] = dt.Rows[0]["m_hotquota"].ToString();
            HttpContext.Current.Session["QuotaUsed"] = dt.Rows[0]["quota_used"].ToString();
            HttpContext.Current.Session["Image"] = dt.Rows[0]["mecredit"].ToString();
      



            if (bool.Parse(dt.Rows[0]["meagent"].ToString()) && dt.Rows[0]["melogin"].ToString()=="admin")
            {
                HttpContext.Current.Session["Role"] = "Admin";
            }
            


            return true;
        }
        return false;
    }
    public void AddMember(string str_fname, string str_lname, string str_login, string str_password, string str_email, string str_address, string str_address1)
    {
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd = new SqlCommand("insert_ft_member", con);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.Add(new SqlParameter("@mefname", SqlDbType.NVarChar, 50));
        cmd.Parameters["@mefname"].Value = str_fname;
        cmd.Parameters.Add(new SqlParameter("@melname", SqlDbType.NVarChar, 50));
        cmd.Parameters["@melname"].Value = str_lname;
        cmd.Parameters.Add(new SqlParameter("@melogin", SqlDbType.NVarChar, 50));
        cmd.Parameters["@melogin"].Value = str_login;
        cmd.Parameters.Add(new SqlParameter("@mepassword", SqlDbType.NVarChar, 50));
        cmd.Parameters["@mepassword"].Value = str_password;
        cmd.Parameters.Add(new SqlParameter("@meemail", SqlDbType.NVarChar, 100));
        cmd.Parameters["@meemail"].Value = str_email;
        cmd.Parameters.Add(new SqlParameter("@meaddress", SqlDbType.NVarChar, 100));
        cmd.Parameters["@meaddress"].Value = str_address;
        cmd.Parameters.Add(new SqlParameter("@meaddress1", SqlDbType.NVarChar, 100));
        cmd.Parameters["@meaddress1"].Value = str_address1;
        cmd.Parameters.Add(new SqlParameter("@medatecreated", SqlDbType.DateTime));
        cmd.Parameters["@medatecreated"].Value = System.DateTime.Now;
        cmd.Parameters.Add(new SqlParameter("@medateupdated", SqlDbType.DateTime));
        cmd.Parameters["@medateupdated"].Value = System.DateTime.Now;
        cmd.Parameters.Add(new SqlParameter("@mecredit", SqlDbType.NVarChar, 100));
        cmd.Parameters["@mecredit"].Value = "";
        cmd.Parameters.Add(new SqlParameter("@meagent", SqlDbType.Bit, 50));
        cmd.Parameters["@meagent"].Value = false;
        con.Open();
        cmd.ExecuteNonQuery();
        con.Close();
    }
    public void UpdateMember(string str_fname, string str_lname, string str_login, string str_email, string str_address, string str_address1)
    {
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd = new SqlCommand("update_ft_member", con);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.Add(new SqlParameter("@meid", SqlDbType.Int));
        cmd.Parameters["@meid"].Value = HttpContext.Current.Session["LoginID"].ToString();
        cmd.Parameters.Add(new SqlParameter("@mefname", SqlDbType.NVarChar, 50));
        cmd.Parameters["@mefname"].Value = str_fname;
        cmd.Parameters.Add(new SqlParameter("@melname", SqlDbType.NVarChar, 50));
        cmd.Parameters["@melname"].Value = str_lname;
        cmd.Parameters.Add(new SqlParameter("@melogin", SqlDbType.NVarChar, 50));
        cmd.Parameters["@melogin"].Value = str_login;
        cmd.Parameters.Add(new SqlParameter("@meemail", SqlDbType.NVarChar, 100));
        cmd.Parameters["@meemail"].Value = str_email;
        cmd.Parameters.Add(new SqlParameter("@meaddress", SqlDbType.NVarChar, 100));
        cmd.Parameters["@meaddress"].Value = str_address;
        cmd.Parameters.Add(new SqlParameter("@meaddress1", SqlDbType.NVarChar, 100));
        cmd.Parameters["@meaddress1"].Value = str_address1;
        cmd.Parameters.Add(new SqlParameter("@medatecreated", SqlDbType.DateTime));
        cmd.Parameters["@medatecreated"].Value = System.DateTime.Now;
        cmd.Parameters.Add(new SqlParameter("@medateupdated", SqlDbType.DateTime));
        cmd.Parameters["@medateupdated"].Value = System.DateTime.Now;
        cmd.Parameters.Add(new SqlParameter("@mecredit", SqlDbType.NVarChar, 100));
        cmd.Parameters["@mecredit"].Value = "";
        cmd.Parameters.Add(new SqlParameter("@meagent", SqlDbType.Bit));
        cmd.Parameters["@meagent"].Value = false;
        con.Open();
        int i = cmd.ExecuteNonQuery();
        con.Close();

    }
    public bool MemberLoginCheck(string str_login)
    {
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd = new SqlCommand("logincheck_ft_member", con);
        cmd.CommandType = CommandType.StoredProcedure;
        da = new SqlDataAdapter();
        da.SelectCommand = cmd;
        da.SelectCommand.Parameters.Add(new SqlParameter("@melogin", SqlDbType.NVarChar, 50));
        da.SelectCommand.Parameters["@melogin"].Value = str_login;
        dt = new DataTable("dt");
        con.Open();
        da.Fill(dt);
        con.Close();
        if (dt.Rows.Count > 0)
        {
            return true;
        }
        return false;
    }
    public DataTable GetMemberDetail()
    {
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd = new SqlCommand("show_ft_member_detail", con);
        cmd.CommandType = CommandType.StoredProcedure;
        da = new SqlDataAdapter();
        da.SelectCommand = cmd;
        da.SelectCommand.Parameters.Add(new SqlParameter("@meid", SqlDbType.Int, 4));
        da.SelectCommand.Parameters["@meid"].Value = HttpContext.Current.Session["LoginID"].ToString();
        dt = new DataTable("dt");
        con.Open();
        da.Fill(dt);
        con.Close();
        return dt;
    }
}
