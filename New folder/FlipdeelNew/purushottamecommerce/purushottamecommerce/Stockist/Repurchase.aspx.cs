using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;

using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Net;
using System.Net.Mail;
namespace purushottamecommerce.Stockist
{
    public partial class Repurchase : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat("select * from salesummary where batchid='", this.lblBatch.Text.Trim(), "'"))).Tables[0].Rows.Count == 0)
            {
                DateTime universalTime = DateTime.Now.ToUniversalTime();
                DateTime dateTime = TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
                if (this.txtId.Text.Trim() == "")
                {
                    this.showmessage("Please write member id");
                    this.txtId.Focus();
                    return;
                }

                if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat("select assid from  cof where assid='", this.txtId.Text.Trim(), "'"))).Tables[0].Rows.Count == 0)
                {
                    this.showmessage("Please write valid member id");
                    this.txtId.Focus();
                    return;
                }



                if (this.txtName.Text.Trim() == "")
                {
                    this.showmessage("Please write name");
                    this.txtName.Focus();
                    return;
                }
   
            





                foreach (GridViewRow gr in GridView1.Rows)
                {




                    TextBox txt = (TextBox)gr.FindControl("txtProduct2");

                    Label lblCode = (Label)gr.FindControl("lblCode");

                    Label txtSize = (Label)gr.FindControl("txtSize");

                    Label lblWeight = (Label)gr.FindControl("lblWeight");


                    Label lblMrp = (Label)gr.FindControl("lblMrp");



                    Label txtDp = (Label)gr.FindControl("txtDp");



                    Label lblGst = (Label)gr.FindControl("lblGst");



                    TextBox txtQty = (TextBox)gr.FindControl("txtQty");




                    Label txtDp2 = (Label)gr.FindControl("txtDp2");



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

                    if (lblCode.Text.Trim() == "")
                    {
                        showmessage("Please select product code");
                        lblCode.Focus();
                        return;

                    }
















                    if (txtQty.Text.Trim() == "")
                    {
                        showmessage("Please write  quantity");
                        txtQty.Focus();
                        return;

                    }

                    decimal num40 = new decimal(0);
             
                    DataTable dataTable = new DataTable();
                    SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat("select isnull(sum(qty),0) as qty from transfer where upper(productcode)='", lblCode.Text.ToString().ToUpper(), "' and  assid='", Session["StockId"].ToString(), "'"), this.conn);
                    sqlDataAdapter.Fill(dataTable);
                    if (dataTable.Rows.Count > 0)
                    {
                        num40 += Convert.ToDecimal(dataTable.Rows[0]["qty"]);
                    }
                    DataTable dataTable1 = new DataTable();
                    SqlDataAdapter sqlDataAdapter1 = new SqlDataAdapter(string.Concat("select isnull(sum(quantity),0) as qty from sale where upper(productcode)='", lblCode.Text.ToString().ToUpper(), "' and  isnull(stockid,'')='", Session["StockId"].ToString(), "'"), this.conn);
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



                if (TextBox2.Text.Trim() == "")
                {
                    showmessage("Please write  total price");
                    TextBox2.Focus();
                    return;

                }



                int num = 0;
                int num1 = 0;
                int num2 = 0;
                int num3 = 0;
                int num4 = 0;
                int num5 = 0;
                int num6 = 0;
                int num7 = 0;
                int millisecond = DateTime.Now.Millisecond;
                num = int.Parse(millisecond.ToString());
                int second = DateTime.Now.Second;
                num1 = int.Parse(second.ToString()) + 25;
                int second1 = DateTime.Now.Second;
                num2 = int.Parse(second1.ToString()) + 112;
                int second2 = DateTime.Now.Second;
                num3 = int.Parse(second2.ToString()) + 199;
                int second3 = DateTime.Now.Second;
                num4 = int.Parse(second3.ToString()) + 161;
                int second4 = DateTime.Now.Second;
                num5 = int.Parse(second4.ToString()) + 12;
                int second5 = DateTime.Now.Second;
                num6 = int.Parse(second5.ToString()) + 15;
                int millisecond1 = DateTime.Now.Millisecond;
                num7 = int.Parse(millisecond1.ToString());
                int num8 = (new Random()).Next(1111, 9999);
                string str = num8.ToString();
                object[] objArray = new object[] { str, num7, num, num1, num2, num3, num4, num5, num6 };
                string str1 = string.Concat(objArray);
                string upper = str1.Substring(0, 6).ToUpper();
                string str2 = string.Concat("INV", upper);




                foreach (GridViewRow gr in GridView1.Rows)
                {
                    TextBox txt = (TextBox)gr.FindControl("txtProduct2");

                    Label lblCode = (Label)gr.FindControl("lblCode");

                    Label txtSize = (Label)gr.FindControl("txtSize");

                    Label lblWeight = (Label)gr.FindControl("lblWeight");


                    Label lblMrp = (Label)gr.FindControl("lblMrp");



                    Label txtDp = (Label)gr.FindControl("txtDp");



                    Label lblGst = (Label)gr.FindControl("lblGst");



                    TextBox txtQty = (TextBox)gr.FindControl("txtQty");




                    Label txtDp2 = (Label)gr.FindControl("txtDp2");

                    string query = "insert into sale(productcode,productname,quantity,size,weight,unitprice,price,gst,unitmrp,mrp,invoiceno,assid,name,address,date,stockid) values ('" + lblCode.Text.Trim() + "','" + txt.Text.Trim() + "','" + txtQty.Text.Trim() + "','" + txtSize.Text.Trim() + "','" + lblWeight.Text.Trim() + "','" + txtDp.Text.Trim() + "','" + txtDp2.Text.Trim() + "','" + lblGst.Text.Trim() + "','" + lblMrp.Text.Trim() + "','"+Convert.ToDecimal(Convert.ToDecimal(lblMrp.Text.Trim())*Convert.ToDecimal(txtQty.Text.Trim()))+"','" + str2.ToString() + "','"+txtId.Text.Trim()+"','"+txtName.Text.Trim()+"','"+txtAddress.Text.Trim()+"','"+Convert.ToDateTime(dateTime).ToString("dd-MMM-yyyy hh:mm:ss tt")+"','"+Session["StockId"].ToString() +"')";


                    SqlCommand cmdin2 = new SqlCommand(query);

                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);




                }



                SqlCommand cmdin4 = new SqlCommand("insert into salesummary(date,assid,stockid,batchid,invoiceno,amount) values('"+Convert.ToDateTime(dateTime).ToString("dd-MMM-yyyy hh:mm:ss tt")+"','"+txtId.Text.Trim()+"','"+Session["StockId"].ToString()+"','"+lblBatch.Text.Trim()+"','"+str2.ToString()+"','"+TextBox2.Text.Trim()+"')");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin4);

                SqlCommand cmdin5 = new SqlCommand("insert into comm(assid,date,com,type,fromid,active) values('" + Session["StockId"].ToString() + "','" + Convert.ToDateTime(dateTime).ToString("dd-MMM-yyyy hh:mm:ss tt") + "','" + Convert.ToDecimal(Convert.ToDecimal(TextBox2.Text)*2/100).ToString("F2") + "','STOCKIST COMMISSION','" + txtId.Text.Trim() + "','NO')");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin5);


                SqlCommand cmdrep = new SqlCommand("replevel");
                cmdrep.CommandType = CommandType.StoredProcedure;

                cmdrep.Parameters.AddWithValue("@ASSID", txtId.Text.Trim());
                cmdrep.Parameters.AddWithValue("@amount", TextBox2.Text.Trim());
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdrep);






                //if (this.ViewState["id"] != null)
                //{
                //    object[] objArray = new object[] { "update pending set active='YES',activedate='", null, null, null, null };
                //    object[] item = objArray;
                //    DateTime dateTime2 = Convert.ToDateTime(dateTime);
                //    item[1] = dateTime2.ToString("dd-MMM-yyyy");
                //    item[2] = "' where id='";
                //    item[3] = this.ViewState["id"];
                //    item[4] = "'";
                //    SqlCommand sqlCommand2 = new SqlCommand(string.Concat(item));
                //    clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand2);
                //}


















            }

            SqlCommand cmdinv = new SqlCommand("select isnull(invoiceno,'') as invoiceno from salesummary where batchid='"+lblBatch.Text.Trim()+"'");

            DataSet dsinv = clsDataElements.SelectStatement_passing_sqlcmd(cmdinv);
       


            Response.Write("<script>alert('Entered successfully.');window.location='Repurchase.aspx';window.open('Invoice/RepInvoice.aspx?invno=" + dsinv.Tables[0].Rows[0]["invoiceno"].ToString() + "');</script>");

        
        
        
        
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


                decimal d = 0;

                foreach (GridViewRow row in GridView1.Rows)
                {
                    Label txtdp4 = (Label)row.FindControl("txtDp2");



                    if (txtdp4.Text.Trim() != "")
                    {
                        d = d + Convert.ToDecimal(txtdp4.Text.Trim());
                    }



                }


                TextBox2.Text = d.ToString();


                TextBox2.Focus();






            }






        }








        protected void txt_change(object sender, EventArgs e)
        {

            TextBox txt = (TextBox)sender;
            GridViewRow gr = (GridViewRow)txt.NamingContainer;






            TextBox txtProduct2 = (TextBox)gr.FindControl("txtProduct2");

            Label lblCode = (Label)gr.FindControl("lblCode");

            Label txtSize = (Label)gr.FindControl("txtSize");

            Label lblWeight = (Label)gr.FindControl("lblWeight");


            Label lblMrp = (Label)gr.FindControl("lblMrp");



            Label txtDp = (Label)gr.FindControl("txtDp");



            Label lblGst = (Label)gr.FindControl("lblGst");



            TextBox txtQty = (TextBox)gr.FindControl("txtQty");




            Label txtDp2 = (Label)gr.FindControl("txtDp2");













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
                    k = k  +1;
                }



            }
            if (k >= 2)
            {
                showmessage("You can not write same product  name twice");
                txt.Text = "";
                TextBox2.Focus();
                return;

            }






            SqlCommand cmd = new SqlCommand("select * from product_details where product_name='" + txt.Text.Trim() + "'");

            DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);
            if (ds.Tables[0].Rows.Count > 0)
            {


                txtDp.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["price"]).ToString("F2");

                txtSize.Text = ds.Tables[0].Rows[0]["size"].ToString();

                lblMrp.Text = ds.Tables[0].Rows[0]["mrp"].ToString();

                lblGst.Text = ds.Tables[0].Rows[0]["gst"].ToString();

                lblWeight.Text = ds.Tables[0].Rows[0]["Weight"].ToString();
                lblCode.Text = ds.Tables[0].Rows[0]["product_code"].ToString();

            }
            else
            {


                txtDp.Text = "0";
                txtSize.Text = "";

                lblMrp.Text = "";
                lblGst.Text = "";
                lblWeight.Text = "";
                lblCode.Text = "";


            }



            if (txtQty.Text != "" && txtDp.Text != "")
            {

                txtDp2.Text = (Convert.ToDecimal(txtQty.Text) * Convert.ToDecimal(txtDp.Text)).ToString("F2");


            }

            else
            {
                txtDp2.Text = "";
            }


            decimal d = 0;
     
            foreach (GridViewRow row in GridView1.Rows)
            {
                Label txtdp4 = (Label)row.FindControl("txtDp2");



                if (txtdp4.Text.Trim() != "")
                {
                    d = d + Convert.ToDecimal(txtdp4.Text.Trim());
                }



            }


            TextBox2.Text = d.ToString();


            TextBox2.Focus();



        }










        protected void txt2_change(object sender, EventArgs e)
        {

            TextBox txt = (TextBox)sender;
            GridViewRow gr = (GridViewRow)txt.NamingContainer;



            TextBox txtProduct2 = (TextBox)gr.FindControl("txtProduct2");

            Label lblCode = (Label)gr.FindControl("lblCode");

            Label txtSize = (Label)gr.FindControl("txtSize");

            Label lblWeight = (Label)gr.FindControl("lblWeight");


            Label lblMrp = (Label)gr.FindControl("lblMrp");



            Label txtDp = (Label)gr.FindControl("txtDp");



            Label lblGst = (Label)gr.FindControl("lblGst");



            TextBox txtQty = (TextBox)gr.FindControl("txtQty");




            Label txtDp2 = (Label)gr.FindControl("txtDp2");







            if (txtQty.Text != "" && txtDp.Text != "")
            {

                txtDp2.Text = (Convert.ToDecimal(txtQty.Text) * Convert.ToDecimal(txtDp.Text)).ToString("F2");


            }

            else
            {
                txtDp2.Text = "";
            }

            decimal d = 0;
            decimal d2 = 0;
            foreach (GridViewRow row in GridView1.Rows)
            {
                Label txtdp4 = (Label)row.FindControl("txtDp2");



                if (txtdp4.Text.Trim() != "")
                {
                    d = d + Convert.ToDecimal(txtdp4.Text.Trim());
                }



            }


            TextBox2.Text = d.ToString();

            TextBox2.Focus();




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
                    sqlCommand.CommandText = "select distinct productname from transfer where assid='" + HttpContext.Current.Session["StockId"].ToString() + "' and  productname like @Search + '%'";
                    sqlCommand.Parameters.AddWithValue("@Search", prefixText);
                    sqlCommand.Connection = sqlConnection;
                    sqlConnection.Open();
                    List<string> strs1 = new List<string>();
                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            strs1.Add(sqlDataReader["productname"].ToString());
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
            if (Session["StockId"] == null || Session["StockId"].ToString() == "")
            {

                Response.Redirect("../Login/Index.html");

            }
            if (!base.IsPostBack)
            {
            
                SetInitialRow();

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(new SqlCommand("update batchhits set hitcount=hitcount+1"));
                DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select top 1 hitcount from batchhits order by id desc"));
                this.lblBatch.Text = dataSet.Tables[0].Rows[0]["hitcount"].ToString();
                this.ViewState["id"] = "";
               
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
            dt.Columns.Add(new DataColumn("Column2", typeof(string)));
            dt.Columns.Add(new DataColumn("Column3", typeof(string)));
            dt.Columns.Add(new DataColumn("Column4", typeof(string)));
            dt.Columns.Add(new DataColumn("Column5", typeof(string)));
            dt.Columns.Add(new DataColumn("Column6", typeof(string)));
            dt.Columns.Add(new DataColumn("Column7", typeof(string)));
            dt.Columns.Add(new DataColumn("Column8", typeof(string)));
            dt.Columns.Add(new DataColumn("Column9", typeof(string)));

            dr = dt.NewRow();
            dr["RowNumber"] = 1;
            dr["Column1"] = string.Empty;
            dr["Column2"] = string.Empty;
            dr["Column3"] = string.Empty;
            dr["Column4"] = string.Empty;
            dr["Column5"] = string.Empty;
            dr["Column6"] = string.Empty;
            dr["Column7"] = string.Empty;
            dr["Column8"] = string.Empty;
            dr["Column9"] = string.Empty;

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

                        Label txt3 = (Label)GridView1.Rows[rowIndex].Cells[1].FindControl("txtSize");

                        Label txt4 = (Label)GridView1.Rows[rowIndex].Cells[1].FindControl("lblWeight");


                        Label txt5 = (Label)GridView1.Rows[rowIndex].Cells[1].FindControl("lblMrp");



                        Label txt6 = (Label)GridView1.Rows[rowIndex].Cells[1].FindControl("txtDp");



                        Label txt7 = (Label)GridView1.Rows[rowIndex].Cells[1].FindControl("lblGst");



                        TextBox txt8 = (TextBox)GridView1.Rows[rowIndex].Cells[1].FindControl("txtQty");




                        Label txt9 = (Label)GridView1.Rows[rowIndex].Cells[1].FindControl("txtDp2");


                      


                        drCurrentRow = dtCurrentTable.NewRow();
                        drCurrentRow["RowNumber"] = i + 1;



                        dtCurrentTable.Rows[i - 1]["Column1"] = txt1.Text.Trim();
                        dtCurrentTable.Rows[i - 1]["Column2"] = txt2.Text.Trim();

                        dtCurrentTable.Rows[i - 1]["Column3"] = txt3.Text.Trim();



                        dtCurrentTable.Rows[i - 1]["Column4"] = txt4.Text.Trim();

                        dtCurrentTable.Rows[i - 1]["Column5"] = txt5.Text.Trim();

                        dtCurrentTable.Rows[i - 1]["Column6"] = txt6.Text.Trim();

                        dtCurrentTable.Rows[i - 1]["Column7"] = txt7.Text.Trim();
                        dtCurrentTable.Rows[i - 1]["Column8"] = txt8.Text.Trim();
                        dtCurrentTable.Rows[i - 1]["Column9"] = txt9.Text.Trim();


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

                        Label txt3 = (Label)GridView1.Rows[rowIndex].Cells[1].FindControl("txtSize");

                        Label txt4 = (Label)GridView1.Rows[rowIndex].Cells[1].FindControl("lblWeight");


                        Label txt5 = (Label)GridView1.Rows[rowIndex].Cells[1].FindControl("lblMrp");



                        Label txt6 = (Label)GridView1.Rows[rowIndex].Cells[1].FindControl("txtDp");



                        Label txt7 = (Label)GridView1.Rows[rowIndex].Cells[1].FindControl("lblGst");



                        TextBox txt8 = (TextBox)GridView1.Rows[rowIndex].Cells[1].FindControl("txtQty");




                        Label txt9 = (Label)GridView1.Rows[rowIndex].Cells[1].FindControl("txtDp2");




                        txt1.Text = dt.Rows[i]["Column1"].ToString();

                        txt2.Text = dt.Rows[i]["Column2"].ToString();
                        txt3.Text = dt.Rows[i]["Column3"].ToString();


                        txt4.Text = dt.Rows[i]["Column4"].ToString();

                        txt5.Text = dt.Rows[i]["Column5"].ToString();

                        txt6.Text = dt.Rows[i]["Column6"].ToString();
                        txt7.Text = dt.Rows[i]["Column7"].ToString();
                        txt8.Text = dt.Rows[i]["Column8"].ToString();

                        txt9.Text = dt.Rows[i]["Column9"].ToString();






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

        protected void txtId_TextChanged(object sender, EventArgs e)
        {
            if (txtId.Text.Trim() != "")
            {

                SqlCommand cmdname = new SqlCommand("select assid,name,address from cof where assid='" + txtId.Text.Trim() + "'");

                DataSet dsname = clsDataElements.SelectStatement_passing_sqlcmd(cmdname);

                if (dsname.Tables[0].Rows.Count > 0)
                {
                    txtName.Text = dsname.Tables[0].Rows[0]["name"].ToString();
                    txtAddress.Text = dsname.Tables[0].Rows[0]["address"].ToString();

                }

                else
                {

                    showmessage("Please write valid member id");

                    txtId.Text = "";
                    txtName.Text = "";
                    txtAddress.Text = "";
                }


            }
            else
            {
                txtName.Text = "";
                txtAddress.Text = "";
            }




        }










    }
}