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
    public partial class AssignPr : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        private DataSet ds;

        private SqlDataAdapter da;

        private SqlCommand cmd;

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!base.IsPostBack)
            {


                if (Request.QueryString["id"] != null)
                {

                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(new SqlCommand("update batchhits set hitcount=hitcount+1"));
                    DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select top 1 hitcount from batchhits order by id desc"));
                    this.lblBatch.Text = dataSet.Tables[0].Rows[0]["hitcount"].ToString();

                    ViewState["id"] = Request.QueryString["id"];

                    SqlCommand cmdname = new SqlCommand("select * from product_details where id='" + ViewState["id"].ToString() + "'");

                    DataSet dsname = clsDataElements.SelectStatement_passing_sqlcmd(cmdname);

                    if (dsname.Tables[0].Rows.Count > 0)
                    {

                        txt_Product_Name.Text = dsname.Tables[0].Rows[0]["product_name"].ToString();




                        SqlCommand cmdcheck2 = new SqlCommand("select * from procat where catname='Hot Deal in Fashion' and upper(proname)='" + txt_Product_Name.Text.Trim().ToString().Replace("'", "\"").ToUpper() + "' and operatorid='" + dsname.Tables[0].Rows[0]["operatorid"].ToString() + "'");

                        DataSet dscheck2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck2);


                        if (dscheck2.Tables[0].Rows.Count > 0)
                        {

                            chk1.Checked = true;


                        }

                        else
                        {

                            chk1.Checked = false;
                        }




                        SqlCommand cmdcheck3 = new SqlCommand("select * from procat where catname='Trending Products' and upper(proname)='" + txt_Product_Name.Text.Trim().ToString().Replace("'", "\"").ToUpper() + "' and operatorid='" + dsname.Tables[0].Rows[0]["operatorid"].ToString() + "'");

                        DataSet dscheck3 = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck3);


                        if (dscheck3.Tables[0].Rows.Count > 0)
                        {

                            chk2.Checked = true;


                        }

                        else
                        {

                            chk2.Checked = false;
                        }






                        SqlCommand cmdcheck4 = new SqlCommand("select * from procat where catname='New Arrivals' and upper(proname)='" + txt_Product_Name.Text.Trim().ToString().Replace("'", "\"").ToUpper() + "' and operatorid='" + dsname.Tables[0].Rows[0]["operatorid"].ToString() + "'");

                        DataSet dscheck4 = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck4);


                        if (dscheck4.Tables[0].Rows.Count > 0)
                        {

                            chk3.Checked = true;


                        }

                        else
                        {

                            chk3.Checked = false;
                        }


                        SqlCommand cmdcat = new SqlCommand("select  catname from cat order by id");

                        DataSet dscat = clsDataElements.SelectStatement_passing_sqlcmd(cmdcat);

                        if (dscat.Tables[0].Rows.Count > 0)
                        {
                            rptsec.DataSource = dscat.Tables[0];
                            rptsec.DataBind();

                            foreach (RepeaterItem rt in rptsec.Items)
                            {

                                CheckBox chk = (CheckBox)rt.FindControl("chk");


                                Label lblCat = (Label)rt.FindControl("lblCat");



                                SqlCommand cmdcheck = new SqlCommand("select * from procat where upper(catname)='" + lblCat.Text.Trim().ToString().ToUpper() + "' and upper(proname)='" + txt_Product_Name.Text.Trim().ToString().Replace("'", "\"").ToUpper() + "' and operatorid='" + dsname.Tables[0].Rows[0]["operatorid"].ToString() + "'");

                                DataSet dscheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck);


                                if (dscheck.Tables[0].Rows.Count > 0)
                                {

                                    chk.Checked = true;


                                }

                                else
                                {

                                    chk.Checked = false;
                                }


                            }



                        }



                        else
                        {
                            rptsec.DataSource = null;
                            rptsec.DataBind();


                        }

                    }
                }
                else
                {
                    Response.Redirect("index.aspx");

                }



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


            SqlCommand cmdname = new SqlCommand("select * from product_details where id='" + ViewState["id"].ToString() + "'");

            DataSet dsname = clsDataElements.SelectStatement_passing_sqlcmd(cmdname);

            if (dsname.Tables[0].Rows.Count > 0)
            {

                SqlCommand cmddel = new SqlCommand("delete from procat where upper(proname)='" + dsname.Tables[0].Rows[0]["product_name"].ToString().Replace("'", "\"").ToUpper() + "' and operatorid='" + dsname.Tables[0].Rows[0]["operatorid"].ToString() + "'");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmddel);


                if (chk1.Checked == true)
                {

                    SqlCommand cmdin5 = new SqlCommand("insert into procat(catname,proname,operatorid) values('Hot Deal in Fashion','" + dsname.Tables[0].Rows[0]["product_name"].ToString().Replace("'", "\"") + "','" + dsname.Tables[0].Rows[0]["operatorid"].ToString() + "')");

                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin5);


                }

                if (chk2.Checked == true)
                {

                    SqlCommand cmdin5 = new SqlCommand("insert into procat(catname,proname,operatorid) values('Trending Products','" + dsname.Tables[0].Rows[0]["product_name"].ToString().Replace("'", "\"") + "','" + dsname.Tables[0].Rows[0]["operatorid"].ToString() + "')");
                  
                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin5);


                }

                if (chk3.Checked == true)
                {
                    SqlCommand cmdin5 = new SqlCommand("insert into procat(catname,proname,operatorid) values('New Arrivals','" + dsname.Tables[0].Rows[0]["product_name"].ToString().Replace("'", "\"") + "','" + dsname.Tables[0].Rows[0]["operatorid"].ToString() + "')");
                    
                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin5);


                }





                foreach (RepeaterItem rt in rptsec.Items)
                {


                    CheckBox chk = (CheckBox)rt.FindControl("chk");


                    Label lblCat = (Label)rt.FindControl("lblCat");


                    if (chk.Checked == true)
                    {

                        SqlCommand cmdin5 = new SqlCommand("insert into procat(catname,proname,operatorid) values('" + lblCat.Text.Trim() + "','" + dsname.Tables[0].Rows[0]["product_name"].ToString().Replace("'", "\"") + "','" + dsname.Tables[0].Rows[0]["operatorid"].ToString() + "')");


                        clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin5);


                    }



                }
            }
                



         ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Record Updated Successfully');window.location ='SellApList.aspx';", true);
              


        }










    }
}