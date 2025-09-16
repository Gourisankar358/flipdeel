using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Drawing;
namespace PHINIX.Admin
{
    public partial class List : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
 

                if (!IsPostBack)
                {
                    ViewState["trantype"] = "";
                    SqlCommand cmdupdate = new SqlCommand("update batchhits set hitcount=hitcount+1");
                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdupdate);

                    SqlCommand cmd48 = new SqlCommand("select top 1 hitcount from batchhits order by id desc");

                    DataSet ds48 = clsDataElements.SelectStatement_passing_sqlcmd(cmd48);
                    lblBatch.Text = ds48.Tables[0].Rows[0]["hitcount"].ToString();
                    SqlCommand cmd = new SqlCommand("select * from withdrawwallet2 where upper(isnull(active,''))='INITIATE' order by id desc");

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



                    SqlCommand cmdsum = new SqlCommand("select isnull(sum(charges),0) as amount from payment2");

                    DataSet dssum = clsDataElements.SelectStatement_passing_sqlcmd(cmdsum);

                    if (dssum.Tables[0].Rows.Count > 0)
                    {
                        Label2.Text = dssum.Tables[0].Rows[0]["amount"].ToString();

                    }
             



                }
           
        }
        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            SqlCommand cmd = new SqlCommand("select * from withdrawwallet2 where upper(isnull(active,''))='INITIATE' order by id desc");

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


        private void showmessage(string message)
        {
            string cleanmessage = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", "alert('" + cleanmessage + "');", true);


        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            //if (ddlType.SelectedItem.Text == "Select Transfer Type")
            //{
            //    showmessage("Please select transfer  type");
            //    ddlType.Focus();
            //    return;

            //}

            
            SqlCommand cmdnewcheck = new SqlCommand("select batchid from batch where batchid='" + lblBatch.Text.Trim() + "'");

            DataSet dsnewcheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdnewcheck);

            if (dsnewcheck.Tables[0].Rows.Count == 0)
            {
            if (TextBox1.Text.Trim() == "")
            {
                showmessage("Please write  password");
                TextBox1.Focus();
                return;


            }
            if (TextBox1.Text.Trim() != "Welcome@12345678#")
            {
                showmessage("Please write valid  password");
                TextBox1.Focus();
                return;


            }
            DateTime serverTime = DateTime.Now;

            DateTime utcTime = serverTime.ToUniversalTime();

            // convert it to Utc using timezone setting of server computer

            TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);


            SqlCommand cmdin = new SqlCommand("insert into batch(batchid) values('"+lblBatch.Text.Trim()+"')");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);

            foreach (GridViewRow gr in GridView1.Rows)
            {

                CheckBox chk = (CheckBox)gr.FindControl("chk");

                Label lblId = (Label)gr.FindControl("lblId");

                Label lblRs = (Label)gr.FindControl("lblRs");
                Label lblMode = (Label)gr.FindControl("lblMode");
                Label lblCharges = (Label)gr.FindControl("lblCharges");




        

                if (chk.Checked == true)
                {
         SqlCommand cmdcheck = new SqlCommand("select * from withdrawwallet2 where id='" + lblId.Text.Trim() + "' and upper(isnull(active,''))='YES'");

                    DataSet dscheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck);

                    if (dscheck.Tables[0].Rows.Count == 0)
                    {
                        SqlCommand cmdupdate = new SqlCommand("update withdrawwallet2 set active='YES',approvedate='" + Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy") + "' where id=" + lblId.Text.Trim() + "");

                        clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdupdate);


                        SqlCommand cmdinv20 = new SqlCommand("insert into payment2(amount,batchid,mode,date,charges) values('" + lblRs.Text.Trim() + "','" + lblBatch.Text.Trim() + "','" + lblMode.Text.Trim() + "','" + Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy") + "','" + lblCharges.Text.Trim() + "')");

                        clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdinv20);
                    }

                }


            }
            }



            //ViewState["currentpage"] = 1;


            //this.GetPageWise(1);


            ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Paid Successfully.');window.location='List.aspx';", true);









        }

 

        protected void btndelete_click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            string a = btn.CommandArgument;


            SqlCommand cmddel = new SqlCommand("delete from netbankingcharges where id='" + a + "'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmddel);

            ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Deleted successfully.');window.location='Charges.aspx';", true);

        }

        protected void Button4_Click(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            decimal d = 0;
            foreach (GridViewRow gr in GridView1.Rows)
            {

                CheckBox chk = (CheckBox)gr.FindControl("chk");
                chk.Checked = true;
                Label lblCharges = (Label)gr.FindControl("lblCharges");
                d = d + Convert.ToDecimal(lblCharges.Text);
            }

            lblTotal.Text = d.ToString("F2");
        }
        protected void chk_change(object sender, EventArgs e)
        {

            decimal d = 0;
            foreach (GridViewRow gr in GridView1.Rows)
            {

                CheckBox chk = (CheckBox)gr.FindControl("chk");
                
                Label lblCharges = (Label)gr.FindControl("lblCharges");
                if (chk.Checked == true)
                {
                    d = d + Convert.ToDecimal(lblCharges.Text);
                }
            }

            lblTotal.Text = d.ToString("F2");

        }

        protected void Button1_Click2(object sender, EventArgs e)
        {

            foreach (GridViewRow gr in GridView1.Rows)
            {

                CheckBox chk = (CheckBox)gr.FindControl("chk");
                chk.Checked = false;


            }
            lblTotal.Text ="0";
        }




        public override void VerifyRenderingInServerForm(Control control)
        {

        }
        protected void btn_Export_Click(object sender, EventArgs e)
        {

            GridView1.AllowPaging = false;
            GridView1.Visible = true;


            GridView1.GridLines = GridLines.Both;
            SqlCommand cmd = new SqlCommand("select * from withdrawwallet2 where upper(isnull(active,''))='INITIATE' order by id desc");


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




            if (GridView1.DataSource != null)
            {
              GridView1.Columns[0].Visible = false;
              GridView1.Columns[4].Visible = false;

                //GridView1.Columns[2].Visible = false;
                //GridView1.Columns[3].Visible = false;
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
                    string style = @"<style> .textmode { mso-number-format:\@; } </style>";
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


    
                if (TextBox1.Text.Trim() == "")
                {
                    showmessage("Please write  password");
                    TextBox1.Focus();
                    return;


                }
                if (TextBox1.Text.Trim() != "Welcome@12345678#")
                {
                    showmessage("Please write valid  password");
                    TextBox1.Focus();
                    return;


                }
                DateTime serverTime = DateTime.Now;

                DateTime utcTime = serverTime.ToUniversalTime();

                // convert it to Utc using timezone setting of server computer

                TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);


                foreach (GridViewRow gr in GridView1.Rows)
                {

                    CheckBox chk = (CheckBox)gr.FindControl("chk");

                    Label lblId = (Label)gr.FindControl("lblId");

                    Label lblRs = (Label)gr.FindControl("lblRs");
                    Label lblMode = (Label)gr.FindControl("lblMode");
                    Label Label2 = (Label)gr.FindControl("Label2");




                    if (chk.Checked == true)
                    {

                        SqlCommand cmdupdate = new SqlCommand("delete from withdrawwallet2 where batchid=" + Label2.Text.Trim() + "");

                        clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdupdate);

                        SqlCommand cmdupdate2 = new SqlCommand("delete from transfer4 where isnull(batchid,'')=" + Label2.Text.Trim() + "");

                        clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdupdate2);

                    }


                }
           



            //ViewState["currentpage"] = 1;


            //this.GetPageWise(1);


            ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Rejected Successfully.');window.location='List.aspx';", true);





        }









    }
}