using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

using System.Web.Script.Services;
using System.Web.Services;
using System.Configuration;
namespace purushottamecommerce
{
    public partial class single2 : System.Web.UI.Page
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





                SqlCommand cmdupdate = new SqlCommand("update batchhits set hitcount=hitcount+1");
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdupdate);

                SqlCommand cmd48 = new SqlCommand("select top 1 hitcount from batchhits order by id desc");

                DataSet ds48 = clsDataElements.SelectStatement_passing_sqlcmd(cmd48);
                lblBatch.Text = ds48.Tables[0].Rows[0]["hitcount"].ToString();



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

                if (Request.QueryString["id"] != null)
                {

                    ViewState["id"] = Request.QueryString["id"];

                    SqlCommand cmd = new SqlCommand("select *,substring(about_product,0,200) as about_product2 from product_details where id='" + Request.QueryString["id"] + "' and upper(isnull(status,''))<>'PENDING'");

                    DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

                    if (ds.Tables[0].Rows.Count > 0)
                    {

                        rptim.DataSource = ds.Tables[0];
                        rptim.DataBind();


                        lblName.Text = ds.Tables[0].Rows[0]["product_name"].ToString();



                        lblAbout.Text = ds.Tables[0].Rows[0]["about_product2"].ToString();



                        lblAbout2.Text = ds.Tables[0].Rows[0]["about_product"].ToString();


                        lblAvail.Text = ds.Tables[0].Rows[0]["Avail"].ToString();



        
                        if (ds.Tables[0].Rows[0]["Weight"].ToString() != "")
                        {
                            if (Convert.ToDecimal(ds.Tables[0].Rows[0]["Weight"]) > 0)
                            {
                                lblWeight.Text = ds.Tables[0].Rows[0]["Weight"].ToString();
                                pnwe.Visible = true;
                            }
                            else
                            {
                                pnwe.Visible = false;

                            }
                        }

                        else
                        {
                            pnwe.Visible = false;

                        }


                        SqlCommand cmdsize = new SqlCommand("select * from prosize where upper(proname)='" + lblName.Text.Trim().ToString().ToUpper() + "' and upper(operatorid)='" + ds.Tables[0].Rows[0]["operatorid"].ToString().ToUpper() + "'");

                        DataSet dssize = clsDataElements.SelectStatement_passing_sqlcmd(cmdsize);

                        if (dssize.Tables[0].Rows.Count > 0)
                        {

                            pnlsize.Visible = true;

                            ddlSize.DataSource = dssize.Tables[0];

                            ddlSize.DataTextField = "size";
                            ddlSize.DataValueField = "size";
                            ddlSize.DataBind();


                        }
                        else
                        {

                            ddlSize.DataSource =null;
                            ddlSize.DataBind();
                            ddlSize.Items.Insert(0, "");

                            pnlsize.Visible = false;

                        }



                        SqlCommand cmdAge = new SqlCommand("select * from proage where upper(proname)='" + lblName.Text.Trim().ToString().ToUpper() + "' and upper(operatorid)='" + ds.Tables[0].Rows[0]["operatorid"].ToString().ToUpper() + "'");

                        DataSet dsAge = clsDataElements.SelectStatement_passing_sqlcmd(cmdAge);

                        if (dsAge.Tables[0].Rows.Count > 0)
                        {

                            pnlAge.Visible = true;

                            ddlAge.DataSource = dsAge.Tables[0];

                            ddlAge.DataTextField = "age";
                            ddlAge.DataValueField = "age";
                            ddlAge.DataBind();


                        }
                        else
                        {

                            ddlAge.DataSource = null;
                            ddlAge.DataBind();
                            ddlAge.Items.Insert(0, "");

                            pnlAge.Visible = false;

                        }




                        //if (lblAvail.Text.ToString().ToUpper() == "AVAILABLE")
                        //{
                        //    btnBuy.Enabled = true;


                        //}
                        //else
                        //{
                        //    btnBuy.Enabled = false;

                        //}






                        lblPrice.Text = ds.Tables[0].Rows[0]["price"].ToString();


                        lblMrp.Text = ds.Tables[0].Rows[0]["mrp"].ToString();





                            Label1.Text = ds.Tables[0].Rows[0]["opname"].ToString();


                            lblOpId.Text = ds.Tables[0].Rows[0]["operatorid"].ToString();


                    }



                    else
                    {

                        rptim.DataSource = null;
                        rptim.DataBind();

                    }






                    if (Request.Cookies["person"] != null)
                    {

                        if (Request.Cookies["person"].Value.ToString().ToUpper() == "CUSTOMER")
                        {

                            SqlCommand cmdadr = new SqlCommand("select pincode from customerdetails where  mobileno='" + Request.Cookies["cus"].Value.ToString() + "'");


                            DataSet dsadr = clsDataElements.SelectStatement_passing_sqlcmd(cmdadr);

                            if (dsadr.Tables[0].Rows.Count > 0)
                            {
                                txtPin.Text = dsadr.Tables[0].Rows[0]["pincode"].ToString();
                            }



                        }


                        else if (Request.Cookies["person"].Value.ToString().ToUpper() == "COF")
                        {


                            SqlCommand cmdadr = new SqlCommand("select pincode from cof where  assid='" + Request.Cookies["cus"].Value.ToString() + "'");



                            DataSet dsadr = clsDataElements.SelectStatement_passing_sqlcmd(cmdadr);

                            if (dsadr.Tables[0].Rows.Count > 0)
                            {

                                txtPin.Text = dsadr.Tables[0].Rows[0]["pincode"].ToString();


                            }




                        }


                        SqlCommand cmdpin2 = new SqlCommand("select id from pincode where  upper(menu) in(select upper(menu_name) from product_details where id='" + Request.QueryString["id"] + "')");

                        DataSet dspin2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdpin2);

                        if (dspin2.Tables[0].Rows.Count > 0)
                        {

                            SqlCommand cmdpin = new SqlCommand("select pin from pincode where pin='" + txtPin.Text.Trim() + "' and upper(menu) in(select upper(menu_name) from product_details where id='" + Request.QueryString["id"] + "')");

                            DataSet dspin = clsDataElements.SelectStatement_passing_sqlcmd(cmdpin);

                            if (dspin.Tables[0].Rows.Count == 0)
                            {

                                lblAvail.Text = "UNAVAILABLE";

                            }

                        }




                    }







                }


                else
                {

                    Response.Redirect("index.aspx");

                }



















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



















            }


        }





        protected void bt_click(object sender, EventArgs e)
        {

            lblAbout2.Visible = true;
            lblAbout.Visible = false;
            btn2.Visible = true;
            btn.Visible = false;


        }



        protected void bt_click2(object sender, EventArgs e)
        {

            lblAbout2.Visible = false;
            lblAbout.Visible = true;
            btn2.Visible = false;
            btn.Visible = true;


        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }

        protected void bt_click3(object sender, EventArgs e)
        {

            if (Request.Cookies["cus"] == null || Request.Cookies["person"] == null)
            {


                showmessage("Please login first");

                return;

            }
            //if (Request.Cookies["cus"] == null)
            //{

            //    if (txtQty.Text.Trim() != "")
            //    {
            //        Response.Redirect("login.aspx?qty=" + txtQty.Text.Trim() + "&id=" + ViewState["id"].ToString() + "");
            //    }
            //    else
            //    {
            //        Response.Redirect("login.aspx");

            //    }


            //}

            SqlCommand cmdnewcheck = new SqlCommand("select batchid from batch where  batchid='" + lblBatch.Text.Trim() + "'");

            DataSet dsnewcheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdnewcheck);

            if (dsnewcheck.Tables[0].Rows.Count == 0)
            {


                if (txtQty.Text.Trim() == "")
                {
                    showmessage("Please write quantity");
                    txtQty.Focus();
                    return;


                }
                if (lblAvail.Text.ToString().ToUpper() == "UNAVAILABLE")
                {
                    showmessage("This product is unavailable");
                    lblAvail.Focus();
                    return;


                }


                DateTime serverTime = DateTime.Now;

                DateTime utcTime = serverTime.ToUniversalTime();

                // convert it to Utc using timezone setting of server computer

                TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);






                SqlCommand cmdin = new SqlCommand("insert into batch(batchid) values('" + lblBatch.Text.Trim() + "')");


                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);



                SqlCommand cmdin2 = new SqlCommand("insert into CartDetails(userid,productid,quantity,entrydate,operatorid,opname,size,age) values('" + Request.Cookies["cus"].Value.ToString() + "','" + ViewState["id"].ToString() + "','" + txtQty.Text.Trim() + "','" + Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy hh:mm:ss tt") + "','"+lblOpId.Text.Trim()+"','"+Label1.Text.Trim()+"','"+ddlSize.SelectedItem.Text+"','"+ddlAge.SelectedItem.Text+"')");


                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);






            }



            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Added to cart successfully.');window.location='Single.aspx?id=" + ViewState["id"].ToString() + "';", true);




        }


        protected void bt_click4(object sender, EventArgs e)
        {

            if (Request.Cookies["cus"] == null || Request.Cookies["person"] == null)
            {


                showmessage("Please login first");

                return;

            }
            //if (Request.Cookies["cus"] == null)
            //{

            //    if (txtQty.Text.Trim() != "")
            //    {
            //        Response.Redirect("login.aspx?qty=" + txtQty.Text.Trim() + "&id=" + ViewState["id"].ToString() + "");
            //    }
            //    else
            //    {
            //        Response.Redirect("login.aspx");

            //    }


            //}

            SqlCommand cmdnewcheck = new SqlCommand("select batchid from batch where  batchid='" + lblBatch.Text.Trim() + "'");

            DataSet dsnewcheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdnewcheck);

            if (dsnewcheck.Tables[0].Rows.Count == 0)
            {


                if (txtQty.Text.Trim() == "")
                {
                    showmessage("Please write quantity");
                    txtQty.Focus();
                    return;


                }

                if (lblAvail.Text.ToString().ToUpper() == "UNAVAILABLE")
                {
                    showmessage("This product is unavailable");
                    lblAvail.Focus();
                    return;


                }

                DateTime serverTime = DateTime.Now;

                DateTime utcTime = serverTime.ToUniversalTime();

                // convert it to Utc using timezone setting of server computer

                TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);






                SqlCommand cmdin = new SqlCommand("insert into batch(batchid) values('" + lblBatch.Text.Trim() + "')");


                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);



                SqlCommand cmdin2 = new SqlCommand("insert into CartDetails(userid,productid,quantity,entrydate,operatorid,opname,size,age) values('" + Request.Cookies["cus"].Value.ToString() + "','" + ViewState["id"].ToString() + "','" + txtQty.Text.Trim() + "','" + Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy hh:mm:ss tt") + "','" + lblOpId.Text.Trim() + "','" + Label1.Text.Trim() + "','"+ddlSize.SelectedItem.Text+"','"+ddlAge.SelectedItem.Text+"')");


                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);






            }




            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "window.location='cart.aspx';", true);













        }




        protected void bt_click5(object sender, EventArgs e)
        {



            showmessage("test");


        }





        protected void lnk_click(object sender, EventArgs e)
        {

            Response.Redirect("login.aspx");

        }















    }
}