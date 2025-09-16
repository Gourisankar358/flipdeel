using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
namespace purushottamecommerce.Stockist
{
    public partial class Left : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            //lblId.Text = Request.Cookies["fslogin"].Value;

            SqlCommand cmdname = new SqlCommand("select name from seller where mobileno='" + Request.Cookies["fslogin"].Value.ToString() + "'");

            DataSet dsname = clsDataElements.SelectStatement_passing_sqlcmd(cmdname);


            if (dsname.Tables[0].Rows.Count > 0)
            {
                lblName.Text = dsname.Tables[0].Rows[0]["name"].ToString();


            }



        }
    }
}