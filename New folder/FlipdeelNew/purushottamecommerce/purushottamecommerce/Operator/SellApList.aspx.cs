using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

using System.Drawing.Imaging;
using System.IO;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;using System.Configuration;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
namespace purushottamecommerce.Operator
{
    public partial class SellApList : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        private string filename1;

        private string imageurl1;

        private string filename2;

        private string imageurl2;

        private string filename3;

        private string imageurl3;

        private string filename4;

        private string imageurl4;
        private void BindDropDownList(DropDownList ddl, string query, string text, string value, string defaultText)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["con"].ConnectionString;
            SqlCommand sqlCommand = new SqlCommand(query);
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter())
                {
                    sqlCommand.Connection = sqlConnection;
                    sqlConnection.Open();
                    ddl.DataSource = sqlCommand.ExecuteReader();
                    ddl.DataTextField = text;
                    ddl.DataValueField = value;
                    ddl.DataBind();
                    sqlConnection.Close();
                }
            }
            ddl.Items.Insert(0, new ListItem(defaultText, "0"));
        }

        public void BindGrid()
        {
            string str = "select * from product_details where 1=1 and operatorid<>'FLIPDEEL' and upper(isnull(status,''))='APPROVED'";
            if (this.txtCode.Text.Trim() != "")
            {
                str = string.Concat(str, " and product_code='", this.txtCode.Text.Trim(), "'");
            }
            if (this.txtName.Text.Trim() != "")
            {
                str = string.Concat(str, " and product_name='", this.txtName.Text.Trim(), "'");
            }
            if (this.ddl_Menu.SelectedItem.Text != "" && this.ddl_Menu.SelectedItem.Text != "Select Menu")
            {
                str = string.Concat(str, " and menu_name='", this.ddl_Menu.SelectedItem.Text, "'");
            }
            if (this.ddl_Submenu.SelectedItem.Text != "" && this.ddl_Submenu.SelectedItem.Text != "Select Sub-Menu")
            {
                str = string.Concat(str, " and sub_menu='", this.ddl_Submenu.SelectedItem.Text, "'");
            }

            if (this.txtMob.Text.Trim() != "")
            {
                str = string.Concat(str, " and operatorid='", this.txtMob.Text.Trim(), "'");
            }


            if (this.txtSelName.Text.Trim() != "")
            {
                str = string.Concat(str, " and opname='", this.txtSelName.Text.Trim(), "'");
            }



            str = string.Concat(str, " order by cast(apdate as datetime) desc");
            DataTable dataTable = new DataTable();
            (new SqlDataAdapter(str, this.conn)).Fill(dataTable);
            if (dataTable.Rows.Count <= 0)
            {
                this.grdview_menutype.DataSource = null;
                this.grdview_menutype.DataBind();
                return;
            }
            this.grdview_menutype.DataSource = dataTable;
            this.grdview_menutype.DataBind();
            foreach (GridViewRow row in this.grdview_menutype.Rows)
            {
                Label label = (Label)row.FindControl("lblproduct_code");
                Label lblproduct_name = (Label)row.FindControl("lblproduct_name");

                Label label1 = (Label)row.FindControl("lblStock");
                Label label2 = (Label)row.FindControl("lblStock2");
                //Label str1 = (Label)row.FindControl("lblStock4");
                //Label str2 = (Label)row.FindControl("lblStock5");
                Label label3 = (Label)row.FindControl("lblWeight");

                Label lblOpId = (Label)row.FindControl("lblOpId");





                Label lblCat = (Label)row.FindControl("lblCat");



                lblCat.Text = "";

                SqlCommand cmdcat = new SqlCommand("select distinct catname from procat where proname='" + lblproduct_name.Text.Trim() + "' and operatorid='" + lblOpId.Text.Trim() + "' order by catname");


                DataSet dscat = clsDataElements.SelectStatement_passing_sqlcmd(cmdcat);

                if (dscat.Tables[0].Rows.Count > 0)
                {


                    for (int i = 0; i < dscat.Tables[0].Rows.Count; i++)
                    {

                        if (i == 0)
                        {
                            lblCat.Text += dscat.Tables[0].Rows[i]["catname"].ToString();

                        }
                        else
                        {


                            lblCat.Text += "," + dscat.Tables[0].Rows[i]["catname"].ToString();
                        }

                    }





                }









                Label lblSize = (Label)row.FindControl("lblSize");
                Label lblAge = (Label)row.FindControl("lblAge");
                lblSize.Text = "";


                SqlCommand cmdsize = new SqlCommand("select distinct size from prosize where proname='" + lblproduct_name.Text.Trim() + "' and operatorid='" + lblOpId.Text.Trim() + "' order by size");


                DataSet dssize = clsDataElements.SelectStatement_passing_sqlcmd(cmdsize);

                if (dssize.Tables[0].Rows.Count > 0)
                {


                    for (int i = 0; i < dssize.Tables[0].Rows.Count; i++)
                    {

                        if (i == 0)
                        {
                            lblSize.Text += dssize.Tables[0].Rows[i]["size"].ToString();

                        }
                        else
                        {


                            lblSize.Text += "," + dssize.Tables[0].Rows[i]["size"].ToString();
                        }

                    }





                }




                lblAge.Text = "";


                SqlCommand cmdAge = new SqlCommand("select distinct Age from proage where proname='" + lblproduct_name.Text.Trim() + "' and operatorid='" + lblOpId.Text.Trim() + "' order by Age");


                DataSet dsAge = clsDataElements.SelectStatement_passing_sqlcmd(cmdAge);

                if (dsAge.Tables[0].Rows.Count > 0)
                {


                    for (int i = 0; i < dsAge.Tables[0].Rows.Count; i++)
                    {

                        if (i == 0)
                        {
                            lblAge.Text += dsAge.Tables[0].Rows[i]["Age"].ToString();

                        }
                        else
                        {


                            lblAge.Text += "," + dsAge.Tables[0].Rows[i]["Age"].ToString();


                        }

                    }





                }


                Label lblColor = (Label)row.FindControl("lblColor");
                lblColor.Text = "";


                SqlCommand cmdColor = new SqlCommand("select distinct color from procolor where proname='" + lblproduct_name.Text.Trim() + "' and operatorid='" + lblOpId.Text.Trim() + "' order by color");


                DataSet dsColor = clsDataElements.SelectStatement_passing_sqlcmd(cmdColor);

                if (dsColor.Tables[0].Rows.Count > 0)
                {


                    for (int i = 0; i < dsColor.Tables[0].Rows.Count; i++)
                    {

                        if (i == 0)
                        {
                            lblColor.Text += dsColor.Tables[0].Rows[i]["color"].ToString();

                        }
                        else
                        {


                            lblColor.Text += "," + dsColor.Tables[0].Rows[i]["color"].ToString();


                        }

                    }





                }



                if (this.ViewState["edit"].ToString().ToUpper() != "FALSE")
                {
                    continue;
                }
                //DataTable dataTable1 = new DataTable();
                //SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat("select isnull(sum(quantity),0) as qty from orderdetails where productid='", label.Text.Trim(), "' and  Status='Delivered'"), this.conn);
                //sqlDataAdapter.Fill(dataTable1);
                //if (dataTable1.Rows.Count > 0)
                //{
                //    decimal num = Convert.ToDecimal(dataTable1.Rows[0]["qty"]);
                //    str1.Text = num.ToString("F2");
                //}
                //else
                //{
                //    str1.Text = "0";
                //}
                //decimal num1 = (Convert.ToDecimal(label1.Text) + Convert.ToDecimal(label2.Text)) - Convert.ToDecimal(str1.Text);
                //str2.Text = num1.ToString("F2");
            }
        }

        protected void btn_Search_Click(object sender, EventArgs e)
        {
            this.BindGrid();
        }

        protected void btned_click(object sender, EventArgs e)
        {
            string commandArgument = ((LinkButton)sender).CommandArgument;
            base.Response.Redirect(string.Concat("ProductEdit.aspx?id=", commandArgument));
        }


        protected void bt_click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;

            string a = btn.CommandArgument;
            

                    DateTime serverTime = DateTime.Now;

                    DateTime utcTime = serverTime.ToUniversalTime();

                    // convert it to Utc using timezone setting of server computer

                    TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                    DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);


            SqlCommand cmdup = new SqlCommand("update product_details set status='APPROVED',apdate='"+Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy hh:mm:ss tt")+"' where id='"+a.ToString()+"'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup);

            showmessage("Approved Successfully.");
            BindGrid();



        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            base.Response.Redirect("SellApList.aspx");
        }

        protected void ddl_Menu_Changed(object sender, EventArgs e)
        {
            this.ddl_Submenu.Items.Clear();
            this.ddl_Submenu.Items.Insert(0, new ListItem("Select Sub-Menu", "0"));
            if (this.ddl_Menu.SelectedItem.Value != "Select Menu")
            {
                string str = string.Format(string.Concat("select * from Submenu where menu_id = '", this.ddl_Menu.SelectedValue, "'"), new object[0]);
                this.BindDropDownList(this.ddl_Submenu, str, "submenu_name", "submenu_id", "Select Sub-Menu");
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
                    sqlCommand.CommandText = "select product_code from product_details where operatorid<>'FLIPDEEL' and  product_code like @Search + '%'";
                    sqlCommand.Parameters.AddWithValue("@Search", prefixText);
                    sqlCommand.Connection = sqlConnection;
                    sqlConnection.Open();
                    List<string> strs1 = new List<string>();
                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            strs1.Add(sqlDataReader["product_code"].ToString());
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
                    sqlCommand.CommandText = "select product_name from product_details where  operatorid<>'FLIPDEEL' and  product_name like @Search + '%'";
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







        [ScriptMethod]
        [WebMethod]
        public static List<string> GetCompletionList3(string prefixText, int count)
        {
            List<string> strs;
            using (SqlConnection sqlConnection = new SqlConnection())
            {
                sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;
                using (SqlCommand sqlCommand = new SqlCommand())
                {
                    sqlCommand.CommandText = "select mobileno from seller where   mobileno like @Search + '%'";
                    sqlCommand.Parameters.AddWithValue("@Search", prefixText);
                    sqlCommand.Connection = sqlConnection;
                    sqlConnection.Open();
                    List<string> strs1 = new List<string>();
                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            strs1.Add(sqlDataReader["mobileno"].ToString());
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
        public static List<string> GetCompletionList4(string prefixText, int count)
        {
            List<string> strs;
            using (SqlConnection sqlConnection = new SqlConnection())
            {
                sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;
                using (SqlCommand sqlCommand = new SqlCommand())
                {
                    sqlCommand.CommandText = "select distinct name from  seller where  name like @Search + '%'";
                    sqlCommand.Parameters.AddWithValue("@Search", prefixText);
                    sqlCommand.Connection = sqlConnection;
                    sqlConnection.Open();
                    List<string> strs1 = new List<string>();
                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            strs1.Add(sqlDataReader["name"].ToString());
                        }
                    }
                    sqlConnection.Close();
                    strs = strs1;
                }
            }
            return strs;
        }











        protected void grdview_menutype_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            this.grdview_menutype.PageIndex = e.NewPageIndex;
            this.BindGrid();
        }

        protected void grdview_menutype_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            this.grdview_menutype.EditIndex = -1;
            this.BindGrid();
        }

        protected void grdview_menutype_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            DataControlRowType rowType = e.Row.RowType;
        }

        protected void grdview_menutype_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Label label = (Label)this.grdview_menutype.Rows[e.RowIndex].FindControl("lblid");
            Label label1 = (Label)this.grdview_menutype.Rows[e.RowIndex].FindControl("lblproduct_code");
            int num = Convert.ToInt32(label.Text);
            string str = label.Text.Trim();
            this.conn.Open();
            string str1 = string.Concat("select * from CartDetails where ProductId = '", str, "'");
            this.conn.Close();
            DataTable dataTable = new DataTable();
            (new SqlDataAdapter(str1, this.conn)).Fill(dataTable);
            this.conn.Close();
            if (dataTable.Rows.Count >= 1)
            {
                if (dataTable.Rows.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(this, base.GetType(), "alert", "alert('Unable to delete this product as product is in user cart !!!');window.location ='product_details.aspx';", true);
                    this.BindGrid();
                    return;
                }
                ScriptManager.RegisterStartupScript(this, base.GetType(), "alert", "alert('Product Can't be deleted..');window.location ='sellpendlist.aspx';", true);
                this.BindGrid();
                return;
            }
            SqlCommand sqlCommand = new SqlCommand(string.Concat("delete from product_details where id='", num, "'"), this.conn);
            this.conn.Open();
            int num1 = sqlCommand.ExecuteNonQuery();
            this.conn.Close();
            if (num1 > 0)
            {
      
                base.Response.Write("<script>alert('Product Deleted Successfully..');</script>");
                this.BindGrid();
            }
        }

        protected void grdview_menutype_RowEditing(object sender, GridViewEditEventArgs e)
        {
            this.grdview_menutype.EditIndex = e.NewEditIndex;
            this.ViewState["edit"] = true;
            this.BindGrid();
        }

        protected void grdview_menutype_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            string text = (this.grdview_menutype.Rows[e.RowIndex].FindControl("lblproduct_code") as Label).Text;
            string str = (this.grdview_menutype.Rows[e.RowIndex].FindControl("ddl_top_selling") as DropDownList).SelectedItem.Value.ToString();
            TextBox textBox = (TextBox)this.grdview_menutype.Rows[e.RowIndex].FindControl("txt_product_name");
            TextBox textBox1 = (TextBox)this.grdview_menutype.Rows[e.RowIndex].FindControl("txt_about_product");
            TextBox textBox2 = (TextBox)this.grdview_menutype.Rows[e.RowIndex].FindControl("txt_product_price");
            TextBox textBox3 = (TextBox)this.grdview_menutype.Rows[e.RowIndex].FindControl("txt_product_without_offer");
            TextBox textBox4 = (TextBox)this.grdview_menutype.Rows[e.RowIndex].FindControl("txt_CGST");
            FileUpload fileUpload = (FileUpload)this.grdview_menutype.Rows[e.RowIndex].FindControl("FileUpload1");
            TextBox textBox5 = (TextBox)this.grdview_menutype.Rows[e.RowIndex].FindControl("txtStock");
            TextBox textBox6 = (TextBox)this.grdview_menutype.Rows[e.RowIndex].FindControl("txtStock2");
    
            TextBox textBox13 = (TextBox)this.grdview_menutype.Rows[e.RowIndex].FindControl("txtWeight");
            TextBox textBox14 = (TextBox)this.grdview_menutype.Rows[e.RowIndex].FindControl("txtSize");
            TextBox textBox15 = (TextBox)this.grdview_menutype.Rows[e.RowIndex].FindControl("txtMrp");
            TextBox textBox16 = (TextBox)this.grdview_menutype.Rows[e.RowIndex].FindControl("txtPrice");
            if (textBox.Text.Trim() == "")
            {
                this.showmessage("Please write product name");
                textBox.Focus();
                return;
            }
            if (textBox14.Text.Trim() == "")
            {
                this.showmessage("Please write size");
                textBox14.Focus();
                return;
            }
            //string[] upper = new string[] { "select * from product_details where upper(product_name)='", textBox.Text.Trim().ToString().ToUpper(), "' and upper(size)='", textBox14.Text.ToString().ToUpper(), "' and (product_code<>'", text, "')" };
            //if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat(upper))).Tables[0].Rows.Count > 0)
            //{
            //    this.showmessage("This product name and size already exists");
            //    textBox.Focus();
            //    return;
            //}
            if (textBox13.Text.Trim() == "")
            {
                this.showmessage("Please write weight");
                textBox13.Focus();
                return;
            }
            if (textBox15.Text.Trim() == "")
            {
                this.showmessage("Please write MRP");
                textBox15.Focus();
                return;
            }
            if (textBox16.Text.Trim() == "")
            {
                this.showmessage("Please write selling price");
                textBox16.Focus();
                return;
            }
            if (textBox4.Text.Trim() == "")
            {
                this.showmessage("Please write gst");
                textBox4.Focus();
                return;
            }
            if (textBox5.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Enter Product Opening Stock !!');", true);
                textBox5.Focus();
                return;
            }
            if (textBox6.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Enter Product Purchased Stock !!');", true);
                textBox6.Focus();
                return;
            }
          
            if (this.conn.State == ConnectionState.Closed)
            {
                this.conn.Open();
            }
            if (fileUpload.HasFile)
            {
                string str1 = "~/Admin/ProductPhoto/";
                string lower = "";
                string str2 = DateTime.Now.ToString("ddMMyyyyhhmmssfff");
                lower = "";
                lower = Path.GetExtension(fileUpload.FileName).ToLower();
                long num = Convert.ToInt64(str2) + (long)1;
                this.filename1 = string.Concat(num.ToString(), lower);
                str1 = string.Concat(str1, this.filename1);
                fileUpload.SaveAs(base.MapPath(str1));
                using (System.Drawing.Bitmap bitmap = (System.Drawing.Bitmap)System.Drawing.Image.FromStream(fileUpload.PostedFile.InputStream))
                {
                    using (System.Drawing.Bitmap bitmap1 = new System.Drawing.Bitmap(bitmap))
                    {
                        bitmap1.SetResolution(30f, 30f);
                        bitmap1.Save(base.MapPath(str1), ImageFormat.Jpeg);
                    }
                }
            }
            else
            {
          Image image = (Image)this.grdview_menutype.Rows[e.RowIndex].FindControl("ImgPrv1_edit");
                this.filename1 = image.ImageUrl;
                string str3 = this.filename1;
                char[] chrArray = new char[] { '/' };
                this.filename1 = str3.Split(chrArray)[1];
            }
            string[] strArrays = new string[] { "update product_details set product_name=N'", textBox.Text, "',about_product =N'", textBox1.Text, "', ProPhoto1='", this.filename1, "',top_selling = '", str, "',stock='", textBox5.Text, "',stock2='", textBox6.Text, "',com1='0',com2='0',com3='0',com4='0',size='", textBox14.Text.Trim(), "',mrp='", textBox15.Text.Trim(), "',price='", textBox16.Text.Trim(), "',bon1='0',bon2='0',bon3='0',bon4='0',gst='", textBox4.Text.Trim(), "',weight='", textBox13.Text.Trim(), "'  where product_code='", text, "'" };
            SqlCommand sqlCommand = new SqlCommand(string.Concat(strArrays), this.conn);
            sqlCommand.ExecuteNonQuery();
            SqlCommand sqlCommand1 = new SqlCommand(string.Concat("update CartDetails set current_status='Modified' where ProductId='", text, "'"), this.conn);
            sqlCommand1.ExecuteNonQuery();
            this.conn.Close();
            this.grdview_menutype.EditIndex = -1;
            this.ViewState["edit"] = false;
            this.BindGrid();
            this.showmessage("Updated successfully");
        }

        protected void Page_Load(object sender, EventArgs e)
        {


            if (Request.Cookies["fologin"] == null)
            {
                Response.Redirect("../Login/index.html");


            }
           

            if (!base.IsPostBack)
            {
                this.ViewState["edit"] = false;
                this.BindDropDownList(this.ddl_Menu, "select * from menu", "menu_name", "menu_id", "Select Menu");
                this.ddl_Submenu.Items.Insert(0, new ListItem("Select Sub-Menu", "0"));
                this.BindGrid();
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }
    }
}