using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Net;
using System.Net.Mail;
namespace purushottamecommerce.Login2
{
    public partial class Forgot : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }
        protected void btnSubmit_Click1(object sender, EventArgs e)
        {


            if (txtId.Text.Trim() == "")
            {
                showmessage("Please write id");
                txtId.Focus();

                return;
            }



            SqlCommand cmdcheck = new SqlCommand("select assid,isnull(email,'') as email,password  from cof where assid='" + txtId.Text.Trim() + "'");


            DataSet dscheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck);



            if (dscheck.Tables[0].Rows.Count == 0)
            {


                     SqlCommand cmdcheck2 = new SqlCommand("select assid,isnull(email,'') as email,password  from ceo where assid='" + txtId.Text.Trim() + "'");


            DataSet dscheck2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck2);



            if (dscheck2.Tables[0].Rows.Count == 0)
            {

                showmessage("Please write valid id");
                txtId.Focus();

                return;

            }

            else
            {

                if (dscheck2.Tables[0].Rows[0]["email"].ToString() != "")
                {

                    System.Net.Mail.MailAddress SendFrom = new MailAddress("info@purushottamayurved.in");
                    MailAddress SendTo = new MailAddress(dscheck2.Tables[0].Rows[0]["email"].ToString());
                    MailMessage MyMessage = new MailMessage(SendFrom, SendTo);
                    MyMessage.IsBodyHtml = true;
                    MyMessage.Subject = "Password of Pururshottam Ayurved";
                    string strBody = "<table><tr><td><b>WELCOME TO PURUSHOTTAM AYURVED BUSINESS.</b></td></tr>";

                    strBody += "<tr><td><b> Your Password:" + dscheck2.Tables[0].Rows[0]["password"].ToString() + ".</b></td></tr>";
                    strBody += "<tr><td><b> Click the below link to go to our website.</b></td></tr>";

                    strBody += "<tr><td><b> https://purushottamayurveda.com</b></td></tr>";

                    strBody += "<tr><td><b> Thank you for choosing PURUSHOTTAM AYURVED BUSINESS.</b></td></tr>";

                    strBody += "<tr><td><b> This is sytem generated email.Plz don't reply to this mail id.</b></td></tr>";

                    strBody += "<tr><td><b>Any query feel free to call us:7001471431</b></td></tr>";
                    strBody += "<tr><td><b>Email:info@purushottamayurved.in</b></td></tr>";
                    strBody += "</table>";


                    MyMessage.Body = strBody.ToString();
                    SmtpClient emailClient = new SmtpClient();
                    emailClient.Host = ("purushottamayurved.in");
                    emailClient.Port = 25;
                    emailClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                    emailClient.UseDefaultCredentials = false;
                    //emailClient.EnableSsl = true;
                    emailClient.Credentials = new System.Net.NetworkCredential("info@purushottamayurved.in", "Welcome@12345678#");
                    emailClient.Send(MyMessage);



                    ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Your password has been sent to your mail successfully');window.location='index.html';", true);


                }
                else
                {
                    showmessage("No email id available");


                    return;
                }

            }




            }

            else
            {

                if (dscheck.Tables[0].Rows[0]["email"].ToString() != "")
                {

                    System.Net.Mail.MailAddress SendFrom = new MailAddress("info@purushottamayurved.in");
                    MailAddress SendTo = new MailAddress(dscheck.Tables[0].Rows[0]["email"].ToString());
                    MailMessage MyMessage = new MailMessage(SendFrom, SendTo);
                    MyMessage.IsBodyHtml = true;
                    MyMessage.Subject = "Password of Pururshottam Ayurved";
                    string strBody = "<table><tr><td><b>WELCOME TO PURUSHOTTAM AYURVED BUSINESS.</b></td></tr>";

                    strBody += "<tr><td><b> Your Password:" + dscheck.Tables[0].Rows[0]["password"].ToString() + ".</b></td></tr>";
                    strBody += "<tr><td><b> Click the below link to go to our website.</b></td></tr>";

                    strBody += "<tr><td><b> https://purushottamayurveda.com</b></td></tr>";

                    strBody += "<tr><td><b> Thank you for choosing PURUSHOTTAM AYURVED BUSINESS.</b></td></tr>";

                    strBody += "<tr><td><b> This is sytem generated email.Plz don't reply to this mail id.</b></td></tr>";

                    strBody += "<tr><td><b>Any query feel free to call us:7001471431</b></td></tr>";
                    strBody += "<tr><td><b>Email:info@purushottamayurved.in</b></td></tr>";
                    strBody += "</table>";


                    MyMessage.Body = strBody.ToString();
                    SmtpClient emailClient = new SmtpClient();
                    emailClient.Host = ("purushottamayurved.in");
                    emailClient.Port = 25;
                    emailClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                    emailClient.UseDefaultCredentials = false;
                    //emailClient.EnableSsl = true;
                    emailClient.Credentials = new System.Net.NetworkCredential("info@purushottamayurved.in", "Welcome@12345678#");
                    emailClient.Send(MyMessage);



                    ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Your password has been sent to your mail successfully');window.location='index.html';", true);


                }
                else
                {
                    showmessage("No email id available");


                    return;
                }

            }





        }







    }
}