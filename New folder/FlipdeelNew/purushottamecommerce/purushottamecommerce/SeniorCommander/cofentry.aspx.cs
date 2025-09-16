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
using System.Net;
using System.Text;
using System.IO;
namespace purushottamecommerce.Sc
{
    public partial class cofentry : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat("select * from cof where batchid='", this.lblBatch.Text.Trim(), "'"))).Tables[0].Rows.Count == 0)
            {
                DateTime universalTime = DateTime.Now.ToUniversalTime();
                DateTime dateTime = TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
                if (this.txtId.Text.Trim() == "")
                {
                    this.showmessage("Please write  id");
                    this.txtId.Focus();
                    return;
                }
                if (this.txtPass.Text.Trim() == "")
                {
                    this.showmessage("Please write password");
                    this.txtPass.Focus();
                    return;
                }
                if (this.txtName.Text.Trim() == "")
                {
                    this.showmessage("Please write name");
                    this.txtName.Focus();
                    return;
                }
                if (this.txtDate.Text.Trim() == "")
                {
                    this.showmessage("Please write date");
                    this.txtDate.Focus();
                    return;
                }
                if (this.txtSpId.Text.Trim() == "")
                {
                    this.showmessage("Please select sponsor id");
                    this.txtSpId.Focus();
                    return;
                }
                if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat("select assid from  cof where assid='", this.txtSpId.Text.Trim(), "'"))).Tables[0].Rows.Count == 0)
                {
                    this.showmessage("Please select valid sponsor id");
                    this.txtSpId.Focus();
                    return;
                }




                SqlCommand cmdsel = new SqlCommand("select isnull(status,'') as status from cof where assid='" + txtSpId.Text.Trim() + "'");

                DataSet dssel = clsDataElements.SelectStatement_passing_sqlcmd(cmdsel);

                if (dssel.Tables[0].Rows[0]["status"].ToString().ToUpper() != "ACTIVE")
                {


                    this.showmessage("This  sponsor id is not active");
                    this.txtSpId.Focus();
                    return;


                }

                if (this.txtContact.Text.Trim() != "" && this.txtContact.Text.Trim().Length != 10)
                {
                    this.showmessage("Please write 10 digit mobile no");
                    this.txtContact.Focus();
                    return;
                }



                if (this.txtEmail.Text.Trim() != "" && !(new Regex("^([\\w\\.\\-]+)@([\\w\\-]+)((\\.(\\w){2,3})+)$")).Match(this.txtEmail.Text.Trim()).Success)
                {
                    this.showmessage("Please write valid email id");
                    this.txtEmail.Focus();
                    return;
                }
                if (txtPan.Text.Trim() != "")
                {

                    if (this.txtPan.Text.Trim().Length != 10)
                    {
                        this.showmessage("Please write 10 digit pan no");
                        this.txtPan.Focus();
                        return;
                    }


                }
                if (txtAadhaar.Text.Trim() != "")
                {

                    if (this.txtAadhaar.Text.Trim().Length != 12)
                    {
                        this.showmessage("Please write 12 digit aadhaar No.");
                        this.txtAadhaar.Focus();
                        return;
                    }


                }
                if(ddlRank.SelectedItem.Text=="Select Rank")
                {
       this.showmessage("Please select rank");
                        this.ddlRank.Focus();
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
                    SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat("select isnull(sum(qty),0) as qty from transfer where upper(productcode)='", lblCode.Text.ToString().ToUpper(), "' and  assid='", Session["CofId"].ToString(), "'"), this.conn);
                    sqlDataAdapter.Fill(dataTable);
                    if (dataTable.Rows.Count > 0)
                    {
                        num40 += Convert.ToDecimal(dataTable.Rows[0]["qty"]);
                    }
                    DataTable dataTable1 = new DataTable();
                    SqlDataAdapter sqlDataAdapter1 = new SqlDataAdapter(string.Concat("select isnull(sum(qty),0) as qty from firstpur where upper(productid)='", lblCode.Text.ToString().ToUpper(), "' and  isnull(operatorid,'')='", Session["CofId"].ToString(), "'"), this.conn);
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


                if (Convert.ToDecimal( TextBox2.Text.Trim())<1000)
                {
                    showmessage("Total price must be more than 1000");
                    TextBox2.Focus();
                    return;

                }










                //string[] str = new string[35];
                //str[0] = "insert into cof( assid, password, name, date, batchid, status, address, contact, email, pan_no, aadhaar_no, account_no, account_type, ac_holder_name, bank_name, bank_branch, ifsc_code,ceoid) values('";
                //str[1] = this.txtId.Text.Trim();
                //str[2] = "','";
                //str[3] = this.txtPass.Text.Trim();
                //str[4] = "','";
                //str[5] = this.txtName.Text.Trim();
                //str[6] = "','";
                //DateTime dateTime1 = Convert.ToDateTime(dateTime);
                //str[7] = dateTime1.ToString("dd-MMM-yyyy");
                //str[8] = "','";
                //str[9] = this.lblBatch.Text.Trim();
                //str[10] = "','ACTIVE','";
                //str[11] = this.txtAddress.Text.Trim();
                //str[12] = "','";
                //str[13] = this.txtContact.Text.Trim();
                //str[14] = "','";
                //str[15] = this.txtEmail.Text.Trim();
                //str[16] = "','";
                //str[17] = this.txtPan.Text.Trim();
                //str[18] = "','";
                //str[19] = this.txtAadhaar.Text.Trim();
                //str[20] = "','";
                //str[21] = this.txtAccountNo.Text.Trim();
                //str[22] = "','";
                //str[23] = this.txtAccountType.Text.Trim();
                //str[24] = "','";
                //str[25] = this.txtAcHolderName.Text.Trim();
                //str[26] = "','";
                //str[27] = this.txtBankName.Text.Trim();
                //str[28] = "','";
                //str[29] = this.txtBranch.Text.Trim();
                //str[30] = "','";
                //str[31] = this.txtIFSCCode.Text.Trim();
                //str[32] = "','";
                //str[33] = this.txtSpId.Text.Trim();
                //str[34] = "')";
                //SqlCommand sqlCommand = new SqlCommand(string.Concat(str));
                //clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand);
                //string[] strArrays = new string[] { "insert into tbl_login(userid,password,loginperson,status) values('", this.txtId.Text.Trim(), "','", this.txtPass.Text.Trim(), "','COF','1')" };
                //SqlCommand sqlCommand1 = new SqlCommand(string.Concat(strArrays));
                //clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand1);







                SqlCommand cmd = new SqlCommand("cofentry");


                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@assid", txtId.Text.Trim());


                cmd.Parameters.AddWithValue("@password", txtPass.Text.Trim());

                cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@date", Convert.ToDateTime(dateTime).ToString("dd-MMM-yyyy"));
                cmd.Parameters.AddWithValue("@batchid", lblBatch.Text.Trim());

                cmd.Parameters.AddWithValue("@status", "ACTIVE");
                cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
                cmd.Parameters.AddWithValue("@contact", txtContact.Text.Trim());
                cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@pan_no", txtPan.Text.Trim());
                cmd.Parameters.AddWithValue("@aadhaar_no", txtAadhaar.Text.Trim());
                cmd.Parameters.AddWithValue("@account_no", txtAccountNo.Text.Trim());
                cmd.Parameters.AddWithValue("@account_type", txtAccountType.Text.Trim());
                cmd.Parameters.AddWithValue("@ac_holder_name", txtAcHolderName.Text.Trim());
                cmd.Parameters.AddWithValue("@bank_name", txtBankName.Text.Trim());
                cmd.Parameters.AddWithValue("@bank_branch", txtBranch.Text.Trim());
                cmd.Parameters.AddWithValue("@ifsc_code", txtIFSCCode.Text.Trim());



                cmd.Parameters.AddWithValue("@ceoid", txtSpId.Text.Trim());

                cmd.Parameters.AddWithValue("@rankid", ddlRank.SelectedItem.Value);
                cmd.Parameters.AddWithValue("@rankname", ddlRank.SelectedItem.Text);



                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmd);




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

                   //ViewState["invno"]=str2.ToString();

                SqlCommand cmdup = new SqlCommand("update cof set invoiceno='" + str2.ToString() + "',operatorid='"+Session["CofId"].ToString()+"' where assid='" + txtId.Text.Trim() + "'");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup);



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

                    string query = "insert into firstpur(productid,proname,qty,size,weight,price,totalprice,gst,mrp,invoiceno,assid,name,address,date,operatorid) values ('" + lblCode.Text.Trim() + "','" + txt.Text.Trim() + "','" + txtQty.Text.Trim() + "','" + txtSize.Text.Trim() + "','" + lblWeight.Text.Trim() + "','" + txtDp.Text.Trim() + "','" + txtDp2.Text.Trim() + "','" + lblGst.Text.Trim() + "','" + lblMrp.Text.Trim() + "','" + str2.ToString() + "','"+txtId.Text.Trim()+"','"+txtName.Text.Trim()+"','"+txtAddress.Text.Trim()+"','"+Convert.ToDateTime(dateTime).ToString("dd-MMM-yyyy hh:mm:ss tt")+"','"+Session["CofId"].ToString() +"')";


                    SqlCommand cmdin2 = new SqlCommand(query);

                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);




                }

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












                if (txtEmail.Text.Trim() != "")
                {


                    System.Net.Mail.MailAddress SendFrom = new MailAddress("info@purushottamayurved.in");
                    MailAddress SendTo = new MailAddress(txtEmail.Text.Trim());
                    MailMessage MyMessage = new MailMessage(SendFrom, SendTo);
                    MyMessage.IsBodyHtml = true;
                    MyMessage.Subject = "Joining Details of Pururshottam Ayurveda";
                    string strBody = "<table><tr><td><b>WELCOME TO PURUSHOTTAM AYURVED BUSINESS.</b></td></tr>";


                    strBody += "<tr><td><b> Your  id:" + txtId.Text.Trim() + ",Password:" + txtPass.Text.Trim() + ".</b></td></tr>";

                    strBody += "<tr><td><b> Click the below link to go to our website.</b></td></tr>";

                    strBody += "<tr><td><b> http://purushottamayurved.in</b></td></tr>";

                    strBody += "<tr><td><b> Thank you for choosing PURUSHOTTAM AYURVED BUSINESS.</b></td></tr>";

                    strBody += "<tr><td><b> This is sytem generated email.Plz don't reply to this mail id.</b></td></tr>";

                    strBody += "<tr><td><b>Any query feel free to call us:7001471431</b></td></tr>";
                    strBody += "<tr><td><b>Email:support@purushottamayurved.in</b></td></tr>";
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



                }



                string sURL = "https://103.229.250.200/smpp/sendsms?username=crdmok&password=dtl%2554321&to=" + txtContact.Text.Trim() + "&from=CRDMOK&text=Thank you for registering with us. Your ID: " + txtId.Text.Trim() + " Pin : " + txtPass.Text.Trim() + " Regards... CRDMOK";
                string sResponse = GetResponse(sURL);






            }

            SqlCommand cmdinv = new SqlCommand("select isnull(invoiceno,'') as invoiceno from cof where assid='"+txtId.Text.Trim()+"'");

            DataSet dsinv = clsDataElements.SelectStatement_passing_sqlcmd(cmdinv);
       


            Response.Write("<script>alert('Entered successfully.Your id and password has been sent to your mail.');window.location='CofEntry.aspx';window.open('Invoice/FirstInvoice.aspx?invno=" + dsinv.Tables[0].Rows[0]["invoiceno"].ToString() + "');</script>");

        
        
        
        
        }

        public static string GetResponse(string sURL)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(sURL);
            request.MaximumAutomaticRedirections = 4;
            request.Credentials = CredentialCache.DefaultCredentials;
            try
            {
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                Stream receiveStream = response.GetResponseStream(
                );
                StreamReader readStream = new StreamReader(receiveStream, Encoding.UTF8);
                string sResponse = readStream.ReadToEnd();
                response.Close();
                readStream.Close();
                return sResponse;
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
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
                    sqlCommand.CommandText = "select assid from cof where   assid like @Search + '%'";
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
                    sqlCommand.CommandText = "select distinct productname from transfer where assid='"+HttpContext.Current.Session["CofId"].ToString()+"' and  productname like @Search + '%'";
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
            if (Session["CofId"] == null || Session["CofId"].ToString() == "")
            {

                Response.Redirect("../Login/Index.html");

            }
            if (!base.IsPostBack)
            {
            
                SetInitialRow();

                ddlRank.Items.Insert(0, "Select Rank");
                DateTime universalTime = DateTime.Now.ToUniversalTime();
                DateTime dateTime = TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
                TextBox str = this.txtDate;
                DateTime dateTime1 = Convert.ToDateTime(dateTime);
                str.Text = dateTime1.ToString("dd-MMM-yyyy");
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
                string str1 = num8.ToString();
                object[] objArray = new object[] { str1, num7, num, num1, num2, num3, num4, num5, num6 };
                string str2 = string.Concat(objArray);
                string upper = str2.Substring(0, 6).ToUpper();
                string str3 = string.Concat("PU", upper);
                this.txtId.Text = str3.ToString();
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(new SqlCommand("update batchhits set hitcount=hitcount+1"));
                DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select top 1 hitcount from batchhits order by id desc"));
                this.lblBatch.Text = dataSet.Tables[0].Rows[0]["hitcount"].ToString();
                this.ViewState["id"] = "";
                if (this.Page.Request["id"] != null)
                {
                    this.ViewState["id"] = this.Page.Request["id"];
                    SqlCommand sqlCommand = new SqlCommand(string.Concat("select * from pending where id='", this.Page.Request["id"], "'"));
                    DataSet dataSet1 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
                    if (dataSet1.Tables[0].Rows.Count > 0)
                    {
                        this.txtName.Text = dataSet1.Tables[0].Rows[0]["name"].ToString();
                        this.txtAddress.Text = dataSet1.Tables[0].Rows[0]["ADDRESS"].ToString();
                        this.txtPass.Text = dataSet1.Tables[0].Rows[0]["password"].ToString();
                        this.txtContact.Text = dataSet1.Tables[0].Rows[0]["contact"].ToString();
                        this.txtEmail.Text = dataSet1.Tables[0].Rows[0]["email"].ToString();
                        this.txtPan.Text = dataSet1.Tables[0].Rows[0]["pan_no"].ToString();
                        this.txtAadhaar.Text = dataSet1.Tables[0].Rows[0]["aadhaar_no"].ToString();
                        this.txtAccountNo.Text = dataSet1.Tables[0].Rows[0]["account_no"].ToString();
                        this.txtAccountType.Text = dataSet1.Tables[0].Rows[0]["account_type"].ToString();
                        this.txtAcHolderName.Text = dataSet1.Tables[0].Rows[0]["ac_holder_name"].ToString();
                        this.txtBankName.Text = dataSet1.Tables[0].Rows[0]["bank_name"].ToString();
                        this.txtBranch.Text = dataSet1.Tables[0].Rows[0]["bank_branch"].ToString();
                        this.txtIFSCCode.Text = dataSet1.Tables[0].Rows[0]["ifsc_code"].ToString();
                    }
                }
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }

        protected void txtSpId_TextChanged(object sender, EventArgs e)
        {
            SqlCommand sqlCommand = new SqlCommand(string.Concat("select name from  cof where assid='", this.txtSpId.Text.Trim(), "'"));
            DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
            if (dataSet.Tables[0].Rows.Count <= 0)
            {
                this.txtSpName.Text = "";
                return;
            }
            this.txtSpName.Text = dataSet.Tables[0].Rows[0]["name"].ToString();


            SqlCommand cmd2 = new SqlCommand("select rankid from cof where assid='" + txtSpId.Text.Trim() + "'");
            DataSet ds2 = clsDataElements.SelectStatement_passing_sqlcmd(cmd2);

            if (ds2.Tables[0].Rows.Count > 0)
            {

                SqlCommand cmd22 = new SqlCommand("select isnull(special,'') as special from cof where assid='" + Session["CofId"].ToString() + "'");
                DataSet ds22 = clsDataElements.SelectStatement_passing_sqlcmd(cmd22);




                SqlCommand cmd20 = new SqlCommand();
                if (ds22.Tables[0].Rows[0]["special"].ToString().ToUpper() == "YES")
                {

                    cmd20 = new SqlCommand("select * from ranks where convert(int,rankid)<'" + Convert.ToInt32(ds2.Tables[0].Rows[0]["rankid"]) + "'");
                }

                else
                {

                    cmd20 = new SqlCommand("select * from ranks where convert(int,rankid)<'" + Convert.ToInt32(ds2.Tables[0].Rows[0]["rankid"]) + "' and rankid=1");

                }


                
                DataSet ds20 = clsDataElements.SelectStatement_passing_sqlcmd(cmd20);

            if (ds20.Tables[0].Rows.Count > 0)
            {

                ddlRank.Items.Clear();
                ddlRank.DataSource = ds20.Tables[0];
                ddlRank.DataTextField = "rankname";
                ddlRank.DataValueField = "rankid";
                ddlRank.DataBind();
            }
            else
            {
                ddlRank.Items.Clear();
                ddlRank.DataSource =null;
        
                ddlRank.DataBind();
                ddlRank.Items.Insert(0, "Select Rank");
            }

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



    }
}