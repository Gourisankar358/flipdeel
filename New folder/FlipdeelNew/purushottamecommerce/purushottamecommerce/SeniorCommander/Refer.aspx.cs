using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace purushottamecommerce.SeniorCommander
{
    public partial class Refer : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.Session["CofId"] == null || this.Session["CofId"].ToString() == "")
            {
                base.Response.Redirect("../Login/Index.html");
                return;
            }
            if (!base.IsPostBack)
            {

                lblLink.Text = "https://purushottamayurveda.com/Refer2.aspx?refid=" + Session["CofId"].ToString() + "";







            }
        }
    }
}