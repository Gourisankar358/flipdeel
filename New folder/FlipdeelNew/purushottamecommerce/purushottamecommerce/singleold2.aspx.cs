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
using System.Web.UI.HtmlControls;
namespace purushottamecommerce
{
    public partial class singleold2 : System.Web.UI.Page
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
                txtQty.Text = "1";

                SqlCommand cmdupdate = new SqlCommand("update batchhits set hitcount=hitcount+1");
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdupdate);

                SqlCommand cmd48 = new SqlCommand("select top 1 hitcount from batchhits order by id desc");

                DataSet ds48 = clsDataElements.SelectStatement_passing_sqlcmd(cmd48);
                lblBatch.Text = ds48.Tables[0].Rows[0]["hitcount"].ToString();

                //if (Request.Cookies["cus"] == null)
                //{


                //    div1.Visible = true;
                //    div2.Visible = true;





                //    div3.Visible = false;
                //    div4.Visible = false;







                //}

                //else
                //{
                //    div1.Visible = false;
                //    div2.Visible = false;





                //    div3.Visible = true;
                //    div4.Visible = true;







                //}





                if (Request.Cookies["cus"] == null)
                {


                    div5.Visible = true;





                    div6.Visible = false;






                }

                else
                {

                    div5.Visible = false;





                    div6.Visible = true;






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

                            pnlSize.Visible = true;

                            rptSize.DataSource = dssize.Tables[0];

                            rptSize.DataBind();


                        }
                        else
                        {

                            rptSize.DataSource = null;
                            rptSize.DataBind();

                            pnlSize.Visible = false;

                        }



                        SqlCommand cmdAge = new SqlCommand("select * from proage where upper(proname)='" + lblName.Text.Trim().ToString().ToUpper() + "' and upper(operatorid)='" + ds.Tables[0].Rows[0]["operatorid"].ToString().ToUpper() + "'");

                        DataSet dsAge = clsDataElements.SelectStatement_passing_sqlcmd(cmdAge);

                        if (dsAge.Tables[0].Rows.Count > 0)
                        {

                            pnlAge.Visible = true;
                            rptAge.DataSource = dsAge.Tables[0];

                            rptAge.DataBind();


                        }
                        else
                        {

                            rptAge.DataSource = null;
                            rptAge.DataBind();


                            pnlAge.Visible = false;

                        }







                        lblPrice.Text = ds.Tables[0].Rows[0]["price"].ToString();


                        lblMrp.Text = ds.Tables[0].Rows[0]["mrp"].ToString();





                        Label1.Text = ds.Tables[0].Rows[0]["opname"].ToString();


                        lblOpId.Text = ds.Tables[0].Rows[0]["operatorid"].ToString();

                        string query = "select * from procolor2 where upper(operatorid)='" + lblOpId.Text.Trim().ToString().ToUpper() + "' and upper(proname)='" + lblName.Text.Trim().ToString().ToUpper() + "'";

                        SqlCommand cmdcolor = new SqlCommand(query);

                        DataSet dscolor = clsDataElements.SelectStatement_passing_sqlcmd(cmdcolor);

                        if (dscolor.Tables[0].Rows.Count > 0)
                        {

                            pnlcolor.Visible = true;
                            rptim2.DataSource = dscolor.Tables[0];
                            rptim2.DataBind();

                        }
                        else
                        {
                            pnlcolor.Visible = false;
                            rptim2.DataSource = null;
                            rptim2.DataBind();

                        }


                        if (Request.QueryString["size"] != null)
                        {

                            lblSize.Text = Request.QueryString["size"].ToString();

                        }
                        else
                        {
                            lblSize.Text = "";

                        }


                        if (Request.QueryString["age"] != null)
                        {

                            lblAge.Text = Request.QueryString["age"].ToString();

                        }
                        else
                        {
                            lblAge.Text = "";

                        }





                        if (Request.QueryString["color"] != null)
                        {

                            lblColor.Text = Request.QueryString["color"].ToString();




                                       string query2 = "select * from procolor2 where upper(operatorid)='" + lblOpId.Text.Trim().ToString().ToUpper() + "' and upper(proname)='" + lblName.Text.Trim().ToString().ToUpper() + "' and upper(color)='"+lblColor.Text.ToString().ToUpper()+"'";

                        SqlCommand cmdcolor2 = new SqlCommand(query2);

                        DataSet dscolor2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdcolor2);

                        if (dscolor2.Tables[0].Rows.Count > 0)
                        {

                            showimg.ImageUrl = "ProductImg/" + dscolor2.Tables[0].Rows[0]["filename"].ToString();


                        }





                        }
                        else
                        {
                            lblColor.Text = "";
                            showimg.ImageUrl ="../Admin/ProductPhoto/"+ ds.Tables[0].Rows[0]["prophoto2"].ToString();

                        }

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




            }
        }


        protected void im_click(object sender, EventArgs e)
        {

            ImageButton btn = (ImageButton)sender;

            string a = btn.CommandArgument;


            string size = "", age = "";

            if (lblSize.Text.Trim() != "")
            {
                size = lblSize.Text.Trim();

            }

            if (lblAge.Text.Trim() != "")
            {
                age = lblAge.Text.Trim();

            }


            Response.Redirect("single.aspx?id="+   ViewState["id"]+"&color="+a.ToString()+"&size="+size+"&age="+age+"");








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

                if (pnlcolor.Visible == true)
                {

                    if (lblColor.Text == "")
                    {
                        showmessage("Plese select color");
                        lblColor.Focus();
                        return;


                    }


                }
                if (pnlSize.Visible == true)
                {

                    if (lblSize.Text == "")
                    {
                        showmessage("Plese select size");
                        lblSize.Focus();
                        return;


                    }


                }

                if (pnlAge.Visible == true)
                {

                    if (lblAge.Text == "")
                    {
                        showmessage("Plese select age");
                        lblAge.Focus();
                        return;


                    }


                }








                DateTime serverTime = DateTime.Now;

                DateTime utcTime = serverTime.ToUniversalTime();

                // convert it to Utc using timezone setting of server computer

                TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);






                SqlCommand cmdin = new SqlCommand("insert into batch(batchid) values('" + lblBatch.Text.Trim() + "')");


                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);



                SqlCommand cmdin2 = new SqlCommand("insert into CartDetails(userid,productid,quantity,entrydate,operatorid,opname,color,size,age) values('" + Request.Cookies["cus"].Value.ToString() + "','" + ViewState["id"].ToString() + "','" + txtQty.Text.Trim() + "','" + Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy hh:mm:ss tt") + "','" + lblOpId.Text.Trim() + "','" + Label1.Text.Trim() + "','"+lblColor.Text.Trim()+"','" + lblSize.Text.Trim() + "','" + lblAge.Text.Trim() + "')");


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

                if (pnlcolor.Visible == true)
                {

                    if (lblColor.Text == "")
                    {
                        showmessage("Plese select color");
                        lblColor.Focus();
                        return;


                    }


                }
                if (pnlSize.Visible == true)
                {

                    if (lblSize.Text == "")
                    {
                        showmessage("Plese select size");
                        lblSize.Focus();
                        return;


                    }


                }

                if (pnlAge.Visible == true)
                {

                    if (lblAge.Text == "")
                    {
                        showmessage("Plese select age");
                        lblAge.Focus();
                        return;


                    }


                }

                DateTime serverTime = DateTime.Now;

                DateTime utcTime = serverTime.ToUniversalTime();

                // convert it to Utc using timezone setting of server computer

                TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);






                SqlCommand cmdin = new SqlCommand("insert into batch(batchid) values('" + lblBatch.Text.Trim() + "')");


                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);


                SqlCommand cmdin2 = new SqlCommand("insert into CartDetails(userid,productid,quantity,entrydate,operatorid,opname,color,size,age) values('" + Request.Cookies["cus"].Value.ToString() + "','" + ViewState["id"].ToString() + "','" + txtQty.Text.Trim() + "','" + Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy hh:mm:ss tt") + "','" + lblOpId.Text.Trim() + "','" + Label1.Text.Trim() + "','" + lblColor.Text.Trim() + "','" + lblSize.Text.Trim() + "','" + lblAge.Text.Trim() + "')");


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

        protected void bt_click8(object sender, EventArgs e)
        {

            Button btn = (Button)sender;

            string a = btn.CommandArgument;


            lblSize.Text = a.ToString();



        }
        protected void bt_click9(object sender, EventArgs e)
        {

            Button btn = (Button)sender;

            string a = btn.CommandArgument;


            lblAge.Text = a.ToString();



        }


    }
}