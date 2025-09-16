using System;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Web.Services;
using System.Data.SqlClient;
using System.Collections.Generic;



namespace purushottamecommerce.Admin
{
    public partial class BenList : System.Web.UI.Page
    {
        CLSBAL balobj = new CLSBAL();
        protected void Page_Load(object sender, EventArgs e)
        {


    


            if (!IsPostBack)
            {
                BindGrid();
            }
        }
        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            BindGrid();
        }



        private void BindGrid()
        {
            try
            {

                string query = "select * from ben where 1=1";



                query += "  order by id desc";
                SqlCommand cmd = new SqlCommand(query);
                DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    GridView1.DataSource = ds.Tables[0];
                    GridView1.DataBind();







                }
                else
                {
                    GridView1.DataSource = null;
                    GridView1.DataBind();

                }






            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Oops!! Error occured : " + ex.Message.ToString() + "');", true);
            }
        }


        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCompletionList(string prefixText, int count)
        {
            using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;

                using (SqlCommand com = new SqlCommand())
                {
                    com.CommandText = "select distinct assid from tbl_associatemaster where " + "assid like @Search + '%'";

                    com.Parameters.AddWithValue("@Search", prefixText);
                    com.Connection = conn;
                    conn.Open();
                    List<string> countryNames = new List<string>();
                    using (SqlDataReader sdr = com.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            countryNames.Add(sdr["assid"].ToString());
                        }
                    }
                    conn.Close();
                    return countryNames;


                }

            }

        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCompletionList2(string prefixText, int count)
        {
            using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;

                using (SqlCommand com = new SqlCommand())
                {
                    com.CommandText = "select distinct product_name from TBL_Product where " + "product_name like @Search + '%'";

                    com.Parameters.AddWithValue("@Search", prefixText);
                    com.Connection = conn;
                    conn.Open();
                    List<string> countryNames = new List<string>();
                    using (SqlDataReader sdr = com.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            countryNames.Add(sdr["product_name"].ToString());
                        }
                    }
                    conn.Close();
                    return countryNames;


                }

            }

        }


        private void showmessage(string message)
        {
            string cleanmessage = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", "alert('" + cleanmessage + "');", true);
        }

        protected void btn_serch_Click(object sender, EventArgs e)
        {
            try
            {





                BindGrid();







            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Oops!! Error occured : " + ex.Message.ToString() + "');", true);
            }

        }


        protected void btn_reset_Click(object sender, EventArgs e)
        {

            Response.Redirect("BenList.aspx");



        }



        protected void btnDel_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            GridViewRow gr = (GridViewRow)btn.NamingContainer;

            Label lblId = (Label)gr.FindControl("lblId");

            SqlCommand cmddel = new SqlCommand("delete from ben where id='" + lblId.Text + "'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmddel);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Deleted successfully');window.location='BenList.aspx';", true);



        }


    }
}