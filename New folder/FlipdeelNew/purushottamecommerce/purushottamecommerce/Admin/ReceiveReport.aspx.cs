using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Text;
using System.Drawing;
namespace purushottamecommerce.Admin
{
    public partial class ReceiveReport : System.Web.UI.Page
    {
        CLSBAL balobj = new CLSBAL();
        protected void Page_Load(object sender, EventArgs e)
        {


            if (!IsPostBack)
            {


                BindGrid();
            }
        }
        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            BindGrid();
        }
        protected void bt_click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string a = btn.CommandArgument;

            GridViewRow row = (GridViewRow)btn.NamingContainer;


            DateTime serverTime = DateTime.Now;

            DateTime utcTime = serverTime.ToUniversalTime();

            // convert it to Utc using timezone setting of server computer

            TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);




            SqlCommand cmdinv2 = new SqlCommand("update giftachieve set pay='YES',paydate='" + Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy hh:mm:ss tt") + "' where id='" + a + "'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdinv2);







            BindGrid();
            showmessage("Paid Successfully");

        }



        private void BindGrid()
        {
            try
            {


                string query = "select  * from transfer4 where type='Credit' and transferid='admin'";


                if (txtFrom.Text.Trim() != "" && txtTo.Text.Trim() != "")
                {
                    query += " and (cast(date as date) between '" + Convert.ToDateTime(txtFrom.Text).ToString("dd-MMM-yyyy") + "' and '" + Convert.ToDateTime(txtTo.Text).ToString("dd-MMM-yyyy") + "')";

                }

                query += " order by id desc";
                SqlCommand cmd = new SqlCommand(query);




                DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    GridView1.DataSource = ds.Tables[0];
                    GridView1.DataBind();







                }
                else
                {
                    GridView1.DataSource = null;
                    GridView1.DataBind();

                }





                string query2 = "select  isnull(sum(amount),0) as amount from transfer4 where type='Credit' and transferid='admin'";


                if (txtFrom.Text.Trim() != "" && txtTo.Text.Trim() != "")
                {
                    query2 += " and (cast(date as date) between '" + Convert.ToDateTime(txtFrom.Text).ToString("dd-MMM-yyyy") + "' and '" + Convert.ToDateTime(txtTo.Text).ToString("dd-MMM-yyyy") + "')";

                }


                SqlCommand cmd2 = new SqlCommand(query2);




                DataSet ds2 = clsDataElements.SelectStatement_passing_sqlcmd(cmd2);
                if (ds2.Tables[0].Rows.Count > 0)
                {
                    lblTotal.Text = ds2.Tables[0].Rows[0]["amount"].ToString();



                  



                }
                else
                {
                    lblTotal.Text = "0.00";

                }









                //SqlCommand cmd2 = new SqlCommand("withinvestmentreportpend4");
                //cmd2.CommandType = CommandType.StoredProcedure;
                //if (txt_id.Text.Trim() != "")
                //{
                //    cmd2.Parameters.AddWithValue("@assid2", txt_id.Text.Trim());
                //}
                //else
                //{
                //    cmd2.Parameters.AddWithValue("@assid2", "");


                //}

                //cmd2.Parameters.AddWithValue("@invid", "");



                //if (txtFrom.Text.Trim() != "")
                //{
                //    cmd2.Parameters.AddWithValue("@fromdate", txtFrom.Text.Trim());
                //}
                //else
                //{
                //    cmd2.Parameters.AddWithValue("@fromdate", "");


                //}


                //if (txtTo.Text.Trim() != "")
                //{
                //    cmd2.Parameters.AddWithValue("@todate", txtTo.Text.Trim());
                //}
                //else
                //{
                //    cmd2.Parameters.AddWithValue("@todate", "");


                //}






                //DataSet ds2 = clsDataElements.SelectStatement_passing_sqlcmd(cmd2);
                //if (ds2.Tables[0].Rows.Count > 0)
                //{
                //    lblTotal.Text = Convert.ToDecimal(ds2.Tables[0].Rows[0]["amount"]).ToString("F2");





                //}
                //else
                //{

                //    lblTotal.Text = "0";

                //}




            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Oops!! Error occured : " + ex.Message.ToString() + "');", true);
            }
        }

        decimal total = 0;
        protected void gvEmp_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    total += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Amount"));
            //}
            //if (e.Row.RowType == DataControlRowType.Footer)
            //{
            //    Label lblamount = (Label)e.Row.FindControl("lblTotal");
            //    lblamount.Text = total.ToString();
            //}
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCompletionList(string prefixText, int count)
        {
            using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;

                using (SqlCommand com = new SqlCommand())
                {
                    com.CommandText = "select distinct assid from tbl_associatemaster where " + "assid like @Search + '%'";

                    com.Parameters.AddWithValue("@Search", prefixText);
                    com.Connection = conn;
                    conn.Open();
                    List<string> countryNames = new List<string>();
                    using (SqlDataReader sdr = com.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            countryNames.Add(sdr["assid"].ToString());
                        }
                    }
                    conn.Close();
                    return countryNames;


                }

            }

        }





        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCompletionList4(string prefixText, int count)
        {
            using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;

                using (SqlCommand com = new SqlCommand())
                {
                    com.CommandText = "select distinct investmentid from investment where type='Repurchase' and " + "investmentid like @Search + '%'";

                    com.Parameters.AddWithValue("@Search", prefixText);
                    com.Connection = conn;
                    conn.Open();
                    List<string> countryNames = new List<string>();
                    using (SqlDataReader sdr = com.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            countryNames.Add(sdr["investmentid"].ToString());
                        }
                    }
                    conn.Close();
                    return countryNames;


                }

            }

        }










        private void showmessage(string message)
        {
            string cleanmessage = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", "alert('" + cleanmessage + "');", true);
        }
        protected void btn_serch_Click(object sender, EventArgs e)
        {
            try
            {




                if (txtFrom.Text.Trim() == "" && txtTo.Text.Trim() != "")
                {
                    showmessage("Please write both from and to date");
                    txtFrom.Focus();
                    return;

                }


                if (txtFrom.Text.Trim() != "" && txtTo.Text.Trim() == "")
                {
                    showmessage("Please write both from and to date");
                    txtFrom.Focus();
                    return;

                }





                if (txtFrom.Text.Trim() != "" && txtTo.Text.Trim() != "")
                {

                    DateTime date1 = Convert.ToDateTime(txtFrom.Text);
                    DateTime date2 = Convert.ToDateTime(txtTo.Text);

                    if (date1 > date2)
                    {


                        showmessage("From date can't be greater than to date");
                        txtFrom.Focus();
                        return;



                    }






                }






                BindGrid();







            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Oops!! Error occured : " + ex.Message.ToString() + "');", true);
            }

        }

        protected void btn_reset_Click(object sender, EventArgs e)
        {

            Response.Redirect("ReceiveReport.aspx");



        }


        public override void VerifyRenderingInServerForm(Control control)
        {

        }
        protected void btn_Export_Click(object sender, EventArgs e)
        {

            GridView1.AllowPaging = false;
            GridView1.Visible = true;


            GridView1.GridLines = GridLines.Both;
            this.BindGrid();


            if (GridView1.DataSource != null)
            {

                GridView1.HeaderRow.BackColor = Color.White;
                foreach (TableCell cell in GridView1.HeaderRow.Cells)
                {
                    cell.BackColor = GridView1.HeaderStyle.BackColor;
                }
                foreach (GridViewRow row in GridView1.Rows)
                {



                    row.BackColor = Color.White;
                    foreach (TableCell cell in row.Cells)
                    {
                        if (row.RowIndex % 2 == 0)
                        {
                            cell.BackColor = GridView1.AlternatingRowStyle.BackColor;
                        }
                        else
                        {
                            cell.BackColor = GridView1.RowStyle.BackColor;
                        }
                        cell.CssClass = "textmode";
                    }
                }


                Response.Clear();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", "attachment;filename=Report.xls");
                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                using (StringWriter sw = new StringWriter())
                {
                    HtmlTextWriter hw = new HtmlTextWriter(sw);

                    //To Export all pages


                    GridView1.RenderControl(hw);

                    //style to format numbers to string
                    string style = @"<style> .textmode { } </style>";
                    Response.Write(style);
                    Response.Output.Write(sw.ToString());
                    Response.Flush();
                    Response.End();


                }

            }

            else
            {

                showmessage("No records found");
            }




        }





    }
}