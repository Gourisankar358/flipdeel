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
    public partial class PaidList2 : System.Web.UI.Page
    {

        CLSBAL balobj = new CLSBAL();
        protected void Page_Load(object sender, EventArgs e)
        {


            if (!IsPostBack)
            {
                BindGrid();
                int d11 = 0;
                int d12 = 0;
                int d13 = 0;
                int d14 = 0;
                int d15 = 0;
                int d16 = 0;
                int d17 = 0;
                int d18 = 0;



                d11 = Int32.Parse(DateTime.Now.Millisecond.ToString());


                d12 = Int32.Parse(DateTime.Now.Second.ToString()) + 25;
                d13 = Int32.Parse(DateTime.Now.Second.ToString()) + 112;
                d14 = Int32.Parse(DateTime.Now.Second.ToString()) + 199;
                d15 = Int32.Parse(DateTime.Now.Second.ToString()) + 161;
                d16 = Int32.Parse(DateTime.Now.Second.ToString()) + 12;
                d17 = Int32.Parse(DateTime.Now.Second.ToString()) + 15;
                d18 = Int32.Parse(DateTime.Now.Millisecond.ToString());
                Random newno1 = new Random();
                string ranno1 = newno1.Next(1111, 9999).ToString();
                string newpinno1 = ranno1 + d18 + d11 + d12 + d13 + d14 + d15 + d16 + d17;
                string pinnofinal1 = newpinno1.Substring(0, 2).ToUpper();




            }
        }


        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            BindGrid();
        }



        private void BindGrid()
        {
            try
            {


                SqlCommand cmd = new SqlCommand("paymententry2");
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@assid2", "");


                if (txtFrom.Text.Trim() != "")
                {
                    cmd.Parameters.AddWithValue("@fromdate", txtFrom.Text.Trim());
                }
                else
                {
                    cmd.Parameters.AddWithValue("@fromdate", "");


                }


                if (txtTo.Text.Trim() != "")
                {
                    cmd.Parameters.AddWithValue("@todate", txtTo.Text.Trim());
                }
                else
                {
                    cmd.Parameters.AddWithValue("@todate", "");
                }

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
                    showmessage("No records found");
                }


                SqlCommand cmd2 = new SqlCommand("totalpaymententry2");
                cmd2.CommandType = CommandType.StoredProcedure;
                cmd2.Parameters.AddWithValue("@assid2", "");
                if (txtFrom.Text.Trim() != "")
                {
                    cmd2.Parameters.AddWithValue("@fromdate", txtFrom.Text.Trim());
                }
                else
                {
                    cmd2.Parameters.AddWithValue("@fromdate", "");


                }


                if (txtTo.Text.Trim() != "")
                {
                    cmd2.Parameters.AddWithValue("@todate", txtTo.Text.Trim());
                }
                else
                {
                    cmd2.Parameters.AddWithValue("@todate", "");
                }

                DataSet ds2 = clsDataElements.SelectStatement_passing_sqlcmd(cmd2);
                if (ds2.Tables[0].Rows.Count > 0)
                {
                    lblTotal.Text = ds2.Tables[0].Rows[0]["amount"].ToString();



                }
                else
                {
                    lblTotal.Text = "0.00";
                }



            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Oops!! Error occured : " + ex.Message.ToString() + "');", true);
            }
        }
        private void BindGrid2()
        {
            try
            {


                SqlCommand cmd = new SqlCommand("excelpaymententry");
                cmd.CommandType = CommandType.StoredProcedure;
                //if (txt_id.Text.Trim() != "")
                //{
                //    cmd.Parameters.AddWithValue("@assid2", txt_id.Text.Trim());
                //}
                //else
                //{
                //    cmd.Parameters.AddWithValue("@assid2", "");


                //}
                if (txtFrom.Text.Trim() != "")
                {
                    cmd.Parameters.AddWithValue("@fromdate", txtFrom.Text.Trim());
                }
                else
                {
                    cmd.Parameters.AddWithValue("@fromdate", "");


                }


                if (txtTo.Text.Trim() != "")
                {
                    cmd.Parameters.AddWithValue("@todate", txtTo.Text.Trim());
                }
                else
                {
                    cmd.Parameters.AddWithValue("@todate", "");
                }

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
                    showmessage("No records found");
                }






            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Oops!! Error occured : " + ex.Message.ToString() + "');", true);
            }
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

            Response.Redirect("PaidList2.aspx");



        }





        public override void VerifyRenderingInServerForm(Control control)
        {

        }
        protected void btn_Export_Click(object sender, EventArgs e)
        {

            GridView1.AllowPaging = false;
            GridView1.Visible = true;


            GridView1.GridLines = GridLines.Both;
            this.BindGrid2();


            if (GridView1.DataSource != null)
            {
                GridView1.Columns[0].Visible = false;
                GridView1.Columns[2].Visible = false;
                GridView1.Columns[3].Visible = false;
                //GridView1.Columns[16].Visible = false;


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






        protected void Button3_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow gr in GridView1.Rows)
            {

                CheckBox chk = (CheckBox)gr.FindControl("chk");


                chk.Checked = true;

            }
            GridView1.Focus();


        }

        protected void Button4_Click(object sender, EventArgs e)
        {


            foreach (GridViewRow gr in GridView1.Rows)
            {

                CheckBox chk = (CheckBox)gr.FindControl("chk");


                chk.Checked = false;

            }
            GridView1.Focus();

        }
        protected void bt_click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string a = btn.CommandArgument;


            SqlCommand cmddel = new SqlCommand("delete from transfer where batchid='" + a.ToString() + "'");

            clsDataElements.SelectStatement_passing_sqlcmd(cmddel);

            SqlCommand cmddel2 = new SqlCommand("delete from payment where refid='" + a.ToString() + "'");

            clsDataElements.SelectStatement_passing_sqlcmd(cmddel2);

            SqlCommand cmddel4 = new SqlCommand("update withdrawwallet set active='',approvedate='' where refid='" + a.ToString() + "'");

            clsDataElements.SelectStatement_passing_sqlcmd(cmddel4);



            ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Record inserted successfully.');window.location='PaidList.aspx';", true);




        }
        protected void Button5_Click(object sender, EventArgs e)
        {
            DateTime serverTime = DateTime.Now;
            DateTime utcTime = serverTime.ToUniversalTime();

            TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);



            foreach (GridViewRow gr in GridView1.Rows)
            {

                CheckBox chk = (CheckBox)gr.FindControl("chk");
                Label lbl_ASSID = (Label)gr.FindControl("lbl_ASSID");
                Label lblId = (Label)gr.FindControl("lblId");
                Label lblPay = (Label)gr.FindControl("lblPay");
                TextBox txtHold = (TextBox)gr.FindControl("txtHold");




                Label lblPayId = (Label)gr.FindControl("lblPayId");


                Label lbl_NAME = (Label)gr.FindControl("lbl_NAME");


                Label lbl_MOBILE_NO9 = (Label)gr.FindControl("lbl_MOBILE_NO9");


                Label lblBank = (Label)gr.FindControl("lblBank");


                Label lblBranch = (Label)gr.FindControl("lblBranch");

                Label lblAc1 = (Label)gr.FindControl("lblAc1");


                Label lblAc2 = (Label)gr.FindControl("lblAc2");

                Label lblIfs = (Label)gr.FindControl("lblIfs");
                Label lblDue = (Label)gr.FindControl("lblDue");

                Label lblTds = (Label)gr.FindControl("lblTds");


                Label lblAdmin = (Label)gr.FindControl("lblAdmin");


                Label lblPayable = (Label)gr.FindControl("lblPayable");
                if (chk.Checked == true)
                {



                    SqlCommand cmd = new SqlCommand("payhold4");
                    cmd.CommandType = CommandType.StoredProcedure;


                    cmd.Parameters.AddWithValue("@reason", txtHold.Text.Trim());

                    cmd.Parameters.AddWithValue("@assid", lbl_ASSID.Text.Trim());





                    cmd.Parameters.AddWithValue("@due", lblDue.Text.Trim());
                    cmd.Parameters.AddWithValue("@tds", lblTds.Text.Trim());
                    cmd.Parameters.AddWithValue("@admin", lblAdmin.Text.Trim());
                    cmd.Parameters.AddWithValue("@final", lblPayable.Text.Trim());


                    cmd.Parameters.AddWithValue("@date", Convert.ToDateTime(localTime));



                    cmd.Parameters.AddWithValue("@batchid", lblBatch.Text);

                    cmd.Parameters.AddWithValue("@payid", lblPayId.Text);


                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmd);

                }



            }

            showmessage("Record inserted successfully");
            BindGrid();


        }

        protected void Button2_Click(object sender, EventArgs e)
        {

            Response.Redirect("PaidList2.aspx");
        }







    }
}