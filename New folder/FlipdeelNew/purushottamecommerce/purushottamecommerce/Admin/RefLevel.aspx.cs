using System;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
namespace purushottamecommerce.Admin
{
    public partial class RefLevel : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        private DataSet ds;

        private SqlDataAdapter da;

        private SqlCommand cmd;
    



        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["filogin"] == null)
            {
                Response.Redirect("../Login/index.html");


            }
            if (!base.IsPostBack)
            {

                SqlCommand cmdtop = new SqlCommand("select top 1 * from levinc order by id desc");

                DataSet dstop = clsDataElements.SelectStatement_passing_sqlcmd(cmdtop);


                if (dstop.Tables[0].Rows.Count > 0)
                {
                    txt1.Text = dstop.Tables[0].Rows[0]["lev1"].ToString();

                    txt2.Text = dstop.Tables[0].Rows[0]["lev2"].ToString();

                    txt3.Text = dstop.Tables[0].Rows[0]["lev3"].ToString();

                    txt4.Text = dstop.Tables[0].Rows[0]["lev4"].ToString();

                    txt5.Text = dstop.Tables[0].Rows[0]["lev5"].ToString();

                    txt6.Text = dstop.Tables[0].Rows[0]["lev6"].ToString();

                    txt7.Text = dstop.Tables[0].Rows[0]["lev7"].ToString();

                    txt8.Text = dstop.Tables[0].Rows[0]["lev8"].ToString();


                    txt9.Text = dstop.Tables[0].Rows[0]["lev9"].ToString();

                    txt10.Text = dstop.Tables[0].Rows[0]["lev10"].ToString();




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



            if (txt1.Text.Trim() == "")
            {
                showmessage("Please write level 1  percentage");
                txt1.Focus();
                return;


            }

            if (txt2.Text.Trim() == "")
            {
                showmessage("Please write level 2  percentage");
                txt2.Focus();
                return;


            }


            if (txt3.Text.Trim() == "")
            {
                showmessage("Please write level 3  percentage");
                txt3.Focus();
                return;


            }
            if (txt4.Text.Trim() == "")
            {
                showmessage("Please write level 4  percentage");
                txt4.Focus();
                return;


            }


            if (txt5.Text.Trim() == "")
            {
                showmessage("Please write level 5  percentage");
                txt5.Focus();
                return;


            }
            if (txt6.Text.Trim() == "")
            {
                showmessage("Please write level 6  percentage");
                txt6.Focus();
                return;


            }

            if (txt7.Text.Trim() == "")
            {
                showmessage("Please write level 7  percentage");
                txt7.Focus();
                return;


            }

            if (txt8.Text.Trim() == "")
            {
                showmessage("Please write level 8  percentage");
                txt8.Focus();
                return;


            }

            if (txt9.Text.Trim() == "")
            {
                showmessage("Please write level 9  percentage");
                txt9.Focus();
                return;


            }

            if (txt10.Text.Trim() == "")
            {
                showmessage("Please write level 10  percentage");
                txt10.Focus();
                return;


            }

            DateTime serverTime = DateTime.Now;

            DateTime utcTime = serverTime.ToUniversalTime();

            // convert it to Utc using timezone setting of server computer

            TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);





            SqlCommand cmdup = new SqlCommand("insert into levinc(lev1,lev2,lev3,lev4,lev5,lev6,lev7,lev8,lev9,lev10,date) values('" + txt1.Text.Trim() + "','" + txt2.Text.Trim() + "','" + txt3.Text.Trim() + "','" + txt4.Text.Trim() + "','" + txt5.Text.Trim() + "','" + txt6.Text.Trim() + "','" + txt7.Text.Trim() + "','" + txt8.Text.Trim() + "','" + txt9.Text.Trim() + "','" + txt10.Text.Trim() + "','"+Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy hh:mm:ss tt")+"')");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup);


            showmessage("Updated Successfully");
            SqlCommand cmdtop = new SqlCommand("select top 1 * from levinc order by id desc");

            DataSet dstop = clsDataElements.SelectStatement_passing_sqlcmd(cmdtop);


            if (dstop.Tables[0].Rows.Count > 0)
            {
                txt1.Text = dstop.Tables[0].Rows[0]["lev1"].ToString();

                txt2.Text = dstop.Tables[0].Rows[0]["lev2"].ToString();

                txt3.Text = dstop.Tables[0].Rows[0]["lev3"].ToString();

                txt4.Text = dstop.Tables[0].Rows[0]["lev4"].ToString();

                txt5.Text = dstop.Tables[0].Rows[0]["lev5"].ToString();

                txt6.Text = dstop.Tables[0].Rows[0]["lev6"].ToString();

                txt7.Text = dstop.Tables[0].Rows[0]["lev7"].ToString();

                txt8.Text = dstop.Tables[0].Rows[0]["lev8"].ToString();


                txt9.Text = dstop.Tables[0].Rows[0]["lev9"].ToString();

                txt10.Text = dstop.Tables[0].Rows[0]["lev10"].ToString();




            }


        }


















    }
}