using System;
using System.Collections.Specialized;
using System.Data;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Data;
using System.Data.SqlClient;
namespace purushottamecommerce.Login2
{
    public partial class Login : System.Web.UI.Page
    {

        private static int LoginCount;

        private CLSBAL balobj = new CLSBAL();


        protected void Page_Load(object sender, EventArgs e)
        {
            string str;
            try
            {
                DateTime universalTime = DateTime.Now.ToUniversalTime();
                TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
                string item = this.Page.Request.Params["RetailerId"];
                string item1 = this.Page.Request.Params["Password"];
                DataTable dataTable = new DataTable();
                this.balobj.loginnUser(1, item, item1, out str);
                str = str.Trim();
                if (str == "admin")
                {
                    HttpCookie cookie1 = new HttpCookie("filogin", item.ToString());

                    cookie1.Expires = Convert.ToDateTime("12-Aug-2029");
                    Response.Cookies.Add(cookie1);
                    base.Response.Redirect("../Admin/index.aspx", false);
                }
        
                else if (str == "COF")
                {

                    HttpCookie cookie1 = new HttpCookie("fclogin", item.ToString());

                    cookie1.Expires = Convert.ToDateTime("12-Aug-2029");
                    Response.Cookies.Add(cookie1);
                    base.Response.Redirect("../SeniorCommander/index.aspx", false);

          
                }


                else if (str == "SELLER")
                {
                    HttpCookie cookie1 = new HttpCookie("fslogin", item.ToString());

                    cookie1.Expires = Convert.ToDateTime("12-Aug-2029");
                    Response.Cookies.Add(cookie1);
                    base.Response.Redirect("../Stockist/index.aspx", false);

              
                }

                else if (str == "OPERATOR")
                {
                    HttpCookie cookie1 = new HttpCookie("fologin", item.ToString());

                    cookie1.Expires = Convert.ToDateTime("12-Aug-2029");
                    Response.Cookies.Add(cookie1);
                    base.Response.Redirect("../Operator/index.aspx", false);


                }

                else
                {
                    base.Response.Write("<script> alert('Please write valid user id/mobile no. and password');location.href='index.html';</script>");
                }
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                base.Response.Write(string.Concat("<script> alert('Oops!! Error occured : ", exception.Message.ToString(), "');location.href='index.html';</script>"));
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }
    }
}