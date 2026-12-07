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

public partial class _searchadmin : System.Web.UI.UserControl
{
    property obj_property;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //obj_property = new property();
            //gv_searchproperty.DataSource = obj_property.ViewSearchedProperty(" and p_member_id="+HttpContext.Current.Session["LoginID"].ToString());
            //gv_searchproperty.DataBind();
            BuildGrid();
           
        }

        
    }

  



  
    protected void gv_searchproperty_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DataRowView row = (DataRowView) e.Item.DataItem;
            ImageButton btn = e.Item.FindControl("lnk_delete") as ImageButton;
            btn.CommandName = "Delete";
            btn.CommandArgument = row["p_id"].ToString();
        }
    }

    protected void gv_searchproperty_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "Delete")
        {
            long p_id = Convert.ToInt32(e.CommandArgument);

            property deleteproperty = new property();
            deleteproperty.RemoveProperty(int.Parse(e.CommandArgument.ToString()));
            Response.Redirect(Request.Url.ToString());
        } 
    }
    
    public void Page_Repeater(object sender, EventArgs e)
    {
        //Check for Button clicked
        if (((LinkButton)sender).ID == "Prev")
        {
            //Check if we are on any page greater than 0 
            if ((int.Parse(CurrentPage.Value) - 1) >= 0)
            {
                //Decrease the CurrentPage Value
                CurrentPage.Value = (int.Parse(CurrentPage.Value) - 1).ToString();
            }
        }
        else if (((LinkButton)sender).ID == "Next")
        {
            //Check if we can display the next page.
            if ((int.Parse(CurrentPage.Value) * int.Parse(PageSize.Value))
                      < int.Parse(TotalSize.Value))
            {
                //Increment the CurrentPage value
                CurrentPage.Value = (int.Parse(CurrentPage.Value) + 1).ToString();
            }
        }
        //Rebuild the Grid
        BuildGrid();
    }
    public void BuildGrid()
    {
        //Get the start Record Count
        //Remember database count is zero based so first decrease the value of
        //the current page

        int startRecord = (int.Parse(CurrentPage.Value) - 1) *
           int.Parse(PageSize.Value);

        
        //Fetch only the necessary records.
        obj_property = new property();
        DataTable dt_temp=obj_property.ViewSearchedProperty(" and p_member_id=" + HttpContext.Current.Session["LoginID"].ToString(),startRecord,int.Parse(PageSize.Value));
        gv_searchproperty.DataSource = dt_temp;
        gv_searchproperty.DataBind();
        
        TotalSize.Value = obj_property.VeiwNoOfProperty(" and p_member_id=" + HttpContext.Current.Session["LoginID"].ToString()).ToString();

        int totalpages = int.Parse(TotalSize.Value) / int.Parse(PageSize.Value);
        lbl_page.Text = "Page " + CurrentPage.Value + " of " + totalpages;
        
        
        BuildPagers();
    }
    public void BuildPagers()
    {
        //Check if its possible to have the previous page
        if ((int.Parse(CurrentPage.Value) - 1) <= 0)
        {
            Prev.Enabled = false;
        }
        else
        {
            Prev.Enabled = true;
        }
        //Check if its possible to have the next page  
        if ((int.Parse(CurrentPage.Value) * int.Parse(PageSize.Value))
              >= int.Parse(TotalSize.Value))
        {
            Next.Enabled = false;
        }
        else
        {
            Next.Enabled = true;
        }
    }

}
