using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace purushottamecommerce.Login2
{
    public partial class SignOut : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Request.Cookies["filogin"] != null)
                {

                    Response.Cookies["filogin"].Expires = DateTime.Now.AddDays(-1);

                }
                if (Request.Cookies["fclogin"] != null)
                {
                    Response.Cookies["fclogin"].Expires = DateTime.Now.AddDays(-1);

                }
                if (Request.Cookies["fslogin"] != null)
                {
                    Response.Cookies["fslogin"].Expires = DateTime.Now.AddDays(-1);

                }
                if (Request.Cookies["fologin"] != null)
                {
                    Response.Cookies["fologin"].Expires = DateTime.Now.AddDays(-1);

                }


                base.Response.Redirect("Index.html");
            }
            catch (Exception exception)
            {
                base.Response.Redirect("Index.html");
            }
        }
    }
}