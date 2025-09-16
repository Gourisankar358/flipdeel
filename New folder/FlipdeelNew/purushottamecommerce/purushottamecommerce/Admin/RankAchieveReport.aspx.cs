using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;


namespace Credimond.Admin
{
    public partial class RankAchieveReport : System.Web.UI.Page
    {



        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminID"] == null || Session["AdminID"].ToString() == "")
            {

                Response.Redirect("../Login/Index.html");

            }

            else
            {

                if (!IsPostBack)
                {

   

                    bindgrid();
       


                }

            }
        }


        public void bindgrid()
        {

            string query = "select a.*,l.name from rankachieve a inner join cof l on a.assid=l.assid where a.assid<>'99999'";

            if (txt_id.Text.Trim()!="")
            {

                query += " and a.assid='" + txt_id.Text.Trim() + "'";
    
            }

            if (txtName.Text.Trim() != "")
            {

                query += " and l.name='" + txtName.Text.Trim() + "'";

            }


            if (txtFrom.Text.Trim() != "" && txtTo.Text.Trim() != "")
            {

                query += " and (cast(a.date as date) between '" + Convert.ToDateTime(txtFrom.Text).ToString("dd-MMM-yyyy") + "' and '" + Convert.ToDateTime(txtTo.Text).ToString("dd-MMM-yyyy") + "')";

            }


            query += " order by a.id desc";


            SqlCommand cmd = new SqlCommand(query);

            DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);
            if (ds.Tables[0].Rows.Count > 0)
            {

                grid1.DataSource = ds.Tables[0];
                grid1.DataBind();

     

            }
            else
            {

                grid1.DataSource = null;
                grid1.DataBind();
                showmessage("No records found");
            }

        }

        private void showmessage(string message)
        {
            string cleanmessage = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", "alert('" + cleanmessage + "');", true);
        }


        protected void btnEd_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            GridViewRow gr = (GridViewRow)btn.NamingContainer;

            Label lblId = (Label)gr.FindControl("lblId");

            SqlCommand cmddel = new SqlCommand("update distributor set status='INACTIVE' where id='"+lblId.Text+"'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmddel);

            ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Update successfully');window.location='DistributerList.aspx';", true);



        }
        protected void btnDel_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            GridViewRow gr = (GridViewRow)btn.NamingContainer;

            Label lblId = (Label)gr.FindControl("lblId");

            SqlCommand cmddel = new SqlCommand("update distributor set status='ACTIVE' where id='" + lblId.Text + "'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmddel);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Update successfully');window.location='DistributerList.aspx';", true);



        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
    


            bindgrid();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {

            Response.Redirect("RankAchieveReport.aspx");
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
                    com.CommandText = "select assid from tbl_associatemaster where  " + " assid like @Search + '%'";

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
                    com.CommandText = "select distinct name from tbl_associatemaster where  " + " name like @Search + '%'";

                    com.Parameters.AddWithValue("@Search", prefixText);
                    com.Connection = conn;
                    conn.Open();
                    List<string> countryNames = new List<string>();
                    using (SqlDataReader sdr = com.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            countryNames.Add(sdr["name"].ToString());
                        }
                    }
                    conn.Close();
                    return countryNames;


                }

            }

        }




    }
}