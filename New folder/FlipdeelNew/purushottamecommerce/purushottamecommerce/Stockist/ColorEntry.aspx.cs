using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;

using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace purushottamecommerce.Stock
{
    public partial class ColorEntry : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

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
                    sqlCommand.CommandText = "select product_name from product_details where operatorid='" +HttpContext.Current.Request.Cookies["fslogin"].Value.ToString() + "' and  product_name like @Search + '%'";
                    sqlCommand.Parameters.AddWithValue("@Search", prefixText);
                    sqlCommand.Connection = sqlConnection;
                    sqlConnection.Open();
                    List<string> strs1 = new List<string>();
                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            strs1.Add(sqlDataReader["product_name"].ToString());
                        }
                    }
                    sqlConnection.Close();
                    strs = strs1;
                }
            }
            return strs;
        }



        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["fslogin"] == null)
            {
                Response.Redirect("../Login/index.html");


            }
           
            if (!base.IsPostBack)
            {
                this.ViewState["id"] = "";
                ddlColor.Items.Insert(0, "Select Color");
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(new SqlCommand("update batchhits set hitcount=hitcount+1"));
                DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select hitcount from batchhits"));
                if (dataSet.Tables[0].Rows.Count > 0)
                {
                    this.lblBatch.Text = dataSet.Tables[0].Rows[0]["hitcount"].ToString();
                }
         
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }



        protected void sub_menu_Click(object sender, EventArgs e)
        {


            if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat("select * from procolor2 where isnull(batchid,'')='", this.lblBatch.Text.Trim(), "'"))).Tables[0].Rows.Count == 0)
            {
                if (txt1.Text.Trim() == "")
                {

                    showmessage("Please write product name");

                    txt1.Focus();
                    return;

                }

                SqlCommand cmd = new SqlCommand("select * from product_details where operatorid='" + Request.Cookies["fslogin"].Value.ToString() + "' and upper(product_name)='" + txt1.Text.Trim().ToString().ToUpper() + "'");

                DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);


                if (ds.Tables[0].Rows.Count == 0)
                {


                    showmessage("Please write valid product name");

                    txt1.Focus();
                    return;


                }
                SqlCommand cmd2 = new SqlCommand("select * from procolor2 where operatorid='" + Request.Cookies["fslogin"].Value.ToString() + "' and upper(proname)='" + txt1.Text.Trim().ToString().ToUpper() + "' and upper(color)='" + ddlColor.SelectedItem.Text.ToString().ToUpper() + "'");

                DataSet ds2 = clsDataElements.SelectStatement_passing_sqlcmd(cmd2);


                if (ds2.Tables[0].Rows.Count> 0)
                {


                    showmessage("Image for this color for this product already exists. Delete and upload it again.");

                    txt1.Focus();
                    return;


                }

                if (ddlColor.SelectedItem.Text == "Select Color")
                {

                    showmessage("Please select color");

                    ddlColor.Focus();
                    return;

                }

                if (Upload1.HasFile == false)
                {

                    showmessage("Please upload image");

                    Upload1.Focus();
                    return;

                }

                if (Upload1.HasFile == true)
                {

                    System.Drawing.Image img = System.Drawing.Image.FromStream(Upload1.PostedFile.InputStream);
                    int height = img.Height;
                    int width = img.Width;

                    if (width != 295 || height != 246)
                    {

                        showmessage("Image size should be 295px X 246px");

                        return;


                    }



                }


                DateTime serverTime = DateTime.Now;

                DateTime utcTime = serverTime.ToUniversalTime();

                // convert it to Utc using timezone setting of server computer

                TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);



                string extension1 = "";
                string str3 = "";
                string str4 = "";
                if (this.Upload1.HasFile)
                {
                    extension1 = Path.GetExtension(this.Upload1.FileName);
                    DateTime dateTime = DateTime.Now;
                    str3 = string.Concat(dateTime.ToString("yyyyMMdd_HHmmssffff"), extension1);
                    str4 = string.Concat("../ProductImg/", str3);
                    this.Upload1.SaveAs(base.MapPath(str4));
                }


                SqlCommand cmdname = new SqlCommand("select name from seller where mobileno='" + Request.Cookies["fslogin"].Value.ToString() + "'");

                DataSet dsname = clsDataElements.SelectStatement_passing_sqlcmd(cmdname);






                SqlCommand cmdin = new SqlCommand("insert into procolor2(color,proname,filename,operatorid,entrydate,batchid,opname) values('" + ddlColor.SelectedItem.Text + "','" + txt1.Text.Trim() + "','" + str3.ToString() + "','" + Request.Cookies["fslogin"].Value.ToString() + "','" + Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy hh:mm:ss tt") + "','" + lblBatch.Text.Trim() + "','"+dsname.Tables[0].Rows[0]["name"].ToString()+"')");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);

      
            }

            ScriptManager.RegisterStartupScript(this, base.GetType(), "alert", "alert('Record Entered Successfully.');window.location ='ColorEntry.aspx';", true);


        }





        protected void txt1_TextChanged(object sender, EventArgs e)
        {
            ddlColor.Items.Clear();

            SqlCommand cmdcolor = new SqlCommand("select * from procolor where upper(proname)='" + txt1.Text.Trim().ToString().ToUpper() + "' and operatorid='" + Request.Cookies["fslogin"].Value.ToString() + "'");

            DataSet dscolor = clsDataElements.SelectStatement_passing_sqlcmd(cmdcolor);


            if (dscolor.Tables[0].Rows.Count > 0)
            {

                ddlColor.DataSource = dscolor.Tables[0];
                ddlColor.DataTextField = "color";
                ddlColor.DataValueField = "color";
                ddlColor.DataBind();

            }


            else
            {


                ddlColor.DataSource =null;
                ddlColor.DataBind();
            }
            ddlColor.Items.Insert(0, "Select Color");

        }

















    }
}