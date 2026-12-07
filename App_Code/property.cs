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
/// Summary description for property
/// </summary>
public class property
{
    SqlConnection con;
    SqlCommand cmd;
    SqlDataAdapter da;
    DataTable dt;
    public property()
    {

    }
    public bool UpdateProperty(PropertyInfo pi)
    {
        dt = new DataTable();
        cmd = new SqlCommand();
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd.Connection = con;
        cmd.CommandText = "sp_update_propertylist";
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@p_id", pi.p_id);
        cmd.Parameters.AddWithValue("@p_title", pi.p_title);
        cmd.Parameters.AddWithValue("@p_detail", pi.p_detail);
        cmd.Parameters.AddWithValue("@p_rooms", pi.p_rooms);
        cmd.Parameters.AddWithValue("@p_baths", pi.p_baths);
        cmd.Parameters.AddWithValue("@p_area", pi.p_area);
        cmd.Parameters.AddWithValue("@p_location_id", pi.p_location_id);
        cmd.Parameters.AddWithValue("@p_city_id", pi.p_city_id);
        cmd.Parameters.AddWithValue("@p_status_id", pi.p_status_id);
        cmd.Parameters.AddWithValue("@p_price", pi.p_price);
        cmd.Parameters.AddWithValue("@p_date", pi.p_date);
        cmd.Parameters.AddWithValue("@p_type_id", pi.p_type_id);
        cmd.Parameters.AddWithValue("@p_visible", pi.p_visible);
        cmd.Parameters.AddWithValue("@p_contactname", pi.p_contactname);
        cmd.Parameters.AddWithValue("@p_contactphone", pi.p_contactphone);
        cmd.Parameters.AddWithValue("@p_contactemail", pi.p_contactemail);
        cmd.Parameters.AddWithValue("@p_contactfax", pi.p_contactfax);
        cmd.Parameters.AddWithValue("@p_contactmobile", pi.p_contactmobile);
        cmd.Parameters.AddWithValue("@p_member_id", pi.p_member_id);
        con.Open();
        int rcount = cmd.ExecuteNonQuery();

        con.Close();
        if (rcount > 0)
        {
            return true;
        }
        return false;



    }
    public bool UpdatePropertyPhoto(PropertyInfo pi)
    {
        dt = new DataTable();
        cmd = new SqlCommand();
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd.Connection = con;
        cmd.CommandText = "sp_update_propertyphoto";
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@p_id", pi.p_id);
        cmd.Parameters.AddWithValue("@p_image", pi.p_image);
        cmd.Parameters.AddWithValue("@p_image1", pi.p_image1);
        cmd.Parameters.AddWithValue("@p_image2", pi.p_image2);
        cmd.Parameters.AddWithValue("@p_image3", pi.p_image3);
        cmd.Parameters.AddWithValue("@p_image4", pi.p_image4);
        cmd.Parameters.AddWithValue("@p_image5", pi.p_image5);

        con.Open();
        int rcount = cmd.ExecuteNonQuery();

        con.Close();
        if (rcount > 0)
        {
            return true;
        }
        return false;



    }
    public bool AddProperty(PropertyInfo pi)
    {
        dt = new DataTable();
        cmd = new SqlCommand();
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd.Connection = con;
        cmd.CommandText = "sp_insert_propertylist";
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@p_title", pi.p_title);
        cmd.Parameters.AddWithValue("@p_detail", pi.p_detail);
        cmd.Parameters.AddWithValue("@p_rooms", pi.p_rooms);
        cmd.Parameters.AddWithValue("@p_baths", pi.p_baths);
        cmd.Parameters.AddWithValue("@p_area", pi.p_area);
        cmd.Parameters.AddWithValue("@p_location_id", pi.p_location_id);
        cmd.Parameters.AddWithValue("@p_city_id", pi.p_city_id);
        cmd.Parameters.AddWithValue("@p_status_id", pi.p_status_id);
        cmd.Parameters.AddWithValue("@p_price", pi.p_price);
        cmd.Parameters.AddWithValue("@p_date", pi.p_date);
        cmd.Parameters.AddWithValue("@p_type_id", pi.p_type_id);
        cmd.Parameters.AddWithValue("@p_visible", pi.p_visible);
        cmd.Parameters.AddWithValue("@p_contactname", pi.p_contactname);
        cmd.Parameters.AddWithValue("@p_contactphone", pi.p_contactphone);
        cmd.Parameters.AddWithValue("@p_contactemail", pi.p_contactemail);
        cmd.Parameters.AddWithValue("@p_contactfax", pi.p_contactfax);
        cmd.Parameters.AddWithValue("@p_contactmobile", pi.p_contactmobile);
        cmd.Parameters.AddWithValue("@p_member_id", pi.p_member_id);
        cmd.Parameters.AddWithValue("@p_featured", pi.p_featured);

        con.Open();
        int rcount = cmd.ExecuteNonQuery();

        con.Close();
        if (rcount > 0)
        {
            return true;
        }
        return false;



    }
    public PropertyInfo ViewPropertyDetail(int p_id)
    {
        PropertyInfo pi = new PropertyInfo();
        if (p_id != 0)
        {
            dt = new DataTable();
            cmd = new SqlCommand();
            con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
            cmd.Connection = con;
            cmd.CommandText = "sp_view_propertydetail";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_id", p_id);
            da = new SqlDataAdapter();
            da.SelectCommand = cmd;
            da.Fill(dt);
            con.Close();

            pi.p_city = dt.Rows[0]["c_title"].ToString();
            pi.p_location = dt.Rows[0]["l_title"].ToString();
            pi.p_type = dt.Rows[0]["t_title"].ToString();
            pi.p_status = dt.Rows[0]["s_title"].ToString();
            pi.p_id = int.Parse(dt.Rows[0]["p_id"].ToString());
            pi.p_title = dt.Rows[0]["p_title"].ToString();
            pi.p_detail = dt.Rows[0]["p_detail"].ToString();
            pi.p_rooms = int.Parse(dt.Rows[0]["p_rooms"].ToString());
            pi.p_baths = int.Parse(dt.Rows[0]["p_baths"].ToString());
            pi.p_area = dt.Rows[0]["p_area"].ToString();
            pi.p_location_id = int.Parse(dt.Rows[0]["p_location_id"].ToString());
            pi.p_city_id = int.Parse(dt.Rows[0]["p_city_id"].ToString());
            pi.p_status_id = int.Parse(dt.Rows[0]["p_status_id"].ToString());
            pi.p_price = int.Parse(dt.Rows[0]["p_price"].ToString());
            pi.p_date = DateTime.Parse(dt.Rows[0]["p_date"].ToString());
            pi.p_image = dt.Rows[0]["p_image"].ToString();
            pi.p_image1 = dt.Rows[0]["p_image1"].ToString();
            pi.p_image2 = dt.Rows[0]["p_image2"].ToString();
            pi.p_image3 = dt.Rows[0]["p_image3"].ToString();
            pi.p_image4 = dt.Rows[0]["p_image4"].ToString();
            pi.p_image5 = dt.Rows[0]["p_image5"].ToString();
            pi.p_type_id = int.Parse(dt.Rows[0]["p_type_id"].ToString());
            pi.p_visible = bool.Parse(dt.Rows[0]["p_visible"].ToString());
            pi.p_contactname = dt.Rows[0]["p_contactname"].ToString();
            pi.p_contactphone = dt.Rows[0]["p_contactphone"].ToString();
            pi.p_contactemail = dt.Rows[0]["p_contactemail"].ToString();
            pi.p_contactfax = dt.Rows[0]["p_contactfax"].ToString();
            pi.p_contactmobile = dt.Rows[0]["p_contactmobile"].ToString();
            pi.p_member_id = int.Parse(dt.Rows[0]["p_member_id"].ToString());

        } return pi;
    }

    public DataTable ViewProperty()
    {
        dt = new DataTable();
        cmd = new SqlCommand();
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd.Connection = con;
        cmd.CommandText = "sp_view_propertylist";
        cmd.CommandType = CommandType.StoredProcedure;



        da = new SqlDataAdapter();
        da.SelectCommand = cmd;
        da.Fill(dt);
        con.Close();
        return dt;
    }
    public DataTable ViewSearchedProperty(string query, int startrecord, int pagesize)
    {
        DataSet ds = new DataSet();
        cmd = new SqlCommand();
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd.Connection = con;
        cmd.CommandText = @"SELECT    
                    propertylist.p_id,
                    propertylist.p_title, 
                    propertylist.p_detail,
                    propertylist.p_rooms, 
                    propertylist.p_baths,
                    propertylist.p_area, 
                    propertylist.p_location_id,
                    propertylist.p_city_id,
                    propertylist.p_status_id,
                    propertylist.p_price,
                    convert(varchar,propertylist.p_date,107) as p_date1, 
                    propertylist.p_image,
                    propertylist.p_image1,   propertylist.p_image2, propertylist.p_image3, propertylist.p_image4, propertylist.p_image5, propertylist.p_type_id, propertylist.p_visible, 
                      propertylist.p_contactname, propertylist.p_contactphone, propertylist.p_contactemail, propertylist.p_contactfax, propertylist.p_contactmobile, 
                      propertylist.p_member_id, propertytype.t_title, city.c_title, location.l_title, propertystatus.s_title, p_featured
FROM         propertylist 
INNER JOIN
                      location ON propertylist.p_location_id = location.l_id INNER JOIN
                      city ON propertylist.p_city_id = city.c_id INNER JOIN
                      propertystatus ON propertylist.p_status_id = propertystatus.s_id INNER JOIN
                      propertytype ON propertylist.p_type_id = propertytype.t_id

where propertylist.p_visible = 1 
" + query + " order by p_date desc";
        cmd.CommandType = CommandType.Text;
        da = new SqlDataAdapter();
        da.SelectCommand = cmd;

        da.Fill(ds, startrecord, pagesize, "propertylist");
        con.Close();
        return ds.Tables["propertylist"];
    }
    public DataTable ViewSearchedProperty(string query)
    {
        dt = new DataTable();
        cmd = new SqlCommand();
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd.Connection = con;
        cmd.CommandText = @"SELECT    
                    propertylist.p_id,
                    propertylist.p_title, 
                    propertylist.p_detail,
                    propertylist.p_rooms, 
                    propertylist.p_baths,
                    propertylist.p_area, 
                    propertylist.p_location_id,
                    propertylist.p_city_id,
                    propertylist.p_status_id,
                    propertylist.p_price,
                    convert(varchar,propertylist.p_date,107) as p_date1, 
                    propertylist.p_image,
                    propertylist.p_image1,   propertylist.p_image2, propertylist.p_image3, propertylist.p_image4, propertylist.p_image5, propertylist.p_type_id, propertylist.p_visible, 
                      propertylist.p_contactname, propertylist.p_contactphone, propertylist.p_contactemail, propertylist.p_contactfax, propertylist.p_contactmobile, 
                      propertylist.p_member_id, propertytype.t_title, city.c_title, location.l_title, propertystatus.s_title, p_featured
FROM         propertylist 
INNER JOIN
                      location ON propertylist.p_location_id = location.l_id INNER JOIN
                      city ON propertylist.p_city_id = city.c_id INNER JOIN
                      propertystatus ON propertylist.p_status_id = propertystatus.s_id INNER JOIN
                      propertytype ON propertylist.p_type_id = propertytype.t_id

where propertylist.p_visible = 1 
" + query + " order by p_date desc";
        cmd.CommandType = CommandType.Text;
        da = new SqlDataAdapter();
        da.SelectCommand = cmd;

        da.Fill(dt);
        con.Close();
        return dt;
    }
    public Int32 VeiwNoOfProperty(String query)
    {



        cmd = new SqlCommand();
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd.Connection = con;
        cmd.CommandText = @"SELECT count(*) FROM propertylist where propertylist.p_visible = 1 " + query;
        cmd.CommandType = CommandType.Text;
        Int32 numrecord = 0;
        con.Open();
        numrecord = Int32.Parse(cmd.ExecuteScalar().ToString());
        con.Close();
        return numrecord;
    }



    public DataTable ViewTop10FeaturedProperty(string query)
    {
        dt = new DataTable();
        cmd = new SqlCommand();
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd.Connection = con;
        cmd.CommandText = @"SELECT Top 10    
                    propertylist.p_id,
                    propertylist.p_title, 
                    propertylist.p_detail,
                    propertylist.p_rooms, 
                    propertylist.p_baths,
                    propertylist.p_area, 
                    propertylist.p_location_id,
                    propertylist.p_city_id,
                    propertylist.p_status_id,
                    propertylist.p_price,
                    propertylist.p_date as p_date1, 
                    propertylist.p_image,
                    propertylist.p_image1,   propertylist.p_image2, propertylist.p_image3, propertylist.p_image4, propertylist.p_image5, propertylist.p_type_id, propertylist.p_visible, 
                      propertylist.p_contactname, propertylist.p_contactphone, propertylist.p_contactemail, propertylist.p_contactfax, propertylist.p_contactmobile, 
                      propertylist.p_member_id, propertytype.t_title, city.c_title, location.l_title, propertystatus.s_title, p_featured
FROM         propertylist 
INNER JOIN
                      location ON propertylist.p_location_id = location.l_id INNER JOIN
                      city ON propertylist.p_city_id = city.c_id INNER JOIN
                      propertystatus ON propertylist.p_status_id = propertystatus.s_id INNER JOIN
                      propertytype ON propertylist.p_type_id = propertytype.t_id

where propertylist.p_visible = 1 and p_featured<>'#ffffff'
" + query + " order by p_date1 desc";
        cmd.CommandType = CommandType.Text;
        da = new SqlDataAdapter();
        da.SelectCommand = cmd;
        da.Fill(dt);
        con.Close();
        return dt;
    }



    public DataTable ViewCity()
    {
        dt = new DataTable();
        cmd = new SqlCommand();
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd.Connection = con;
        cmd.CommandText = "sp_view_city";
        cmd.CommandType = CommandType.StoredProcedure;

        da = new SqlDataAdapter();
        da.SelectCommand = cmd;
        da.Fill(dt);
        con.Close();
        return dt;
    }
    public DataTable ViewLocation(int cityid)
    {
        dt = new DataTable();
        cmd = new SqlCommand();
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd.Connection = con;
        cmd.CommandText = "sp_view_location";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@cityid", cityid);
        da = new SqlDataAdapter();
        da.SelectCommand = cmd;
        da.Fill(dt);
        con.Close();
        return dt;
    }
    public DataTable ViewPropertyStatus()
    {
        dt = new DataTable();
        cmd = new SqlCommand();
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd.Connection = con;
        cmd.CommandText = "sp_view_propertystatus";
        cmd.CommandType = CommandType.StoredProcedure;

        da = new SqlDataAdapter();
        da.SelectCommand = cmd;
        da.Fill(dt);
        con.Close();
        return dt;
    }
    public DataTable ViewPropertyType()
    {
        dt = new DataTable();
        cmd = new SqlCommand();
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd.Connection = con;
        cmd.CommandText = "sp_view_propertytype";
        cmd.CommandType = CommandType.StoredProcedure;

        da = new SqlDataAdapter();
        da.SelectCommand = cmd;
        da.Fill(dt);
        con.Close();
        return dt;
    }
    public DataSet ViewPropertyStats()
    {
        return null;

    }

    public bool RemoveProperty(int pid)
    {
        dt = new DataTable();
        cmd = new SqlCommand();
        con = new SqlConnection(ConfigurationManager.ConnectionStrings["propertyConnectionString"].ConnectionString);
        cmd.Connection = con;
        cmd.CommandText = "sp_delete_propertylist";
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@p_id", pid);
        con.Open();
        int rcount = cmd.ExecuteNonQuery();

        con.Close();
        if (rcount > 0)
        {
            return true;
        }
        return false;
    }

   
}
public class PropertyInfo
{
    public string p_city;
    public string p_location;
    public string p_type;
    public string p_status;
    public int p_id;
    public string p_title;
    public string p_detail;
    public int p_rooms;
    public int p_baths;
    public string p_area;
    public int p_location_id;
    public int p_city_id;
    public int p_status_id;
    public decimal p_price;
    public DateTime p_date;
    public string p_image;
    public string p_image1;
    public string p_image2;
    public string p_image3;
    public string p_image4;
    public string p_image5;
    public int p_type_id;
    public bool p_visible;
    public string p_contactname;
    public string p_contactphone;
    public string p_contactemail;
    public string p_contactfax;
    public string p_contactmobile;
    public int p_member_id;
    public string p_featured;

}