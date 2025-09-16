using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Credimond.DAL;
using System.Web.Script.Serialization;
using System.Net;
using System.IO;

namespace purushottamecommerce.Admin
{
    public partial class index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["filogin"] == null)
            {
                Response.Redirect("../Login/index.html");


            }
           
            if (!base.IsPostBack)
            {


                SqlCommand cmd1 = new SqlCommand("select count(userid) as count from seller");

                DataSet ds1 = clsDataElements.SelectStatement_passing_sqlcmd(cmd1);

                if (ds1.Tables[0].Rows.Count > 0)
                {

                    lbl1.Text = ds1.Tables[0].Rows[0]["count"].ToString();


                }




                SqlCommand cmd2= new SqlCommand("select count(id) as count from cof");

                DataSet ds2 = clsDataElements.SelectStatement_passing_sqlcmd(cmd2);

                if (ds2.Tables[0].Rows.Count > 0)
                {

                    lbl2.Text = ds2.Tables[0].Rows[0]["count"].ToString();


                }



                SqlCommand cmd3 = new SqlCommand("select count(userid) as count from customerdetails");

                DataSet ds3 = clsDataElements.SelectStatement_passing_sqlcmd(cmd3);

                if (ds3.Tables[0].Rows.Count > 0)
                {

                    lbl3.Text = ds3.Tables[0].Rows[0]["count"].ToString();


                }


                decimal d1 = 0;

                SqlCommand cmdwall2 = new SqlCommand("select isnull(sum(case when type = 'Credit' then amount else amount*-1 end),0) as amount from transfer4 where walletfor='NETBANKING' and upper(transferid)='ADMIN'");
                DataSet dswall2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdwall2);
                if (dswall2.Tables[0].Rows.Count > 0)
                {

                    d1 = d1 + Convert.ToDecimal(dswall2.Tables[0].Rows[0]["amount"].ToString());
                    Label1.Text = d1.ToString("F2");
                }








            }
        }













      




    }
}