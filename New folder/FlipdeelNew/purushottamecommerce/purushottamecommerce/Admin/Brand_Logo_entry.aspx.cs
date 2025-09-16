using System;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace purushottamecommerce.Admin
{
    public partial class Brand_Logo_entry : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        protected void BindGrid()
        {
            if (this.conn.State == ConnectionState.Closed)
            {
                this.conn.Open();
            }
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("select id,  '../ProductImg/'+files as filename, entry_date, status from brandlogo_image order by id desc", this.conn);
            DataSet dataSet = new DataSet();
            sqlDataAdapter.Fill(dataSet);
            this.grdview_menutype.DataSource = dataSet;
            this.grdview_menutype.DataBind();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            byte[] numArray;
            try
            {
                if (!this.FileUpload1_form.HasFile)
                {
                    ScriptManager.RegisterStartupScript(this, base.GetType(), "alert", "alert('Please choose an image to upload !');window.location ='Brand_Logo_entry.aspx';", true);
                    this.FileUpload1_form.Focus();
                }
                else
                {
                    this.conn.Open();
                    string extension = "";
                    string str = "";
                    string str1 = "";
                    if (this.FileUpload1_form.HasFile)
                    {
                        extension = Path.GetExtension(this.FileUpload1_form.FileName);
                        DateTime now = DateTime.Now;
                        str = string.Concat(now.ToString("yyyyMMdd_HHmmssffff"), extension);
                        str1 = string.Concat("../ProductImg/", str);
                        this.FileUpload1_form.SaveAs(base.MapPath(str1));
                    }
                    using (BinaryReader binaryReader = new BinaryReader(this.FileUpload1_form.PostedFile.InputStream))
                    {
                        numArray = binaryReader.ReadBytes(this.FileUpload1_form.PostedFile.ContentLength);
                    }
                    DateTime universalTime = DateTime.Now.ToUniversalTime();
                    DateTime dateTime = TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
                    using (SqlCommand sqlCommand = new SqlCommand("INSERT INTO brandlogo_image (files,filename,entry_date,status) VALUES(@files, @filename, @entry_date, @status)", this.conn))
                    {
                        sqlCommand.Parameters.AddWithValue("@files", str);
                        sqlCommand.Parameters.AddWithValue("@filename", numArray);
                        SqlParameterCollection parameters = sqlCommand.Parameters;
                        DateTime dateTime1 = Convert.ToDateTime(dateTime);
                        parameters.AddWithValue("@entry_date", dateTime1.ToString("dd-MMM-yyyy"));
                        sqlCommand.Parameters.AddWithValue("@status", "Active");
                        sqlCommand.ExecuteNonQuery();
                        this.conn.Close();
                    }
                    ScriptManager.RegisterStartupScript(this, base.GetType(), "alert", "alert('Brand Logo Upload Successfull');window.location ='Brand_Logo_entry.aspx';", true);
                }
            }
            catch (WebException webException1)
            {
                WebException webException = webException1;
                (new StreamReader(webException.Response.GetResponseStream())).ReadToEnd();
            }
        }

        protected void grdview_menutype_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            this.grdview_menutype.PageIndex = e.NewPageIndex;
            this.BindGrid();
        }

        protected void grdview_menutype_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Label label = (Label)this.grdview_menutype.Rows[e.RowIndex].FindControl("lblsubmenu_id");
            int num = Convert.ToInt32(label.Text);
            SqlCommand sqlCommand = new SqlCommand(string.Concat("delete from brandlogo_image where id=", num), this.conn);
            this.conn.Open();
            int num1 = sqlCommand.ExecuteNonQuery();
            this.conn.Close();
            if (num1 > 0)
            {
                base.Response.Write("<script>alert('Record Deleted Successfully');</script>");
                this.BindGrid();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.Session["AdminID"] == null || this.Session["AdminID"].ToString() == "")
            {
                base.Response.Redirect("../Login/Index.html");
            }
            if (!base.IsPostBack)
            {
                this.BindGrid();
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }
    }
}