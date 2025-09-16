using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

using System.Web.Script.Services;
using System.Web.Services;
namespace purushottamecommerce
{
    public partial class ReferEntry : System.Web.UI.Page
    {




        [ScriptMethod]
        [WebMethod]
        public static List<string> GetCompletionList10(string prefixText, int count)
        {
            List<string> strs;
            using (SqlConnection sqlConnection = new SqlConnection())
            {
                sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;
                using (SqlCommand sqlCommand = new SqlCommand())
                {
                    sqlCommand.CommandText = "(select distinct product_name from product_details where   product_name like @Search + '%') union (select sub_menu  from product_details where   sub_menu like @Search + '%') union (select menu_name  from product_details where   menu_name like @Search + '%') ";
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


            if (!IsPostBack)
            {

                if (Request.QueryString["id"] != null)
                {
                    txtRefMob.Text = Request.QueryString["id"].ToString();

                    if (txtRefMob.Text.Trim() != "")
                    {
                        SqlCommand cmdname = new SqlCommand("select name from cof where assid='" + txtRefMob.Text.Trim() + "'");

                        DataSet dsname = clsDataElements.SelectStatement_passing_sqlcmd(cmdname);

                        if (dsname.Tables[0].Rows.Count > 0)
                        {
                            txtRefName.Text = dsname.Tables[0].Rows[0]["name"].ToString();


                        }
                        else
                        {
                            txtRefName.Text = "";

                        }

                    }
                    else
                    {
                        txtRefName.Text = "";

                    }
                }

                else
                {
                    Response.Redirect("index.aspx");

                }

                SqlCommand cmdupdate = new SqlCommand("update batchhits set hitcount=hitcount+1");
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdupdate);

                SqlCommand cmd48 = new SqlCommand("select top 1 hitcount from batchhits order by id desc");

                DataSet ds48 = clsDataElements.SelectStatement_passing_sqlcmd(cmd48);
                lblBatch.Text = ds48.Tables[0].Rows[0]["hitcount"].ToString();

                SqlCommand cmdr1 = new SqlCommand("select * from submenu where menu_id=5 order by submenu_id desc");

                DataSet dsr1 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr1);

                if (dsr1.Tables[0].Rows.Count > 0)
                {
                    rpt1.DataSource = dsr1.Tables[0];
                    rpt1.DataBind();



                }
                else
                {
                    rpt1.DataSource = null;
                    rpt1.DataBind();





                }


                SqlCommand cmdr2 = new SqlCommand("select * from submenu where menu_id=6 order by submenu_id desc");

                DataSet dsr2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr2);

                if (dsr2.Tables[0].Rows.Count > 0)
                {
                    rpt2.DataSource = dsr2.Tables[0];
                    rpt2.DataBind();



                }
                else
                {
                    rpt2.DataSource = null;
                    rpt2.DataBind();






                }


                SqlCommand cmdr3 = new SqlCommand("select * from submenu where menu_id=7 order by submenu_id desc");

                DataSet dsr3 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr3);

                if (dsr3.Tables[0].Rows.Count > 0)
                {
                    rpt3.DataSource = dsr3.Tables[0];
                    rpt3.DataBind();

                }
                else
                {
                    rpt3.DataSource = null;
                    rpt3.DataBind();

                }




                SqlCommand cmdr4 = new SqlCommand("select * from submenu where menu_id=8 order by submenu_id desc");

                DataSet dsr4 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr4);

                if (dsr4.Tables[0].Rows.Count > 0)
                {
                    rpt4.DataSource = dsr4.Tables[0];
                    rpt4.DataBind();

                }
                else
                {
                    rpt4.DataSource = null;
                    rpt4.DataBind();


                }




                SqlCommand cmdr5 = new SqlCommand("select * from submenu where menu_id=9 order by submenu_id desc");

                DataSet dsr5 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr5);

                if (dsr5.Tables[0].Rows.Count > 0)
                {
                    rpt5.DataSource = dsr5.Tables[0];
                    rpt5.DataBind();

                }
                else
                {
                    rpt5.DataSource = null;
                    rpt5.DataBind();


                }



                SqlCommand cmdr6 = new SqlCommand("select * from submenu where menu_id=10 order by submenu_id desc");

                DataSet dsr6 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr6);

                if (dsr6.Tables[0].Rows.Count > 0)
                {
                    rpt6.DataSource = dsr6.Tables[0];
                    rpt6.DataBind();

                }
                else
                {
                    rpt6.DataSource = null;
                    rpt6.DataBind();

                }






                SqlCommand cmdr7 = new SqlCommand("select * from submenu where menu_id=11 order by submenu_id desc");

                DataSet dsr7 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr7);

                if (dsr7.Tables[0].Rows.Count > 0)
                {
                    rpt7.DataSource = dsr7.Tables[0];
                    rpt7.DataBind();

                }
                else
                {
                    rpt7.DataSource = null;
                    rpt7.DataBind();

                }



                SqlCommand cmdr8 = new SqlCommand("select * from submenu where menu_id=12 order by submenu_id desc");

                DataSet dsr8 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr8);

                if (dsr8.Tables[0].Rows.Count > 0)
                {
                    rpt8.DataSource = dsr8.Tables[0];
                    rpt8.DataBind();

                }
                else
                {
                    rpt8.DataSource = null;
                    rpt8.DataBind();


                }





                SqlCommand cmdr9 = new SqlCommand("select * from submenu where menu_id=13 order by submenu_id desc");

                DataSet dsr9 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr9);

                if (dsr9.Tables[0].Rows.Count > 0)
                {
                    rpt9.DataSource = dsr9.Tables[0];
                    rpt9.DataBind();

                }
                else
                {
                    rpt9.DataSource = null;
                    rpt9.DataBind();


                }



                SqlCommand cmdr10 = new SqlCommand("select * from submenu where menu_id=14 order by submenu_id desc");

                DataSet dsr10 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr10);

                if (dsr10.Tables[0].Rows.Count > 0)
                {
                    rpt10.DataSource = dsr10.Tables[0];
                    rpt10.DataBind();

                }
                else
                {
                    rpt10.DataSource = null;
                    rpt10.DataBind();


                }





                if (Request.Cookies["cus"] == null)
                {


                    div1.Visible = true;
                    div2.Visible = true;





                    div3.Visible = false;
                    div4.Visible = false;







                }

                else
                {
                    div1.Visible = false;
                    div2.Visible = false;





                    div3.Visible = true;
                    div4.Visible = true;







                }

            }

        }
        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }


        protected void bt_click(object sender, EventArgs e)
        {





            SqlCommand cmdnewcheck = new SqlCommand("select batchid from batch where  batchid='" + lblBatch.Text.Trim() + "'");

                DataSet dsnewcheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdnewcheck);

                if (dsnewcheck.Tables[0].Rows.Count == 0)
                {



                    if (txtName.Text.Trim() == "")
                    {

                        showmessage("Please write name");
                        txtName.Focus();
                        return;

                    }


                    if (txtMob.Text.Trim() == "")
                    {

                        showmessage("Please write mobile no.");
                        txtMob.Focus();
                        return;

                    }



                    if (txtMob.Text.Trim().Length != 10)
                    {

                        showmessage("Please write 10 digit mobile no.");
                        txtMob.Focus();
                        return;

                    }




                    SqlCommand cmdnewcheck2 = new SqlCommand("select userid from tbl_login where  userid='" + txtMob.Text.Trim() + "'");

                DataSet dsnewcheck2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdnewcheck2);

                if (dsnewcheck2.Tables[0].Rows.Count > 0)
                {

                    showmessage("Mobile no. already exists");
                    txtMob.Focus();
                    return;


                }





                if (txtEmail.Text.Trim() != "" && !(new Regex("^([\\w\\.\\-]+)@([\\w\\-]+)((\\.(\\w){2,3})+)$")).Match(this.txtEmail.Text.Trim()).Success)
                {



                    this.showmessage("Please write valid email id");
                    this.txtEmail.Focus();
                    return;
                }

                if (txtRefMob.Text.Trim() == "")
                {

                    showmessage("Please write introducer mobile no.");
                    txtRefMob.Focus();
                    return;

                }




                SqlCommand cmdnewcheck20 = new SqlCommand("select assid from cof where  assid='" + txtRefMob.Text.Trim() + "'");

                DataSet dsnewcheck20 = clsDataElements.SelectStatement_passing_sqlcmd(cmdnewcheck20);

                if (dsnewcheck20.Tables[0].Rows.Count==0)
                {

                    showmessage("Please write valid introducer mobile no.");
                    txtRefMob.Focus();
                    return;


                }






                    if (txtPass.Text.Trim() == "")
                    {

                        showmessage("Please write password");
                        txtPass.Focus();
                        return;

                    }


                    if (txtAddress.Text.Trim() == "")
                    {

                        showmessage("Please write address");
                        txtAddress.Focus();
                        return;

                    }

                    if (txtCity.Text.Trim() == "")
                    {

                        showmessage("Please write city");
                        txtCity.Focus();
                        return;

                    }


                    if (txtState.Text.Trim() == "")
                    {

                        showmessage("Please write state");
                        txtState.Focus();
                        return;

                    }







                    if (txtPin.Text.Trim() == "")
                    {

                        showmessage("Please write pin code");
                        txtPin.Focus();
                        return;

                    }



                    if (txtPin.Text.Trim().Length != 6)
                    {

                        showmessage("Please write 6 digit pin code");
                        txtPin.Focus();
                        return;

                    }










                    DateTime serverTime = DateTime.Now;

                    DateTime utcTime = serverTime.ToUniversalTime();

                    // convert it to Utc using timezone setting of server computer

                    TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                    DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);






                    SqlCommand cmdin = new SqlCommand("insert into batch(batchid) values('" + lblBatch.Text.Trim() + "')");


                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);



                    SqlCommand cmd = new SqlCommand("cofentry");


                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@assid", txtMob.Text.Trim());


                    cmd.Parameters.AddWithValue("@password", txtPass.Text.Trim());

                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@date", Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy hh:mm:ss tt"));
        

                    cmd.Parameters.AddWithValue("@status", "ACTIVE");
                    cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
                    cmd.Parameters.AddWithValue("@contact", txtMob.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@city", txtCity.Text.Trim());
                    cmd.Parameters.AddWithValue("@state", txtState.Text.Trim());
                    cmd.Parameters.AddWithValue("@pincode", txtPin.Text.Trim());
                    cmd.Parameters.AddWithValue("@landmark", txtLand.Text.Trim());
         


                    cmd.Parameters.AddWithValue("@ceoid", txtRefMob.Text.Trim());


                    cmd.Parameters.AddWithValue("@ceoname", txtRefName.Text.Trim());



                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmd);



                }





                ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Entered successfully.');window.location='Referentry.aspx?id="+ txtRefMob.Text.Trim()+"';", true);






        }

        protected void txtRefMob_TextChanged(object sender, EventArgs e)
        {

            if (txtRefMob.Text.Trim() != "")
            {
                SqlCommand cmdname = new SqlCommand("select name from cof where assid='"+txtRefMob.Text.Trim()+"'");

                DataSet dsname = clsDataElements.SelectStatement_passing_sqlcmd(cmdname);

                if (dsname.Tables[0].Rows.Count > 0)
                {
                    txtRefName.Text = dsname.Tables[0].Rows[0]["name"].ToString();


                }
                else
                {
                    txtRefName.Text = "";

                }

            }
            else
            {
                txtRefName.Text = "";

            }


        }















    }
}