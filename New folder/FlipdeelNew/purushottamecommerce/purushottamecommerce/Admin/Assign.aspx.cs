using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Configuration;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Net;
using System.Net.Mail;
namespace purushottamecommerce.Admin
{
    public partial class Assign : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        private DataSet ds;

        private SqlDataAdapter da;

        private SqlCommand cmd;

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!base.IsPostBack)
            {
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(new SqlCommand("update batchhits set hitcount=hitcount+1"));
                DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select top 1 hitcount from batchhits order by id desc"));
                this.lblBatch.Text = dataSet.Tables[0].Rows[0]["hitcount"].ToString();
    


            }
        }


        protected void txtSpId_TextChanged(object sender, EventArgs e)
        {
            SqlCommand sqlCommand = new SqlCommand(string.Concat("select name from  cof where assid='", this.txtSpId.Text.Trim(), "'"));
            DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
            if (dataSet.Tables[0].Rows.Count <= 0)
            {
                this.txtSpName.Text = "";
                return;
            }
            this.txtSpName.Text = dataSet.Tables[0].Rows[0]["name"].ToString();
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
                    sqlCommand.CommandText = "select assid from cof where   assid like @Search + '%'";
                    sqlCommand.Parameters.AddWithValue("@Search", prefixText);
                    sqlCommand.Connection = sqlConnection;
                    sqlConnection.Open();
                    List<string> strs1 = new List<string>();
                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            strs1.Add(sqlDataReader["assid"].ToString());
                        }
                    }
                    sqlConnection.Close();
                    strs = strs1;
                }
            }
            return strs;
        }
        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }

        protected void sub_menu_Click(object sender, EventArgs e)
        {

            SqlCommand cmd = new SqlCommand("select * from assign where isnull(batchid,'')='"+lblBatch.Text.Trim()+"'");

            DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

            if(ds.Tables[0].Rows.Count==0)
            {


                if (this.txtNo.Text.Trim() == "")
                {
                    this.showmessage("Please write no. of coupons");
                    this.txtNo.Focus();
                    return;
                }


                if (this.txtPer.Text.Trim() == "")
                {
                    this.showmessage("Please write percentage");
                    this.txtPer.Focus();
                    return;
                }

                            SqlCommand cmd2 = new SqlCommand("select count(id) as count from coupon where per='"+txtPer.Text.Trim()+"' and assignid=''");

            DataSet ds2 = clsDataElements.SelectStatement_passing_sqlcmd(cmd2);

            if (Convert.ToInt32(ds2.Tables[0].Rows[0]["count"]) < Convert.ToInt32(txtNo.Text.Trim()))
            {
                this.showmessage("Total no. of unassigned coupons for percentage "+txtPer.Text.Trim()+" is "+Convert.ToInt32(ds2.Tables[0].Rows[0]["count"])+".You can not assign more than that. For that you have to create new coupons.");
                this.txtNo.Focus();
                return;

            }



                if (this.txtSpId.Text.Trim() == "")
                {
                    this.showmessage("Please write  id");
                    this.txtSpId.Focus();
                    return;
                }
                if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat("select assid from  cof where assid='", this.txtSpId.Text.Trim(), "'"))).Tables[0].Rows.Count == 0)
                {
                    this.showmessage("Please write valid  id");
                    this.txtSpId.Focus();
                    return;
                }




                SqlCommand cmdsel = new SqlCommand("select isnull(status,'') as status from cof where assid='" + txtSpId.Text.Trim() + "'");

                DataSet dssel = clsDataElements.SelectStatement_passing_sqlcmd(cmdsel);

                if (dssel.Tables[0].Rows[0]["status"].ToString().ToUpper() != "ACTIVE")
                {


                    this.showmessage("This   id is not active");
                    this.txtSpId.Focus();
                    return;


                }
                DateTime universalTime = DateTime.Now.ToUniversalTime();
                DateTime dateTime = TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));

                SqlCommand cmdin = new SqlCommand("insert into assign(no,per,assid,date,batchid) values('" + txtNo.Text.Trim() + "','"+txtPer.Text.Trim()+"','"+txtSpId.Text.Trim()+"','"+Convert.ToDateTime(dateTime).ToString("dd-MMM-yyyy hh:mm:ss tt")+"','"+lblBatch.Text.Trim()+"')");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);




                SqlCommand cmd4= new SqlCommand("select top "+txtNo.Text.Trim()+" * from coupon where per='" + txtPer.Text.Trim() + "' and assignid='' order by id");

                DataSet ds4 = clsDataElements.SelectStatement_passing_sqlcmd(cmd4);






        
                for (int i = 0; i < Convert.ToInt32(ds4.Tables[0].Rows.Count); i++)
                {

                    SqlCommand cmdup = new SqlCommand("update coupon set assignid='"+txtSpId.Text.Trim()+"' where no='"+ds4.Tables[0].Rows[i]["no"].ToString()+"'");

                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup);

                }



     
                        }
                     



                            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Record Inserted Successfully');window.location ='Assign.aspx';", true);
              


        }










    }
}