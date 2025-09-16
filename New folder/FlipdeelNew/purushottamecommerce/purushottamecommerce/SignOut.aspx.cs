using System;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
namespace purushottamecommerce
{
    public partial class SignOut : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["cus"] != null)
            {

                Response.Cookies["cus"].Expires = DateTime.Now.AddDays(-1);

            }
            if (Request.Cookies["person"] != null)
            {
                Response.Cookies["person"].Expires = DateTime.Now.AddDays(-1);

            }

            Response.Redirect("login.aspx");


        }
    }
}