using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;using System.Configuration;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Net;
using System.Net.Mail;
namespace purushottamecommerce.Admin
{
    public partial class Transfer2 : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat("select * from transfer where batchid='", this.lblBatch.Text.Trim(), "'"))).Tables[0].Rows.Count == 0)
            {
                DateTime universalTime = DateTime.Now.ToUniversalTime();
                DateTime dateTime = TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
                if (this.txtId.Text.Trim() == "")
                {
                 showmessage("Please write stockist  id");
             txtId.Focus();
                    return;
                }

                //if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat("select assid from  cof where assid='", this.txtId.Text.Trim(), "'"))).Tables[0].Rows.Count == 0)
                //{
                //    this.showmessage("Please write valid member id");
                //    this.txtId.Focus();
                //    return;
                //}


                SqlCommand cmd28 = new SqlCommand("select assid from  stockist where assid='" + txtId.Text.Trim() + "'");


                DataSet ds28 = clsDataElements.SelectStatement_passing_sqlcmd(cmd28);
                if (ds28.Tables[0].Rows.Count == 0)
                {
                    showmessage("Please write valid stockist id");
                 txtId.Focus();
                    return;

                }




                SqlCommand cmdsel = new SqlCommand("select isnull(status,'') as status from stockist where assid='" + txtId.Text.Trim() + "'");

                DataSet dssel = clsDataElements.SelectStatement_passing_sqlcmd(cmdsel);

                if (dssel.Tables[0].Rows[0]["status"].ToString().ToUpper() != "ACTIVE")
                {


                    showmessage("This  stockist id is not active");
                  txtId.Focus();
                    return;


                }



                foreach (GridViewRow gr in GridView1.Rows)
                {




                    TextBox txt = (TextBox)gr.FindControl("txtProduct2");

                    Label lblCode = (Label)gr.FindControl("lblCode");

        

                  



                    TextBox txtQty = (TextBox)gr.FindControl("txtQty");




               



                    if (txt.Text.Trim() == "")
                    {
                        showmessage("Please write  product name");
                        txt.Focus();
                        return;

                    }


                    SqlCommand cmd2 = new SqlCommand("select product_name from product_details where product_name='" + txt.Text.Trim() + "'");

                    DataSet ds2 = clsDataElements.SelectStatement_passing_sqlcmd(cmd2);


                    if (ds2.Tables[0].Rows.Count == 0)
                    {
                        showmessage("Please write valid product name");
                        txt.Focus();
                        return;



                    }


                    if (txtQty.Text.Trim() == "")
                    {
                        showmessage("Please write  quantity");
                        txtQty.Focus();
                        return;

                    }




                    decimal num40 = new decimal(0);
                    SqlCommand sqlCommand1 = new SqlCommand(string.Concat("select * from product_details where upper(product_code)='", lblCode.Text.ToString().ToUpper(), "'"));
                    DataSet dataSet1 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand1);
                    if (dataSet1.Tables[0].Rows.Count > 0)
                    {
                        num40 = (num40 + Convert.ToDecimal(dataSet1.Tables[0].Rows[0]["stock"])) + Convert.ToDecimal(dataSet1.Tables[0].Rows[0]["stock2"]);
                    }
                    DataTable dataTable = new DataTable();
                    SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat("select isnull(sum(quantity),0) as qty from orderdetails where upper(productid)='", lblCode.Text.ToString().ToUpper(), "' and  Status='Delivered'"), this.conn);
                    sqlDataAdapter.Fill(dataTable);
                    if (dataTable.Rows.Count > 0)
                    {
                        num40 -= Convert.ToDecimal(dataTable.Rows[0]["qty"]);
                    }
                    DataTable dataTable1 = new DataTable();
                    SqlDataAdapter sqlDataAdapter1 = new SqlDataAdapter(string.Concat("select isnull(sum(qty),0) as qty from transfer where upper(productcode)='", lblCode.Text.ToString().ToUpper(), "'"), this.conn);
                    sqlDataAdapter1.Fill(dataTable1);
                    if (dataTable1.Rows.Count > 0)
                    {
                        num40 -= Convert.ToDecimal(dataTable1.Rows[0]["qty"]);
                    }
                    if (num40 < Convert.ToDecimal(txtQty.Text.Trim()))
                    {


                        showmessage("Current stock of product " + txt.Text.Trim() + " is  " + num40 + " which is less than  the required quantity " + txtQty.Text.Trim() + " of this product.");
                        return;
                    }














                }









                foreach (GridViewRow gr in GridView1.Rows)
                {
                    TextBox txt = (TextBox)gr.FindControl("txtProduct2");

                    Label lblCode = (Label)gr.FindControl("lblCode");





                    TextBox txtQty = (TextBox)gr.FindControl("txtQty");




                    Label txtDp2 = (Label)gr.FindControl("txtDp2");

                    string query = "insert into transfer(productcode,qty,batchid,assid,type,productname,date) values ('" + lblCode.Text.Trim() + "','" + txtQty.Text.Trim() + "','" + lblBatch.Text.Trim() + "','" + txtId.Text.Trim() + "','STOCKIST','"+txt.Text.Trim()+"','" + Convert.ToDateTime(dateTime).ToString("dd-MMM-yyyy hh:mm:ss tt") + "')";


                    SqlCommand cmdin2 = new SqlCommand(query);

                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);




                }

              








            }


       


            Response.Write("<script>alert('Entered successfully.');window.location='Transfer2.aspx';</script>");

        
        
        
        
        }




        protected void gvDetails_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (ViewState["CurrentTable"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable"];
                DataRow drCurrentRow = null;
                int rowIndex = Convert.ToInt32(e.RowIndex);
                if (dt.Rows.Count > 1)
                {
                    dt.Rows.Remove(dt.Rows[rowIndex]);
                    drCurrentRow = dt.NewRow();
                    ViewState["CurrentTable"] = dt;
                    GridView1.DataSource = dt;
                    GridView1.DataBind();

                }
                SetPreviousData();



                TextBox2.Focus();





            }






        }








        protected void txt_change(object sender, EventArgs e)
        {

            TextBox txt = (TextBox)sender;
            GridViewRow gr = (GridViewRow)txt.NamingContainer;






            TextBox txtProduct2 = (TextBox)gr.FindControl("txtProduct2");

            Label lblCode = (Label)gr.FindControl("lblCode");




            TextBox txtQty = (TextBox)gr.FindControl("txtQty");






            SqlCommand cmd2 = new SqlCommand("select product_name from product_details where product_name='" + txt.Text.Trim() + "'");

            DataSet ds2 = clsDataElements.SelectStatement_passing_sqlcmd(cmd2);


            if (ds2.Tables[0].Rows.Count == 0)
            {
                showmessage("Please write valid product name");
                txt.Focus();
                return;



            }



            int k = 0;

            foreach (GridViewRow gr2 in GridView1.Rows)
            {




                TextBox txtProduct = (TextBox)gr2.FindControl("txtProduct2");


                if (txt.Text.ToString().ToUpper() == txtProduct.Text.ToString().ToUpper())
                {
                    k = k + 1;
                }



            }
            if (k >= 2)
            {
                showmessage("You can not write same product  name twice");
                txt.Text = "";
                TextBox2.Focus();
                return;

            }









            SqlCommand cmd = new SqlCommand("select product_code from product_details where product_name='" + txt.Text.Trim() + "'");

            DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);
            if (ds.Tables[0].Rows.Count > 0)
            {



                lblCode.Text = ds.Tables[0].Rows[0]["product_code"].ToString();

            }
            else
            {


     ;
                lblCode.Text = "";


            }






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
                    sqlCommand.CommandText = "select assid from stockist where   assid like @Search + '%'";
                    sqlCommand.Parameters.AddWithValue("@Search", prefixText);
                    sqlCommand.Connection = sqlConnection;
                    sqlConnection.Open();
                    List<string> strs1 = new List<string>();
                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            strs1.Add(sqlDataReader["assid"].ToString());
                        }
                    }
                    sqlConnection.Close();
                    strs = strs1;
                }
            }
            return strs;
        }






        [ScriptMethod]
        [WebMethod]
        public static List<string> GetCompletionList2(string prefixText, int count)
        {
            List<string> strs;
            using (SqlConnection sqlConnection = new SqlConnection())
            {
                sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;
                using (SqlCommand sqlCommand = new SqlCommand())
                {
                    sqlCommand.CommandText = "select product_name from product_details where   product_name like @Search + '%'";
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
            if (this.Session["AdminID"] == null || this.Session["AdminID"].ToString() == "")
            {
                base.Response.Redirect("../Login/Index.html");
                return;
            }
            if (!base.IsPostBack)
            {
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(new SqlCommand("update batchhits set hitcount=hitcount+1"));
                DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select top 1 hitcount from batchhits order by id desc"));
                this.lblBatch.Text = dataSet.Tables[0].Rows[0]["hitcount"].ToString();
                SetInitialRow();

              
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }

        protected void txtSpId_TextChanged(object sender, EventArgs e)
        {


            SqlCommand cmd28 = new SqlCommand("select name from  stockist where assid='" + txtId.Text.Trim() + "'");


            DataSet ds28 = clsDataElements.SelectStatement_passing_sqlcmd(cmd28);
            if (ds28.Tables[0].Rows.Count > 0)
            {
                txtName.Text = ds28.Tables[0].Rows[0]["name"].ToString();

            }

            else
            {

                showmessage("Please write valid stockist id.");
                txtId.Text = "";
                txtName.Text = "";
            }


        }


        private void SetInitialRow()
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("Column1", typeof(string)));
            dt.Columns.Add(new DataColumn("Column2", typeof(string)));
            dt.Columns.Add(new DataColumn("Column3", typeof(string)));


            dr = dt.NewRow();
            dr["RowNumber"] = 1;
            dr["Column1"] = string.Empty;
            dr["Column2"] = string.Empty;
            dr["Column3"] = string.Empty;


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







                        TextBox txt1 = (TextBox)GridView1.Rows[rowIndex].Cells[1].FindControl("txtProduct2");

                        Label txt2 = (Label)GridView1.Rows[rowIndex].Cells[1].FindControl("lblCode");


                        TextBox txt3 = (TextBox)GridView1.Rows[rowIndex].Cells[1].FindControl("txtQty");






                      


                        drCurrentRow = dtCurrentTable.NewRow();
                        drCurrentRow["RowNumber"] = i + 1;



                        dtCurrentTable.Rows[i - 1]["Column1"] = txt1.Text.Trim();
                        dtCurrentTable.Rows[i - 1]["Column2"] = txt2.Text.Trim();

                        dtCurrentTable.Rows[i - 1]["Column3"] = txt3.Text.Trim();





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








                        TextBox txt1 = (TextBox)GridView1.Rows[rowIndex].Cells[1].FindControl("txtProduct2");

                        Label txt2 = (Label)GridView1.Rows[rowIndex].Cells[1].FindControl("lblCode");


                        TextBox txt3 = (TextBox)GridView1.Rows[rowIndex].Cells[1].FindControl("txtQty");





                        txt1.Text = dt.Rows[i]["Column1"].ToString();

                        txt2.Text = dt.Rows[i]["Column2"].ToString();
                        txt3.Text = dt.Rows[i]["Column3"].ToString();


               






                        rowIndex++;
                    }
                }
            }
        }




        protected void btn_Click(object sender, EventArgs e)
        {


            AddNewRowToGrid();
            TextBox2.Focus();
        }



    }
}