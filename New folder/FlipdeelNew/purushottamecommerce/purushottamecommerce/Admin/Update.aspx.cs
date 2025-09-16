using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace purushottamecommerce.Admin
{
    public partial class Update : System.Web.UI.Page
    {
        static string LoginID;
        CLSBAL balobj = new CLSBAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {



                    SqlCommand cmdupdate = new SqlCommand("update batchhits set hitcount=hitcount+1");
                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdupdate);

                    SqlCommand cmd48 = new SqlCommand("select top 1 hitcount from batchhits order by id desc");

                    DataSet ds48 = clsDataElements.SelectStatement_passing_sqlcmd(cmd48);
                    lblBatch.Text = ds48.Tables[0].Rows[0]["hitcount"].ToString();






                    SqlCommand cmd = new SqlCommand("select top 1 convert(varchar,date,106) as date from clickdate order by id desc");

                    DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        txtLast.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["date"]).ToString("dd-MMM-yyyy");



                            txtCurrent.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["date"]).AddMonths(1).ToString("dd-MMM-yyyy");

                     




                    }



                }
                catch (Exception ex)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Error occur : " + ex.Message.ToString() + "'); window.location='index.aspx';", true);
                }
            }
        }


        private void showmessage(string message)
        {
            string cleanmessage = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", "alert('" + cleanmessage + "');", true);
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {


                DateTime serverTime = DateTime.Now;

                DateTime utcTime = serverTime.ToUniversalTime();



                TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);

                string d = Convert.ToDateTime(txtCurrent.Text.Trim()).ToString("dd-MMM-yyyy");

                string a = Convert.ToDateTime(txtCurrent.Text.Trim()).AddDays(-1).ToString("dd-MMM-yyyy");
                string b = Convert.ToDateTime(txtLast.Text.Trim()).ToString("dd-MMM-yyyy");


                DateTime dt1 = Convert.ToDateTime(localTime);
                DateTime dt2 = Convert.ToDateTime(txtCurrent.Text.Trim());

                if (dt1 < dt2)
                {
                    showmessage("The clicking date has not reached yet. You can't update now.");
                    txtCurrent.Focus();
                    return;


                }


                SqlCommand cmdcheck = new SqlCommand("select batchid from datetupdate1 where batchid='" + lblBatch.Text.Trim() + "'");
                DataSet dscheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck);

                if (dscheck.Tables[0].Rows.Count == 0)
                {
                    SqlCommand cmdupdate = new SqlCommand("update1");
                    cmdupdate.CommandType = CommandType.StoredProcedure;

                    cmdupdate.Parameters.AddWithValue("@fromdate", Convert.ToDateTime(b));
                    cmdupdate.Parameters.AddWithValue("@todate", Convert.ToDateTime(a));


                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdupdate);



                    SqlCommand cmdin2 = new SqlCommand("insert into datetupdate1(batchid) values('" + lblBatch.Text.Trim() + "')");

                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);

                }



                SqlCommand cmdin = new SqlCommand("insert into clickdate(date) values('" + Convert.ToDateTime(txtCurrent.Text).ToString("dd-MMM-yyyy") + "')");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);

                SqlCommand cmd = new SqlCommand("select top 1 convert(varchar,date,106) as date from clickdate order by id desc");

                DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    txtLast.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["date"]).ToString("dd-MMM-yyyy");




                    txtCurrent.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["date"]).AddMonths(1).ToString("dd-MMM-yyyy");

                }



                ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Updated Successfully');window.location='MonthlyUpdate.aspx';", true);


            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Oops!! Error occured in update : " + ex.Message.ToString() + "');", true);
            }



        }

    }
}