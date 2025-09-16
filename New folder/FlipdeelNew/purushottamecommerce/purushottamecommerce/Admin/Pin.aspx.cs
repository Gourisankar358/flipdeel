using System;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
namespace purushottamecommerce.Admin
{
    public partial class Pin : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        private DataSet ds;

        private SqlDataAdapter da;

        private SqlCommand cmd;

        protected void Ddl_Name_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.Ddl_Name.SelectedItem.Text == "-Select-")
            {
                this.Ddl_Name.SelectedValue = "--Select Menu--";
                return;
            }
            string str = string.Concat("select menu_id,menu_name from menu where menu_name='", this.Ddl_Name.SelectedValue, "'");
            this.da = new SqlDataAdapter(str, this.conn);
            this.ds = new DataSet();
            this.da.Fill(this.ds, "menu");
            this.conn.Close();
            if (this.ds.Tables["menu"].Rows.Count > 0)
            {
                string str1 = string.Concat("Select  * from  menu where  menu_name='", this.Ddl_Name.SelectedValue, "'");
                this.da = new SqlDataAdapter(str1, this.conn);
                this.ds = new DataSet();
                this.da.Fill(this.ds, "menu");
                this.conn.Close();
                if (this.ds.Tables["menu"].Rows.Count > 0)
                {
                    HttpContext.Current.Session["menu_name"] = this.ds.Tables["menu"].Rows[0]["menu_name"].ToString();
                    HttpContext.Current.Session["menu_id"] = this.ds.Tables["menu"].Rows[0]["menu_id"].ToString();
                }
            }
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["filogin"] == null)
            {
                Response.Redirect("../Login/index.html");


            }
           
            if (!base.IsPostBack)
            {

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(new SqlCommand("update batchhits set hitcount=hitcount+1"));
                DataSet dataSet2 = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select hitcount from batchhits"));
                if (dataSet2.Tables[0].Rows.Count > 0)
                {
                    this.lblBatch.Text = dataSet2.Tables[0].Rows[0]["hitcount"].ToString();
                }






                this.da = new SqlDataAdapter("select menu_id,menu_name from menu order by menu_id ", this.conn);
                this.ds = new DataSet();
                this.da.Fill(this.ds, "menu");
                if (this.ds.Tables["menu"].Rows.Count > 0)
                {
                    this.Ddl_Name.DataSource = this.ds.Tables["menu"];
                    this.Ddl_Name.DataTextField = "menu_name";
                    this.Ddl_Name.DataValueField = "menu_id";
                    this.Ddl_Name.DataBind();
                }

                SetInitialRow();
           
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }




        private void SetInitialRow()
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("Column1", typeof(string)));


            dr = dt.NewRow();
            dr["RowNumber"] = 1;
            dr["Column1"] = string.Empty;




            dt.Rows.Add(dr);
            //dr = dt.NewRow();

            //Store the DataTable in ViewState
            ViewState["CurrentTable"] = dt;

            GridView1.DataSource = dt;
            GridView1.DataBind();
        }


        private void AddNewRowToGrid()
        {
            int rowIndex = 0;

            if (ViewState["CurrentTable"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                    {






                        TextBox txtNo = (TextBox)GridView1.Rows[rowIndex].Cells[1].FindControl("txtNo");





                        drCurrentRow = dtCurrentTable.NewRow();
                        drCurrentRow["RowNumber"] = i + 1;



                        dtCurrentTable.Rows[i - 1]["Column1"] = txtNo.Text.Trim();



                        rowIndex++;
                    }
                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable"] = dtCurrentTable;

                    GridView1.DataSource = dtCurrentTable;
                    GridView1.DataBind();
                }
            }
            else
            {
                Response.Write("ViewState is null");
            }

            //Set Previous Data on Postbacks
            SetPreviousData();
        }

        private void SetPreviousData()
        {
            int rowIndex = 0;
            if (ViewState["CurrentTable"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable"];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {






                        TextBox txtNo = (TextBox)GridView1.Rows[rowIndex].Cells[1].FindControl("txtNo");






                        txtNo.Text = dt.Rows[i]["Column1"].ToString();



                        rowIndex++;
                    }
                }
            }
        }




        protected void btn_Click(object sender, EventArgs e)
        {


            AddNewRowToGrid();

        }



        protected void btnSubmit_Click2(object sender, EventArgs e)
        {
            SqlCommand cmdcheck = new SqlCommand("select batchid from batch where batchid='" + lblBatch.Text.Trim() + "'");

            DataSet dscheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck);
            if (dscheck.Tables[0].Rows.Count == 0)
            {


                DateTime serverTime = DateTime.Now;

                DateTime utcTime = serverTime.ToUniversalTime();

                // convert it to Utc using timezone setting of server computer

                TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);


                foreach (GridViewRow gr in GridView1.Rows)
                {


                    TextBox lblNo = (TextBox)gr.FindControl("txtNo");

                    if (lblNo.Text.Trim() == "")
                    {
                        showmessage("Please write pin code.");

                        lblNo.Focus();
                        return;


                    }
                    if (lblNo.Text.Trim().Length !=6)
                    {
                        showmessage("Please write 6 digit pin code.");

                        lblNo.Focus();
                        return;


                    }
                }

                SqlCommand cmdin20 = new SqlCommand("insert into batch(batchid) values('" + lblBatch.Text.Trim() + "')");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin20);


                foreach (GridViewRow gr in GridView1.Rows)
                {


                    TextBox lblNo = (TextBox)gr.FindControl("txtNo");

                    SqlCommand cmdcheck2 = new SqlCommand("select pin from pincode where pin='" + lblNo.Text.Trim() + "' and upper(menu)='" + Ddl_Name.SelectedItem.Text.ToString().ToUpper() + "'");

            DataSet dscheck2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck2);
            if (dscheck2.Tables[0].Rows.Count == 0)
            {

                SqlCommand cmdin = new SqlCommand("insert into pincode(pin,menu,entrydate) values('" + lblNo.Text.Trim() + "','" + Ddl_Name.SelectedItem.Text + "','" + Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy hh:mm:ss tt") + "')");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);
            }

                  
                }





            }


            ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Entered successfully');window.location='Pin.aspx';", true);




        }














    }
}