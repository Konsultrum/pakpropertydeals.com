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

public partial class _updatephotos : System.Web.UI.Page
{
    property obj_property;
    PropertyInfo pi;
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
            pi = new PropertyInfo();
            int p_id = 0;
            if (Request.QueryString["p_id"] == "" || Request.QueryString["p_id"] == null)
            {
            }
            else
            {
                p_id = int.Parse(Request.QueryString["p_id"]);
            }
            obj_property = new property();
            pi = obj_property.ViewPropertyDetail(p_id);
            Image1.ImageUrl = "propertyimages/" + pi.p_image;
            Image2.ImageUrl = "propertyimages/" + pi.p_image1;
            Image3.ImageUrl = "propertyimages/" + pi.p_image2;
            Image4.ImageUrl = "propertyimages/" + pi.p_image3;
            Image5.ImageUrl = "propertyimages/" + pi.p_image4;
            Image6.ImageUrl = "propertyimages/" + pi.p_image5;
            

        }
    }
    protected void btn_upload_Click(object sender, EventArgs e)
    {
        
        int p_id = 0;
        if (Request.QueryString["p_id"] == "" || Request.QueryString["p_id"] == null)
        {
        }
        else
        {
            p_id = int.Parse(Request.QueryString["p_id"]);
        }
        pi = new PropertyInfo();
        obj_property = new property();
        pi = obj_property.ViewPropertyDetail(p_id);

        if (p_image.PostedFile != null) //Checking for valid file
        {

            // Since the PostedFile.FileNameFileName gives the entire path we use Substring function to rip of the filename alone.
            string StrFileName = p_id + ".jpg";
            string StrFileType = p_image.PostedFile.ContentType;
            int IntFileSize = p_image.PostedFile.ContentLength;
            //Checking for the length of the file. If length is 0 then file is not uploaded.
            if (IntFileSize <= 0)
                Label1.Text = " <font color='Red' size='2'>Uploading of file " + StrFileName + " failed </font>";
            else
            {
                p_image.PostedFile.SaveAs(Server.MapPath("propertyimages/" + StrFileName));
                Label1.Text = "<font color='green' size='2'>Your file " + StrFileName + " of type " + StrFileType + " and size " + IntFileSize.ToString() + " bytes was uploaded successfully</font>";
                pi.p_image = StrFileName;
            }
        }
        if (p_image1.PostedFile != null) //Checking for valid file
        {

            // Since the PostedFile.FileNameFileName gives the entire path we use Substring function to rip of the filename alone.
            string StrFileName = p_id + "a.jpg";
            string StrFileType = p_image1.PostedFile.ContentType;
            int IntFileSize = p_image1.PostedFile.ContentLength;
            //Checking for the length of the file. If length is 0 then file is not uploaded.
            if (IntFileSize <= 0)
                Label2.Text = " <font color='Red' size='2'>Uploading of file " + StrFileName + " failed </font>";
            else
            {
                p_image1.PostedFile.SaveAs(Server.MapPath("propertyimages/" + StrFileName));
                Label2.Text = "<font color='green' size='2'>Your file " + StrFileName + " of type " + StrFileType + " and size " + IntFileSize.ToString() + " bytes was uploaded successfully</font>";
                pi.p_image1 = StrFileName;
            }
        }
        if (p_image2.PostedFile != null) //Checking for valid file
        {

            // Since the PostedFile.FileNameFileName gives the entire path we use Substring function to rip of the filename alone.
            string StrFileName = p_id + "b.jpg";
            string StrFileType = p_image2.PostedFile.ContentType;
            int IntFileSize = p_image2.PostedFile.ContentLength;
            //Checking for the length of the file. If length is 0 then file is not uploaded.
            if (IntFileSize <= 0)
                Label3.Text = " <font color='Red' size='2'>Uploading of file " + StrFileName + " failed </font>";
            else
            {
                p_image2.PostedFile.SaveAs(Server.MapPath("propertyimages/" + StrFileName));
                Label3.Text = "<font color='green' size='2'>Your file " + StrFileName + " of type " + StrFileType + " and size " + IntFileSize.ToString() + " bytes was uploaded successfully</font>";
                pi.p_image2 = StrFileName;
            }
        }
        if (p_image3.PostedFile != null) //Checking for valid file
        {

            // Since the PostedFile.FileNameFileName gives the entire path we use Substring function to rip of the filename alone.
            string StrFileName = p_id + "c.jpg";
            string StrFileType = p_image3.PostedFile.ContentType;
            int IntFileSize = p_image3.PostedFile.ContentLength;
            //Checking for the length of the file. If length is 0 then file is not uploaded.
            if (IntFileSize <= 0)
                Label4.Text = " <font color='Red' size='2'>Uploading of file " + StrFileName + " failed </font>";
            else
            {
                p_image3.PostedFile.SaveAs(Server.MapPath("propertyimages/" + StrFileName));
                Label4.Text = "<font color='green' size='2'>Your file " + StrFileName + " of type " + StrFileType + " and size " + IntFileSize.ToString() + " bytes was uploaded successfully</font>";
                pi.p_image3 = StrFileName;
            }
        }
        if (p_image4.PostedFile != null) //Checking for valid file
        {

            // Since the PostedFile.FileNameFileName gives the entire path we use Substring function to rip of the filename alone.
            string StrFileName = p_id + "d.jpg";
            string StrFileType = p_image4.PostedFile.ContentType;
            int IntFileSize = p_image4.PostedFile.ContentLength;
            //Checking for the length of the file. If length is 0 then file is not uploaded.
            if (IntFileSize <= 0)
                Label5.Text = " <font color='Red' size='2'>Uploading of file " + StrFileName + " failed </font>";
            else
            {
                p_image4.PostedFile.SaveAs(Server.MapPath("propertyimages/" + StrFileName));
                Label5.Text = "<font color='green' size='2'>Your file " + StrFileName + " of type " + StrFileType + " and size " + IntFileSize.ToString() + " bytes was uploaded successfully</font>";
                pi.p_image4 = StrFileName;
            }
        }
        if (p_image5.PostedFile != null) //Checking for valid file
        {

            // Since the PostedFile.FileNameFileName gives the entire path we use Substring function to rip of the filename alone.
            string StrFileName = p_id + "e.jpg";
            string StrFileType = p_image5.PostedFile.ContentType;
            int IntFileSize = p_image5.PostedFile.ContentLength;
            //Checking for the length of the file. If length is 0 then file is not uploaded.
            if (IntFileSize <= 0 || IntFileSize>300000)
                Label6.Text = " <font color='Red' size='2'>Uploading of file " + StrFileName + " failed </font>";
            else
            {
                p_image5.PostedFile.SaveAs(Server.MapPath("propertyimages/" + StrFileName));
                Label6.Text = "<font color='green' size='2'>Your file " + StrFileName + " of type " + StrFileType + " and size " + IntFileSize.ToString() + " bytes was uploaded successfully</font>";
                pi.p_image5 = StrFileName;
            }
        }

        obj_property.UpdatePropertyPhoto(pi);
        Image1.ImageUrl = "propertyimages/" + pi.p_image;
        Image2.ImageUrl = "propertyimages/" + pi.p_image1;
        Image3.ImageUrl = "propertyimages/" + pi.p_image2;
        Image4.ImageUrl = "propertyimages/" + pi.p_image3;
        Image5.ImageUrl = "propertyimages/" + pi.p_image4;
        Image6.ImageUrl = "propertyimages/" + pi.p_image5;
        
    }
}
