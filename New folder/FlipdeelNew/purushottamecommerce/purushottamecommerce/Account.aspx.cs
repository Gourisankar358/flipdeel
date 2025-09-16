using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Web.Script.Services;
using System.Web.Services;
using System.Configuration;

using System.Collections.Generic;

namespace purushottamecommerce
{
    public partial class Account : System.Web.UI.Page
    {







        protected void Page_Load(object sender, EventArgs e)
        {


            if (Request.Cookies["cus"] == null || Request.Cookies["person"] == null)
            {


                Response.Redirect("login.aspx");



            }


            if(Request.Cookies["person"].Value.ToString().ToUpper()=="CUSTOMER")
            {
                SqlCommand cmdname = new SqlCommand("select name from customerdetails where mobileno='" + Request.Cookies["cus"].Value.ToString() + "'");


                DataSet dsname = clsDataElements.SelectStatement_passing_sqlcmd(cmdname);
                if (dsname.Tables[0].Rows.Count > 0)
                {

                    lblName.Text = dsname.Tables[0].Rows[0]["name"].ToString();


                }


            }


            else if (Request.Cookies["person"].Value.ToString().ToUpper() == "COF")
            {
                SqlCommand cmdname = new SqlCommand("select name from cof where assid='" + Request.Cookies["cus"].Value.ToString() + "'");


                DataSet dsname = clsDataElements.SelectStatement_passing_sqlcmd(cmdname);
                if (dsname.Tables[0].Rows.Count > 0)
                {

                    lblName.Text = dsname.Tables[0].Rows[0]["name"].ToString();


                }


            }










        }










    }
}