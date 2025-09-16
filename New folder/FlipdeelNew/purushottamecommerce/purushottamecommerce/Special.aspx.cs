using System;
using System.Collections;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Web;
using System.Web.Services;

using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;


using System.Web.Script.Services;

using System.Collections.Generic;

namespace purushottamecommerce
{
    public partial class Special : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {










            SqlCommand cmd2 = new SqlCommand("update pending set position='Stockist' where position='Senior Commander'");




            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmd2);



            SqlCommand cmd21 = new SqlCommand("update pending set position='Distributor' where position='Commander'");




            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmd21);



            SqlCommand cmd4 = new SqlCommand("update pending set position='Retailer' where position='Home Distributor'");




            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmd4);




        }
    }
}