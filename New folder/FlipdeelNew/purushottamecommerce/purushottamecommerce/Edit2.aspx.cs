using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

using System.Web.Script.Services;
using System.Web.Services;using System.Configuration;
using System.Net;
using System.Net.Mail;
using System.Collections.Generic;
namespace purushottamecommerce
{
    public partial class Edit2 : System.Web.UI.Page
    {



        [ScriptMethod]
        [WebMethod]
        public static List<string> GetPrCompletionList(string prefixText, int count)
        {
            List<string> strs;
            using (SqlConnection sqlConnection = new SqlConnection())
            {
                sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;
                using (SqlCommand sqlCommand = new SqlCommand())
                {
                    sqlCommand.CommandText = "(select distinct product_name from product_details where   product_name like @Search + '%') union (select sub_menu  from product_details where   sub_menu like @Search + '%') union (select menu_name  from product_details where   menu_name like @Search + '%') ";
                    sqlCommand.Parameters.AddWithValue("@Search", prefixText);
                    sqlCommand.Connection = sqlConnection;
                    sqlConnection.Open();
                    List<string> strs1 = new List<string>();
                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            strs1.Add(sqlDataReader["product_name"].ToString());
                        }
                    }
                    sqlConnection.Close();
                    strs = strs1;
                }
            }
            return strs;
        }


        //protected void im_Click(object sender, ImageClickEventArgs e)
        //{

        //    ViewState["i"] = Convert.ToInt32(ViewState["i"]) + 1;

        //    if (Convert.ToInt32(ViewState["i"]) % 2 != 0)
        //    {
        //        txt_password.Attributes["type"] = "text";

        //        txt_password.Text = ViewState["password"].ToString();
        //        txt_password.TextMode = TextBoxMode.SingleLine;
        //        txt_password.BackColor = System.Drawing.Color.Transparent;

        //    }




        //    else
        //    {
        //        txt_password.Attributes["type"] = "password";

        //        txt_password.Text = ViewState["password"].ToString();
        //        txt_password.TextMode = TextBoxMode.Password;
        //        txt_password.BackColor = System.Drawing.Color.Transparent;

        //    }







        //}




        protected void Button3_Click1(object sender, EventArgs e)
        {
            if (this.txt_firstname_p.Text.Trim() == "")
            {
                this.showmessage("Please write first name");
                this.txt_firstname_p.Focus();
                return;
            }
            if (this.txt_lasttname_p.Text.Trim() == "")
            {
                this.showmessage("Please write last name");
                this.txt_lasttname_p.Focus();
                return;
            }
            if (this.txt_email.Text.Trim() == "")
            {
                this.showmessage("Please write email id");
                this.txt_email.Focus();
                return;
            }
            if (!Regex.IsMatch(this.txt_email.Text.Trim(), "\\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\\Z"))
            {
                this.showmessage("Please write valid email id");
                this.txt_email.Focus();
                return;
            }
            if (this.txtPassword.Text.Trim() == "")
            {
                this.showmessage("Please write password");
                this.txtPassword.Focus();
                return;
            }

            if (this.txtState.Text.Trim() == "")
            {
                this.showmessage("Please write state");
                this.txtState.Focus();
                return;
            }
            if (this.txt_dist_p.Text.Trim() == "")
            {
                this.showmessage("Please write district");
                this.txt_dist_p.Focus();
                return;
            }
            if (this.txt_TownCity_p.Text.Trim() == "")
            {
                this.showmessage("Please write town/city");
                this.txt_TownCity_p.Focus();
                return;
            }
            if (this.txt_Street1_p.Text.Trim() == "")
            {
                this.showmessage("Please write house number and street name");
                this.txt_Street1_p.Focus();
                return;
            }
            if (this.txt_Pin_p.Text.Trim() == "")
            {
                this.showmessage("Please write pin code");
                this.txt_Pin_p.Focus();
                return;
            }
            string[] strArrays = new string[] { "update customerdetails set  FullName_first='", this.txt_firstname_p.Text.Trim(), "', FullName_last='", this.txt_lasttname_p.Text.Trim(), "',  State='", this.txtState.Text.Trim(), "', district='", this.txt_dist_p.Text.Trim(), "', City='", this.txt_TownCity_p.Text.Trim(), "', Address1='", this.txt_Street1_p.Text.Trim(), "',  PinCode='", this.txt_Pin_p.Text.Trim(), "', LandMark='", this.txt_Land_p.Text.Trim(), "',  Password='", this.txtPassword.Text.Trim(), "' where emailid='", this.txt_email.Text.Trim(), "'" };
            SqlCommand sqlCommand = new SqlCommand(string.Concat(strArrays));
            clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand);
            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Details updated successfully'); window.location='Profile.aspx';", true);
        }

        protected void Page_Load(object sender, EventArgs e)
        {






            if (HttpContext.Current.Session["UserID"] == null)
            {
                base.Response.Redirect("Login.aspx");
                return;
            }
            if (!base.IsPostBack)
            {

                //txt_password.Attributes["type"] = "password";

                //txt_password.BackColor = System.Drawing.Color.Transparent;
       


                //ViewState["i"] = 0;

                this.ltrBrand.Text = "";
                DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select * from brandlogo_image order by id desc"));
                if (dataSet.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
                    {
                        Literal literal = this.ltrBrand;
                        object text = literal.Text;
                        object[] item = new object[] { text, "<div class='slide' >\t<img src='ProductImg/", dataSet.Tables[0].Rows[i]["files"], "' class='img-responsive' alt='' width='336px' height='174px' >\t</div>" };
                        literal.Text = string.Concat(item);
                    }
                }
                else
                {
                    this.ltrBrand.Text = "";
                }
                SqlCommand sqlCommand = new SqlCommand(string.Concat("select * from customerdetails where upper(emailid)='", HttpContext.Current.Session["UserID"].ToString().ToUpper(), "'"));
                DataSet dataSet1 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
                if (dataSet1.Tables[0].Rows.Count > 0)


                {

                    txtPassword.Text = "";
                    this.txt_firstname_p.Text = dataSet1.Tables[0].Rows[0]["fullname_first"].ToString();
                    this.txt_lasttname_p.Text = dataSet1.Tables[0].Rows[0]["fullname_last"].ToString();
                 
                    this.txtState.Text = dataSet1.Tables[0].Rows[0]["state"].ToString();
                    this.txt_dist_p.Text = dataSet1.Tables[0].Rows[0]["district"].ToString();
                    this.txt_TownCity_p.Text = dataSet1.Tables[0].Rows[0]["city"].ToString();
                    this.txt_Street1_p.Text = dataSet1.Tables[0].Rows[0]["address1"].ToString();
                    this.txt_Pin_p.Text = dataSet1.Tables[0].Rows[0]["pincode"].ToString();
                    this.txt_Land_p.Text = dataSet1.Tables[0].Rows[0]["landmark"].ToString();
                    this.txt_email.Text = dataSet1.Tables[0].Rows[0]["emailid"].ToString();
                    this.txtPassword.Text = dataSet1.Tables[0].Rows[0]["password"].ToString();
                    txtPassword.Attributes["value"] = txtPassword.Text;

                }
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }

        //protected void txt_password_TextChanged(object sender, EventArgs e)
        //{

        //    ViewState["password"] = txt_password.Text;

        //}

 










    }
}