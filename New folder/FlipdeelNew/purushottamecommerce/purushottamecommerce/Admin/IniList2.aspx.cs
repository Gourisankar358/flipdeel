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
    public partial class IniList2 : System.Web.UI.Page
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


        private void BindGrid()
        {
            try
            {


                SqlCommand cmd = new SqlCommand("initialreport2");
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

                }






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

            Response.Redirect("IniList2.aspx");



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
                GridView1.Columns[0].Visible = false;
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