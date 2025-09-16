using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
namespace purushottamecommerce.SeniorCommander
{
    public partial class Reprint : System.Web.UI.Page
    {





        protected void Page_Load(object sender, EventArgs e)
        {

            SqlCommand cmd = new SqlCommand("select isnull(invoiceno,'') as invoiceno from cof where assid='" + Session["CofId"].ToString() + "'");

            DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

            if (ds.Tables[0].Rows.Count > 0)
            {


                Response.Write("<script>window.location='index.aspx';window.open('Invoice/FirstInvoice.aspx?invno=" + ds.Tables[0].Rows[0]["invoiceno"].ToString() + "');</script>");

        
        


 

            }




        }







    }
}