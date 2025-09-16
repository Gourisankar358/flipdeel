using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;using System.Configuration;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace purushottamecommerce.Admin
{
    public partial class Banner2 : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        protected void BindGrid()
        {
            DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select id,  '../ProductImg/'+files as filename, entry_date, link,cat from banner2 order by id desc"));
            if (dataSet.Tables[0].Rows.Count <= 0)
            {
                this.grdview_menutype.DataSource = null;
                this.grdview_menutype.DataBind();
                return;
            }
            this.grdview_menutype.DataSource = dataSet.Tables[0];
            this.grdview_menutype.DataBind();
        }

        //protected void btndel_click(object sender, EventArgs e)
        //{
        //    LinkButton linkButton = (LinkButton)sender;
        //    SqlCommand sqlCommand = new SqlCommand(string.Concat("delete from banner2 where id=", linkButton.CommandArgument), this.conn);
        //    this.conn.Open();
        //    int num = sqlCommand.ExecuteNonQuery();
        //    this.conn.Close();
        //    if (num > 0)
        //    {
        //        base.Response.Write("<script>alert('Record Deleted Successfully');</script>");
        //        this.BindGrid();
        //    }
        //}

        protected void btnedit_click(object sender, EventArgs e)
        {
            string commandArgument = ((LinkButton)sender).CommandArgument;
            this.ViewState["id"] = commandArgument;
            SqlCommand sqlCommand = new SqlCommand(string.Concat("select * from banner2 where id='", this.ViewState["id"], "'"));
            DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
            if (dataSet.Tables[0].Rows.Count > 0)
            {
                this.txt1.Text = dataSet.Tables[0].Rows[0]["link"].ToString();

            }
        }

        [ScriptMethod]
        [WebMethod]
        public static List<string> GetCompletionList(string prefixText, int count)
        {
            List<string> strs;
            using (SqlConnection sqlConnection = new SqlConnection())
            {
                sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;
                using (SqlCommand sqlCommand = new SqlCommand())
                {
                    sqlCommand.CommandText = "select product_code from product_details where   product_code like @Search + '%'";
                    sqlCommand.Parameters.AddWithValue("@Search", prefixText);
                    sqlCommand.Connection = sqlConnection;
                    sqlConnection.Open();
                    List<string> strs1 = new List<string>();
                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            strs1.Add(sqlDataReader["product_code"].ToString());
                        }
                    }
                    sqlConnection.Close();
                    strs = strs1;
                }
            }
            return strs;
        }

        protected void grdview_menutype_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            this.grdview_menutype.PageIndex = e.NewPageIndex;
            this.BindGrid();
        }


       







        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["filogin"] == null)
            {
                Response.Redirect("../Login/index.html");


            }
           
            if (!base.IsPostBack)
            {
                this.ViewState["id"] = "";
               
                this.BindGrid();
        
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }

        protected void btndel_click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;

            string a = btn.CommandArgument.ToString();


            SqlCommand cdmdel = new SqlCommand("delete from banner2 where id='"+a+"'");
            clsDataElements.SelectStatement_passing_sqlcmd(cdmdel);


            showmessage("Deleted Successfully");
            BindGrid();
          
        }


        protected void sub_menu_Click(object sender, EventArgs e)
        {



        






            byte[] numArray;
            byte[] numArray1;
            try
            {
                if (this.ViewState["id"] != null && this.ViewState["id"] != "")
                {
                    if (this.FileUpload1_form.HasFile == true)
                    {

                        System.Drawing.Image img = System.Drawing.Image.FromStream(FileUpload1_form.PostedFile.InputStream);
                        int height = img.Height;
                        int width = img.Width;

                        if (width != 1280 || height != 427)
                        {

                            showmessage("size should be 1280px X 427px");

                            return;


                        }




                    }




                    this.conn.Open();
                    object[] objArray = new object[] { "update banner2 set link='", this.txt1.Text.Trim(), "' where id='", this.ViewState["id"], "'" };
                    SqlCommand sqlCommand = new SqlCommand(string.Concat(objArray), this.conn);
                    sqlCommand.ExecuteNonQuery();
                    if (this.FileUpload1_form.HasFile)
                    {
                        string extension = "";
                        string str = "";
                        string str1 = "";
                        extension = Path.GetExtension(this.FileUpload1_form.FileName);
                        DateTime now = DateTime.Now;
                        str = string.Concat(now.ToString("yyyyMMdd_HHmmssffff"), extension);
                        str1 = string.Concat("../ProductImg/", str);
                        this.FileUpload1_form.SaveAs(base.MapPath(str1));
                        using (BinaryReader binaryReader = new BinaryReader(this.FileUpload1_form.PostedFile.InputStream))
                        {
                            numArray1 = binaryReader.ReadBytes(this.FileUpload1_form.PostedFile.ContentLength);
                        }
                        string str2 = string.Concat("update banner2 set  files=@files,filename=@filename where id='", this.ViewState["id"], "'");
                        using (SqlCommand sqlCommand1 = new SqlCommand(str2, this.conn))
                        {
                            sqlCommand1.Parameters.AddWithValue("@files", str);
                            sqlCommand1.Parameters.AddWithValue("@filename", numArray1);
                            sqlCommand1.ExecuteNonQuery();
                            this.conn.Close();
                        }
                    }
                    this.conn.Close();
                    this.ViewState["id"] = "";
                    this.showmessage("Record updated successfully");
                }
               
                else
                {
                    if (!this.FileUpload1_form.HasFile)
                    {
                        ScriptManager.RegisterStartupScript(this, base.GetType(), "alert", "alert('Please choose an image to upload !');window.location ='Banner2.aspx';", true);
                        this.FileUpload1_form.Focus();
                        return;
                    }
                    //DataTable dt = new DataTable();


                    //SqlDataAdapter da = new SqlDataAdapter("select * from banner2", conn);

                    //da.Fill(dt);


                    //if (dt.Rows.Count > 0)
                    //{

                    //    showmessage("Banner image   already exists.Please edit and update it.");

                    //    return;



                    //}


                    System.Drawing.Image img = System.Drawing.Image.FromStream(FileUpload1_form.PostedFile.InputStream);
                    int height = img.Height;
                    int width = img.Width;


                    if (width != 1280 || height != 427)
                    {

                        showmessage("size should be 1280px X 427px");

                        return;


                    }

                



                    this.conn.Open();
                    string extension1 = "";
                    string str3 = "";
                    string str4 = "";
                    if (this.FileUpload1_form.HasFile)
                    {
                        extension1 = Path.GetExtension(this.FileUpload1_form.FileName);
                        DateTime dateTime = DateTime.Now;
                        str3 = string.Concat(dateTime.ToString("yyyyMMdd_HHmmssffff"), extension1);
                        str4 = string.Concat("../ProductImg/", str3);
                        this.FileUpload1_form.SaveAs(base.MapPath(str4));
                    }
                    using (BinaryReader binaryReader1 = new BinaryReader(this.FileUpload1_form.PostedFile.InputStream))
                    {
                        numArray = binaryReader1.ReadBytes(this.FileUpload1_form.PostedFile.ContentLength);
                    }
                    DateTime universalTime = DateTime.Now.ToUniversalTime();
                    DateTime dateTime1 = TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
                    using (SqlCommand sqlCommand2 = new SqlCommand("INSERT INTO banner2 (cat,files,filename,entry_date,link) VALUES('',@files, @filename, @entry_date, @status)", this.conn))
                    {
                        sqlCommand2.Parameters.AddWithValue("@files", str3);
                        sqlCommand2.Parameters.AddWithValue("@filename", numArray);
                        SqlParameterCollection parameters = sqlCommand2.Parameters;
                        DateTime dateTime2 = Convert.ToDateTime(dateTime1);
                        parameters.AddWithValue("@entry_date", dateTime2.ToString("dd-MMM-yyyy"));
                        sqlCommand2.Parameters.AddWithValue("@status", this.txt1.Text.Trim());
                        sqlCommand2.ExecuteNonQuery();
                        this.conn.Close();
                        this.showmessage("Record inserted successfully");
                    }
                }
                this.BindGrid();
               
                this.txt1.Text = "";
            
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                ScriptManager.RegisterStartupScript(this, base.GetType(), "alert", string.Concat("alert('", exception.Message, "');"), true);
            }
        }

















    }
}