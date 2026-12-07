using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;

/// <summary>
/// Summary description for major
/// </summary>
public class major
{
    SqlConnection con;
    SqlCommand cmd;
    SqlDataAdapter da;
    DataTable dt;
	public major()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public bool SetMajorData(MajorInfo mi)
    {

        dt = new DataTable();
        cmd = new SqlCommand();
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd.Connection = con;
        cmd.CommandText = "sp_insert_major";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@major_title", mi.major_title);
        cmd.Parameters.AddWithValue("@major_detail", mi.major_detail);
        cmd.Parameters.AddWithValue("@major_delete", mi.major_delete);
        con.Open();
        int numrows = cmd.ExecuteNonQuery();
        con.Close();
        if (numrows > 0)
            return true;
        return false;
    }
    public bool UpdateMajorData(MajorInfo mi)
    {

        dt = new DataTable();
        cmd = new SqlCommand();
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd.Connection = con;
        cmd.CommandText = "sp_update_major";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@major_id", mi.major_id);
        cmd.Parameters.AddWithValue("@major_title", mi.major_title);
        cmd.Parameters.AddWithValue("@major_detail", mi.major_detail);
        cmd.Parameters.AddWithValue("@major_delete", mi.major_delete);
        con.Open();
        int numrows = cmd.ExecuteNonQuery();
        con.Close();
        if (numrows > 0)
            return true;
        return false;
    }
    public MajorInfo GetMajorData(int id)
    {
        dt = new DataTable();
        cmd = new SqlCommand();
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd.Connection = con;
        cmd.CommandText = "sp_view_majordetail";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@major_id", id);

        da = new SqlDataAdapter();
        da.SelectCommand = cmd;
        da.Fill(dt);
        con.Close();
        MajorInfo mi = new MajorInfo();
        mi.major_id = id;
        mi.major_delete = bool.Parse(dt.Rows[0]["major_delete"].ToString());
        mi.major_detail = dt.Rows[0]["major_detail"].ToString();
        mi.major_title = dt.Rows[0]["major_title"].ToString();

        return mi;


    }
    public bool DeleteMajorData(int id)
    {
        dt = new DataTable();
        cmd = new SqlCommand();
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd.Connection = con;
        cmd.CommandText = "sp_delete_major";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@major_id", id);
        con.Open();
        int numrows = cmd.ExecuteNonQuery();
        con.Close();
        if (numrows > 0)
            return true;
        return false;


    }
    public DataTable GetMajorData()
    {
        dt = new DataTable();
        cmd = new SqlCommand();
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd.Connection = con;
        cmd.CommandText = "sp_view_major";
        cmd.CommandType = CommandType.StoredProcedure;

        da = new SqlDataAdapter();
        da.SelectCommand = cmd;
        da.Fill(dt);
        con.Close();
        return dt;
   
    }

}
public class MajorInfo
{
    public int major_id;
    public string major_title;
    public string major_detail;
    public bool major_delete;
}