using AjaxControlToolkit;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace purushottamecommerce
{
    public partial class test : System.Web.UI.Page
    {
        private static decimal total;

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        private string page1;

        private string page2;
        protected void bind_menu()
        {
            if (this.conn.State == ConnectionState.Closed)
            {
                this.conn.Open();
            }
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("select * from submenu  where menu_name = 'Herbal'", this.conn);
            DataSet dataSet = new DataSet();
            sqlDataAdapter.Fill(dataSet);
            StringBuilder stringBuilder = new StringBuilder();
            if (dataSet.Tables[0].Rows.Count > 0)
            {
                int num = 0;
                stringBuilder.Append("<ul class='sub-menu'>");
                foreach (DataRow row in dataSet.Tables[0].Rows)
                {
                    this.page1 = dataSet.Tables[0].Rows[num]["menu_name"].ToString();
                    this.page2 = dataSet.Tables[0].Rows[num]["submenu_name"].ToString();
                    string[] strArrays = new string[] { "<li><a href='products_image1.aspx?page1=", base.Server.UrlEncode(this.page1), "&page2=", base.Server.UrlEncode(this.page2), "'><span class='mm-text'>", this.page2, "</span></a></li>" };
                    stringBuilder.Append(string.Concat(strArrays));
                    num++;
                }
                stringBuilder.Append("</ul>");
            }
            this.ltr1.Text = stringBuilder.ToString();
            SqlDataAdapter sqlDataAdapter1 = new SqlDataAdapter("select * from submenu  where menu_name = 'Cosmetics'", this.conn);
            DataSet dataSet1 = new DataSet();
            sqlDataAdapter1.Fill(dataSet1);
            StringBuilder stringBuilder1 = new StringBuilder();
            if (dataSet1.Tables[0].Rows.Count > 0)
            {
                int num1 = 0;
                stringBuilder1.Append("<ul class='sub-menu'>");
                foreach (DataRow dataRow in dataSet1.Tables[0].Rows)
                {
                    this.page1 = dataSet1.Tables[0].Rows[num1]["menu_name"].ToString();
                    this.page2 = dataSet1.Tables[0].Rows[num1]["submenu_name"].ToString();
                    string[] strArrays1 = new string[] { "<li><a href='products_image1.aspx?page1=", base.Server.UrlEncode(this.page1), "&page2=", base.Server.UrlEncode(this.page2), "'><span class='mm-text'>", this.page2, "</span></a></li>" };
                    stringBuilder1.Append(string.Concat(strArrays1));
                    num1++;
                }
                stringBuilder1.Append("</ul>");
            }
            this.ltr2.Text = stringBuilder1.ToString();
            SqlDataAdapter sqlDataAdapter2 = new SqlDataAdapter("select * from submenu  where menu_name = 'Skin Care'", this.conn);
            DataSet dataSet2 = new DataSet();
            sqlDataAdapter2.Fill(dataSet2);
            StringBuilder stringBuilder2 = new StringBuilder();
            if (dataSet2.Tables[0].Rows.Count > 0)
            {
                int num2 = 0;
                stringBuilder2.Append("<ul class='sub-menu'>");
                foreach (DataRow row1 in dataSet2.Tables[0].Rows)
                {
                    this.page1 = dataSet2.Tables[0].Rows[num2]["menu_name"].ToString();
                    this.page2 = dataSet2.Tables[0].Rows[num2]["submenu_name"].ToString();
                    string[] strArrays2 = new string[] { "<li><a href='products_image1.aspx?page1=", base.Server.UrlEncode(this.page1), "&page2=", base.Server.UrlEncode(this.page2), "'><span class='mm-text'>", this.page2, "</span></a></li>" };
                    stringBuilder2.Append(string.Concat(strArrays2));
                    num2++;
                }
                stringBuilder2.Append("</ul>");
            }
            this.ltr3.Text = stringBuilder2.ToString();
            SqlDataAdapter sqlDataAdapter3 = new SqlDataAdapter("select * from submenu  where menu_name = 'Allopathy'", this.conn);
            DataSet dataSet3 = new DataSet();
            sqlDataAdapter3.Fill(dataSet3);
            StringBuilder stringBuilder3 = new StringBuilder();
            if (dataSet3.Tables[0].Rows.Count > 0)
            {
                int num3 = 0;
                stringBuilder3.Append("<ul class='sub-menu'>");
                foreach (DataRow dataRow1 in dataSet3.Tables[0].Rows)
                {
                    this.page1 = dataSet3.Tables[0].Rows[num3]["menu_name"].ToString();
                    this.page2 = dataSet3.Tables[0].Rows[num3]["submenu_name"].ToString();
                    string[] strArrays3 = new string[] { "<li><a href='products_image1.aspx?page1=", base.Server.UrlEncode(this.page1), "&page2=", base.Server.UrlEncode(this.page2), "'><span class='mm-text'>", this.page2, "</span></a></li>" };
                    stringBuilder3.Append(string.Concat(strArrays3));
                    num3++;
                }
                stringBuilder3.Append("</ul>");
            }
            this.ltr4.Text = stringBuilder3.ToString();
            SqlDataAdapter sqlDataAdapter4 = new SqlDataAdapter("select * from submenu  where menu_name = 'Ayurvedic'", this.conn);
            DataSet dataSet4 = new DataSet();
            sqlDataAdapter4.Fill(dataSet4);
            StringBuilder stringBuilder4 = new StringBuilder();
            if (dataSet4.Tables[0].Rows.Count > 0)
            {
                int num4 = 0;
                stringBuilder4.Append("<ul class='sub-menu'>");
                foreach (DataRow row2 in dataSet4.Tables[0].Rows)
                {
                    this.page1 = dataSet4.Tables[0].Rows[num4]["menu_name"].ToString();
                    this.page2 = dataSet4.Tables[0].Rows[num4]["submenu_name"].ToString();
                    string[] strArrays4 = new string[] { "<li><a href='products_image1.aspx?page1=", base.Server.UrlEncode(this.page1), "&page2=", base.Server.UrlEncode(this.page2), "'><span class='mm-text'>", this.page2, "</span></a></li>" };
                    stringBuilder4.Append(string.Concat(strArrays4));
                    num4++;
                }
                stringBuilder4.Append("</ul>");
            }
            this.ltr5.Text = stringBuilder4.ToString();
            SqlDataAdapter sqlDataAdapter5 = new SqlDataAdapter("select * from submenu  where menu_name = 'Others'", this.conn);
            DataSet dataSet5 = new DataSet();
            sqlDataAdapter5.Fill(dataSet5);
            StringBuilder stringBuilder5 = new StringBuilder();
            if (dataSet5.Tables[0].Rows.Count > 0)
            {
                int num5 = 0;
                stringBuilder5.Append("<ul class='sub-menu'>");
                foreach (DataRow dataRow2 in dataSet5.Tables[0].Rows)
                {
                    this.page1 = dataSet5.Tables[0].Rows[num5]["menu_name"].ToString();
                    this.page2 = dataSet5.Tables[0].Rows[num5]["submenu_name"].ToString();
                    string[] strArrays5 = new string[] { "<li><a href='products_image1.aspx?page1=", base.Server.UrlEncode(this.page1), "&page2=", base.Server.UrlEncode(this.page2), "'><span class='mm-text'>", this.page2, "</span></a></li>" };
                    stringBuilder5.Append(string.Concat(strArrays5));
                    num5++;
                }
                stringBuilder5.Append("</ul>");
            }
            this.ltr6.Text = stringBuilder5.ToString();
        }

        [ScriptMethod]
        [WebMethod]
        public static List<string> GetCompletionList(string prefixText, int count)
        {
            List<string> strs;
            using (SqlConnection sqlConnection = new SqlConnection())
            {
                sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;
                using (SqlCommand sqlCommand = new SqlCommand())
                {
                    sqlCommand.CommandText = "select distinct product_name from product_details where   product_name like @Search + '%'";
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

        protected void Page_Load(object sender, EventArgs e)
        {




            DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select top 1 hitcount from webhits order by id desc"));
            if (dataSet.Tables[0].Rows.Count > 0)
            {
                this.lblVisit.Text = dataSet.Tables[0].Rows[0]["hitcount"].ToString();
            }
            this.bind_menu();
            if (HttpContext.Current.Session["UserID"] == null)
            {

                lblName.Text = "";
                this.lblAmt.Text = "0.00";
                this.lblQty.Text = "0";

                this.li1.Visible = false;
                this.li2.Visible = false;

                this.li5.Visible = false;
                this.span1.Visible = false;

                this.panel2.Visible = false;

                this.panel1.Visible = true;

            }

            else
            {

                this.panel2.Visible = true;

                this.panel1.Visible = false;

                if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat("select * from tbl_login where upper(userid)='", HttpContext.Current.Session["UserID"].ToString().ToUpper(), "' and loginperson='SE'"))).Tables[0].Rows.Count <= 0)
                {
                    this.li1.Visible = true;
                    this.li2.Visible = true;

                }
                else
                {
                    this.li1.Visible = false;
                    this.li2.Visible = false;

                }
                this.span1.Visible = true;
                this.li5.Visible = true;

                SqlCommand sqlCommand = new SqlCommand(string.Concat("select sum(price*quantity) as price,sum(quantity) as quantity from cartdetails where upper(userid)='", HttpContext.Current.Session["UserID"].ToString().ToUpper(), "'"));
                DataSet dataSet1 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
                if (dataSet1.Tables[0].Rows.Count > 0)
                {
                    this.lblAmt.Text = dataSet1.Tables[0].Rows[0]["price"].ToString();
                    this.lblQty.Text = dataSet1.Tables[0].Rows[0]["quantity"].ToString();
                }
                else
                {
                    this.lblAmt.Text = "0.00";
                    this.lblQty.Text = "0";
                }




                if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat("select * from tbl_login where upper(userid)='", HttpContext.Current.Session["UserID"].ToString().ToUpper(), "' and loginperson='SE'"))).Tables[0].Rows.Count > 0)
                {
                    SqlCommand sqlCommand1 = new SqlCommand(string.Concat("select name from sr where assid='", HttpContext.Current.Session["UserID"].ToString(), "'"));
                    DataSet dataSet2 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand1);
                    if (dataSet2.Tables[0].Rows.Count <= 0)
                    {
                        this.lblName.Text = "";
                        return;
                    }
                    this.lblName.Text = dataSet2.Tables[0].Rows[0]["name"].ToString();
                    return;
                }
                SqlCommand sqlCommand2 = new SqlCommand(string.Concat("select fullname_first+' '+fullname_last as name from CustomerDetails where emailid='", HttpContext.Current.Session["UserID"].ToString(), "'"));
                DataSet dataSet3 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand2);
                if (dataSet3.Tables[0].Rows.Count <= 0)
                {
                    this.lblName.Text = "";
                    return;
                }
                this.lblName.Text = dataSet3.Tables[0].Rows[0]["name"].ToString();

            }

        }


        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }
        protected void lnk_click(object sender, EventArgs e)
        {


            if (txtSearch.Text.Trim() == "")
            {

                showmessage("Please write product name");
                txtSearch.Focus();
                return;


            }










        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {



            //SqlCommand cmdcheck = new SqlCommand("select product_name from product_details where upper(product_name)='" + txtSearch.Text.Trim().ToString().ToUpper() + "'");

            //DataSet dscheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck);

            //if (dscheck.Tables[0].Rows.Count == 0)
            //{
            //    showmessage("Please write valid product name");
            //    txtSearch.Focus();
            //    return;


            //}



            //Response.Redirect("Search.aspx?pname=" + Server.UrlEncode(txtSearch.Text.Trim().ToString().ToUpper()) + "");




        }









    }
}