using FreeTextBoxControls;
using System;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
namespace purushottamecommerce.Admin
{
    public partial class product_entry : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
        private static string product_id;
        
        public void AutoEntry()
        {
            string str;
            DataSet dataSet;
            try
            {
                try
                {
                    do
                    {
                        char[] charArray = "1234567890".ToCharArray();
                        string empty = string.Empty;
                        Random random = new Random();
                        for (int i = 0; i < 4; i++)
                        {
                            int num = random.Next(1, (int)charArray.Length);
                            if (!empty.Contains(charArray.GetValue(num).ToString()))
                            {
                                empty = string.Concat(empty, charArray.GetValue(num));
                            }
                            else
                            {
                                i--;
                            }
                        }
                        string str1 = empty.ToString();
                        str = string.Concat("PU/", str1.ToString());
                        product_entry.product_id = str.ToString();
                        string str2 = string.Concat("select product_code from product_details where product_code='", str, "'");
                        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(str2, this.conn);
                        dataSet = new DataSet();
                        sqlDataAdapter.Fill(dataSet, "product_details");
                    }
                    while (dataSet.Tables["product_details"].Rows.Count > 0);
                    product_entry.product_id = str.ToString();
                }
                catch (Exception exception)
                {
                }
            }
            finally
            {
                this.conn.Close();
            }
        }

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

        protected void Page_Load(object sender, EventArgs e)
        {



            if (Request.Cookies["filogin"] == null)
            {
                Response.Redirect("../Login/index.html");


            }
           



      
            if (!base.IsPostBack)
            {
                this.BindDropDownList(this.ddl_Menu, "select * from menu", "menu_name", "menu_id", "Select Menu");
                this.ddl_Submenu.Items.Insert(0, new ListItem("Select Sub-Menu", "0"));
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(new SqlCommand("update batchhits set hitcount=hitcount+1"));
                DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select hitcount from batchhits"));
                if (dataSet.Tables[0].Rows.Count > 0)
                {
                    this.lblBatch.Text = dataSet.Tables[0].Rows[0]["hitcount"].ToString();
                }




                //SqlCommand cmdcat = new SqlCommand("select  catname from cat order by id");

                //DataSet dscat = clsDataElements.SelectStatement_passing_sqlcmd(cmdcat);

                //if (dscat.Tables[0].Rows.Count > 0)
                //{
                //    rptsec.DataSource = dscat.Tables[0];
                //    rptsec.DataBind();


                //}



                //else
                //{
                //    rptsec.DataSource = null;
                //    rptsec.DataBind();


                //}


                SetInitialRow();
                SetInitialRow2();
                SetInitialRow3();



            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }

        protected void Submit_Click(object sender, EventArgs e)
        {
            try
            {
                if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat("select * from product_details where isnull(batchid,'')='", this.lblBatch.Text.Trim(), "'"))).Tables[0].Rows.Count == 0)
                {
                    if (this.ddl_Menu.SelectedItem.Text == "Select Menu")
                    {
                        ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Select Menu !!');", true);
                        this.ddl_Menu.Focus();
                        return;
                    }
                    else if (this.ddl_Submenu.SelectedItem.Text == "Select Sub-Menu")
                    {
                        ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Select Sub-Menu !!');", true);
                        this.ddl_Submenu.Focus();
                        return;
                    }
                    else if (this.txtCode.Text.Trim() == "")
                    {
                        ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Enter Product Code !!');", true);
                        this.txtCode.Focus();
                        return;
                    }
                    //else if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat("select * from product_details where upper(product_code)='", this.txtCode.Text.Trim().ToString().ToUpper(), "'"))).Tables[0].Rows.Count > 0)
                    //{
                    //    this.showmessage("Product code already exists");
                    //    this.txtCode.Focus();
                    //    return;
                    //}
                    else if (this.txt_Product_Name.Text.Trim() == "")
                    {
                        ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Enter Product Name !!');", true);
                        this.txt_Product_Name.Focus();
                        return;
                    }
                    //else if (this.txtSize.Text == "")
                    //{
                    //    ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Enter Product Size !!');", true);
                    //    this.txtSize.Focus();
                    //    return;
                    //}
                    else
                    {
                        string[] upper = new string[] { "select * from product_details where upper(product_name)='", this.txt_Product_Name.Text.Trim().ToString().Replace("'", "\"").ToUpper(), "' and upper(operatorid)='FLIPDEEL'" };
                        if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat(upper))).Tables[0].Rows.Count > 0)
                        {
                            this.showmessage("This product name  already exists under you");
                            this.txt_Product_Name.Focus();
                            return;
                        }
                        //else if (this.txtWeight.Text == "")
                        //{
                        //    ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Enter Product Weight !!');", true);
                        //    this.txtWeight.Focus();
                        //    return;
                        //}
                        else if (this.txtMrp.Text == "")
                        {
                            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Enter Product MRP !!');", true);
                            this.txtMrp.Focus();
                            return;
                        }
                        else if (this.txtPrice.Text == "")
                        {
                            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Enter Product Selling Price !!');", true);
                            this.txtPrice.Focus();
                            return;
                        }
                        else if (this.txt_GST.Text.Trim() == "")
                        {
                            this.showmessage("Please write gst percentage");
                            this.txt_GST.Focus();
                            return;
                        }
                        //else if (this.txtStock.Text == "")
                        //{
                        //    ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Enter Product Opening Stock !!');", true);
                        //    this.txtStock.Focus();
                        //    return;
                        //}
                        //else if (this.txt1.Text.Trim() == "")
                        //{
                        //    this.showmessage("Please write commission percentage for Executive");
                        //    this.txt1.Focus();
                        //    return;
                        //}
                        //else if (this.txt2.Text.Trim() == "")
                        //{
                        //    this.showmessage("Please write commission percentage for Senior Commander");
                        //    this.txt2.Focus();
                        //    return;
                        //}
                        //else if (this.txt3.Text.Trim() == "")
                        //{
                        //    this.showmessage("Please write commission percentage for Commander");
                        //    this.txt3.Focus();
                        //    return;
                        //}
                        //else if (this.txtBon1.Text.Trim() == "")
                        //{
                        //    this.showmessage("Please write bonus percentage for Executive");
                        //    this.txtBon1.Focus();
                        //    return;
                        //}
                        //else if (this.txtBon2.Text.Trim() == "")
                        //{
                        //    this.showmessage("Please write bonus percentage for Senior Commander");
                        //    this.txtBon2.Focus();
                        //    return;
                        //}
                        //else if (this.txtBon3.Text.Trim() == "")
                        //{
                        //    this.showmessage("Please write bonus percentage for Commander");
                        //    this.txtBon3.Focus();
                        //    return;
                        //}
                        else if (!this.Upload.HasFile)
                        {
                            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Upload An Product Image !!');", true);
                            this.Upload.Focus();
                            return;
                        }
                        else
                        {



                            if (Upload.HasFile == true)
                            {

                                System.Drawing.Image img = System.Drawing.Image.FromStream(Upload.PostedFile.InputStream);
                                int height = img.Height;
                                int width = img.Width;

                                if (width != 295 || height != 246)
                                {

                                    showmessage("1st image size should be 295px X 246px");

                                    return;


                                }


                            }





                            if (Upload2.HasFile == true)
                            {

                                System.Drawing.Image img = System.Drawing.Image.FromStream(Upload2.PostedFile.InputStream);
                                int height = img.Height;
                                int width = img.Width;

                                if (width != 295 || height != 246)
                                {

                                    showmessage("2nd image size should be 295px X 246px");

                                    return;


                                }




                            }


                            if (Upload3.HasFile == true)
                            {

                                System.Drawing.Image img = System.Drawing.Image.FromStream(Upload3.PostedFile.InputStream);
                                int height = img.Height;
                                int width = img.Width;


                                if (width != 295 || height != 246)
                                {

                                    showmessage("3rd image size should be 295px X 246px");

                                    return;


                                }




                            }



                            if (Upload4.HasFile == true)
                            {

                                System.Drawing.Image img = System.Drawing.Image.FromStream(Upload4.PostedFile.InputStream);
                                int height = img.Height;
                                int width = img.Width;


                                if (width != 295 || height != 246)
                                {

                                    showmessage("4th image size should be 295px X 246px");

                                    return;


                                }




                            }


                            if (Upload5.HasFile == true)
                            {

                                System.Drawing.Image img = System.Drawing.Image.FromStream(Upload5.PostedFile.InputStream);
                                int height = img.Height;
                                int width = img.Width;


                                if (width != 295 || height != 246)
                                {

                                    showmessage("5th image size should be 295px X 246px");

                                    return;


                                }




                            }

                            if (Upload6.HasFile == true)
                            {

                                System.Drawing.Image img = System.Drawing.Image.FromStream(Upload6.PostedFile.InputStream);
                                int height = img.Height;
                                int width = img.Width;

                                if (width != 295 || height != 246)
                                {

                                    showmessage("6th image size should be 295px X 246px");

                                    return;


                                }



                            }


                            if (Upload7.HasFile == true)
                            {

                                System.Drawing.Image img = System.Drawing.Image.FromStream(Upload7.PostedFile.InputStream);
                                int height = img.Height;
                                int width = img.Width;

                                if (width != 295 || height != 246)
                                {

                                    showmessage("7th image size should be 295px X 246px");

                                    return;


                                }



                            }



                            if (Upload8.HasFile == true)
                            {

                                System.Drawing.Image img = System.Drawing.Image.FromStream(Upload8.PostedFile.InputStream);
                                int height = img.Height;
                                int width = img.Width;


                                if (width != 295 || height != 246)
                                {

                                    showmessage("8th image size should be 295px X 246px");

                                    return;


                                }



                            }













                            this.AutoEntry();
                            string str = "~/Admin/ProductPhoto/";
                            string str1 = "";
                            string extension = "";
                            string str2 = DateTime.Now.ToString("ddMMyyyyhhmmssfff");
                            if (this.Upload.HasFile)
                            {
                                extension = "";
                                extension = Path.GetExtension(this.Upload.FileName);
                                extension = extension.ToLower();
                                long num = Convert.ToInt64(str2) + (long)1;
                                str1 = string.Concat(num.ToString(), extension);
                                str = string.Concat(str, str1);
                                this.Upload.SaveAs(base.MapPath(str));
                                using (Bitmap bitmap = (Bitmap)System.Drawing.Image.FromStream(this.Upload.PostedFile.InputStream))
                                {
                                    using (Bitmap bitmap1 = new Bitmap(bitmap))
                                    {
                                        bitmap1.SetResolution(30f, 30f);
                                        bitmap1.Save(base.MapPath(str), ImageFormat.Jpeg);
                                    }
                                }
                            }
                            else
                            {
                                str1 = "noimage.jpg";
                            }
                            string str3 = "~/Admin/ProductPhoto/";
                            string str4 = "";
                            string lower = "";
                            string str5 = DateTime.Now.ToString("ddMMyyyyhhmmssfff");
                            if (this.Upload2.HasFile)
                            {
                                lower = "";
                                lower = Path.GetExtension(this.Upload2.FileName);
                                lower = lower.ToLower();
                                long num1 = Convert.ToInt64(str5) + (long)2;
                                str4 = string.Concat(num1.ToString(), lower);
                                str3 = string.Concat(str3, str4);
                                this.Upload2.SaveAs(base.MapPath(str3));
                                using (Bitmap bitmap2 = (Bitmap)System.Drawing.Image.FromStream(this.Upload2.PostedFile.InputStream))
                                {
                                    using (Bitmap bitmap3 = new Bitmap(bitmap2))
                                    {
                                        bitmap3.SetResolution(30f, 30f);
                                        bitmap3.Save(base.MapPath(str3), ImageFormat.Jpeg);
                                    }
                                }
                            }
                            else
                            {
                                str4 = "noimage.jpg";
                            }











                            string str67 = "~/Admin/ProductPhoto/";
                            string str77 = "";
                            string extension17 = "";
                            string str87 = DateTime.Now.ToString("ddMMyyyyhhmmssfff");
                            if (this.Upload3.HasFile)
                            {
                                extension17 = "";
                                extension17 = Path.GetExtension(this.Upload3.FileName);
                                extension17 = extension17.ToLower();
                                long num27 = Convert.ToInt64(str87) + (long)4;
                                str77 = string.Concat(num27.ToString(), extension17);
                                str67 = string.Concat(str67, str77);
                                this.Upload3.SaveAs(base.MapPath(str67));
                                using (Bitmap bitmap4 = (Bitmap)System.Drawing.Image.FromStream(this.Upload3.PostedFile.InputStream))
                                {
                                    using (Bitmap bitmap5 = new Bitmap(bitmap4))
                                    {
                                        bitmap5.SetResolution(30f, 30f);
                                        bitmap5.Save(base.MapPath(str67), ImageFormat.Jpeg);
                                    }
                                }
                            }
                            else
                            {
                                str77 = "noimage.jpg";
                            }

















                            string str6 = "~/Admin/ProductPhoto/";
                            string str7 = "";
                            string extension1 = "";
                            string str8 = DateTime.Now.ToString("ddMMyyyyhhmmssfff");
                            if (this.Upload4.HasFile)
                            {
                                extension1 = "";
                                extension1 = Path.GetExtension(this.Upload4.FileName);
                                extension1 = extension1.ToLower();
                                long num2 = Convert.ToInt64(str8) + (long)4;
                                str7 = string.Concat(num2.ToString(), extension1);
                                str6 = string.Concat(str6, str7);
                                this.Upload4.SaveAs(base.MapPath(str6));
                                using (Bitmap bitmap4 = (Bitmap)System.Drawing.Image.FromStream(this.Upload4.PostedFile.InputStream))
                                {
                                    using (Bitmap bitmap5 = new Bitmap(bitmap4))
                                    {
                                        bitmap5.SetResolution(30f, 30f);
                                        bitmap5.Save(base.MapPath(str6), ImageFormat.Jpeg);
                                    }
                                }
                            }
                            else
                            {
                                str7 = "noimage.jpg";
                            }













                            string strnew1= "~/Admin/ProductPhoto/";
                            string strnew2= "";
                            string newextension1 = "";
                            string strnew8 = DateTime.Now.ToString("ddMMyyyyhhmmssfff");
                            if (this.Upload5.HasFile)
                            {
                                newextension1 = "";
                                newextension1 = Path.GetExtension(this.Upload5.FileName);
                                newextension1 = newextension1.ToLower();
                                long num2 = Convert.ToInt64(strnew8) + (long)4;
                                strnew2 = string.Concat(num2.ToString(), newextension1);
                                strnew1 = string.Concat(strnew1, strnew2);
                                this.Upload5.SaveAs(base.MapPath(strnew1));
                                using (Bitmap bitmap4 = (Bitmap)System.Drawing.Image.FromStream(this.Upload5.PostedFile.InputStream))
                                {
                                    using (Bitmap bitmap5 = new Bitmap(bitmap4))
                                    {
                                        bitmap5.SetResolution(30f, 30f);
                                        bitmap5.Save(base.MapPath(strnew1), ImageFormat.Jpeg);
                                    }
                                }
                            }
                            else
                            {
                                strnew2 = "noimage.jpg";
                            }




                            string strnew61 = "~/Admin/ProductPhoto/";
                            string strnew62 = "";
                            string newextension61 = "";
                            string strnew68 = DateTime.Now.ToString("ddMMyyyyhhmmssfff");
                            if (this.Upload6.HasFile)
                            {
                                newextension61 = "";
                                newextension61 = Path.GetExtension(this.Upload6.FileName);
                                newextension61 = newextension61.ToLower();
                                long num2 = Convert.ToInt64(strnew68) + (long)4;
                                strnew62 = string.Concat(num2.ToString(), newextension61);
                                strnew61 = string.Concat(strnew61, strnew62);
                                this.Upload6.SaveAs(base.MapPath(strnew61));
                                using (Bitmap bitmap4 = (Bitmap)System.Drawing.Image.FromStream(this.Upload6.PostedFile.InputStream))
                                {
                                    using (Bitmap bitmap5 = new Bitmap(bitmap4))
                                    {
                                        bitmap5.SetResolution(30f, 30f);
                                        bitmap5.Save(base.MapPath(strnew61), ImageFormat.Jpeg);
                                    }
                                }
                            }
                            else
                            {
                                strnew62 = "noimage.jpg";
                            }





                            string strnew71 = "~/Admin/ProductPhoto/";
                            string strnew72 = "";
                            string newextension71 = "";
                            string strnew78 = DateTime.Now.ToString("ddMMyyyyhhmmssfff");
                            if (this.Upload7.HasFile)
                            {
                                newextension71 = "";
                                newextension71 = Path.GetExtension(this.Upload7.FileName);
                                newextension71 = newextension71.ToLower();
                                long num2 = Convert.ToInt64(strnew78) + (long)4;
                                strnew72 = string.Concat(num2.ToString(), newextension71);
                                strnew71 = string.Concat(strnew71, strnew72);
                                this.Upload7.SaveAs(base.MapPath(strnew71));
                                using (Bitmap bitmap4 = (Bitmap)System.Drawing.Image.FromStream(this.Upload7.PostedFile.InputStream))
                                {
                                    using (Bitmap bitmap5 = new Bitmap(bitmap4))
                                    {
                                        bitmap5.SetResolution(30f, 30f);
                                        bitmap5.Save(base.MapPath(strnew71), ImageFormat.Jpeg);
                                    }
                                }
                            }
                            else
                            {
                                strnew72 = "noimage.jpg";
                            }








                            string strnew81 = "~/Admin/ProductPhoto/";
                            string strnew82 = "";
                            string newextension81 = "";
                            string strnew88 = DateTime.Now.ToString("ddMMyyyyhhmmssfff");
                            if (this.Upload8.HasFile)
                            {
                                newextension81 = "";
                                newextension81 = Path.GetExtension(this.Upload8.FileName);
                                newextension81 = newextension81.ToLower();
                                long num2 = Convert.ToInt64(strnew88) + (long)4;
                                strnew82 = string.Concat(num2.ToString(), newextension81);
                                strnew81 = string.Concat(strnew81, strnew82);
                                this.Upload8.SaveAs(base.MapPath(strnew81));
                                using (Bitmap bitmap4 = (Bitmap)System.Drawing.Image.FromStream(this.Upload8.PostedFile.InputStream))
                                {
                                    using (Bitmap bitmap5 = new Bitmap(bitmap4))
                                    {
                                        bitmap5.SetResolution(30f, 30f);
                                        bitmap5.Save(base.MapPath(strnew81), ImageFormat.Jpeg);
                                    }
                                }
                            }
                            else
                            {
                                strnew82 = "noimage.jpg";
                            }











                            DateTime universalTime = DateTime.Now.ToUniversalTime();
                            DateTime dateTime = TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
                            if (this.conn.State == ConnectionState.Closed)
                            {
                                this.conn.Open();
                            }



                            if(txtWeight.Text.Trim()=="")
                            {

                    
                                txtWeight.Text="0";


                            }







                            string[] strArrays = new string[] { "insert into product_details (operatorid,opname,avail,menu_name, sub_menu,product_code,product_name,about_product,product_desc,ProPhoto1,GST,TCS,entry_date,available,top_selling,new_arrival,on_sale,stock,com1,com2,com3,com4,stock2,mrp,price,batchid,bon1,bon2,bon3,bon4) values(@opid,@opname,'AVAILABLE',@menu_name,@sub_menu,@product_code,@product_name,@about_product,@product_desc,@ProPhoto1,@GST,@TCS,@entry_date,@available,@top_selling,@new_arrival,@on_sale,@stock,'0','0','0','0',0,'", this.txtMrp.Text.Trim(), "','", this.txtPrice.Text.Trim(), "','", this.lblBatch.Text.Trim(), "','0','0','0','0')" };
                            SqlCommand sqlCommand = new SqlCommand(string.Concat(strArrays), this.conn);
                            sqlCommand.Parameters.AddWithValue("@opid","FLIPDEEL");

                            sqlCommand.Parameters.AddWithValue("@opname", "FLIPDEEL");

                            sqlCommand.Parameters.AddWithValue("@menu_name", this.ddl_Menu.SelectedItem.Text);
                            sqlCommand.Parameters.AddWithValue("@sub_menu", this.ddl_Submenu.SelectedItem.Text);
                            sqlCommand.Parameters.AddWithValue("@product_code", this.txtCode.Text.Trim().ToString().Replace("'", "\""));
                            sqlCommand.Parameters.AddWithValue("@product_name", this.txt_Product_Name.Text.Trim().ToString().Replace("'", "\""));
                            sqlCommand.Parameters.AddWithValue("@about_product", this.txt_About.Text.Trim().ToString().Replace("'", "\""));
                            sqlCommand.Parameters.AddWithValue("@product_desc","");
                            sqlCommand.Parameters.AddWithValue("@ProPhoto1", str1.ToString());
                            sqlCommand.Parameters.AddWithValue("@GST", this.txt_GST.Text.Trim());
                            sqlCommand.Parameters.AddWithValue("@TCS", 0);
                            sqlCommand.Parameters.AddWithValue("@entry_date", dateTime.ToString("dd/MM/yyyy").Replace("00:00:00.000", ""));
                            sqlCommand.Parameters.AddWithValue("@available", "");
                            sqlCommand.Parameters.AddWithValue("@top_selling", "Inactive");
                            sqlCommand.Parameters.AddWithValue("@new_arrival", "Inactive");
                            sqlCommand.Parameters.AddWithValue("@on_sale", "Inactive");
                            sqlCommand.Parameters.AddWithValue("@stock", 0);
                            int num3 = sqlCommand.ExecuteNonQuery();






                            string[] strArrays1 = new string[] { "update product_details set batchid='", this.lblBatch.Text.Trim(), "',weight='", this.txtWeight.Text.Trim(), "',prophoto2='", str4, "',prophoto4='", str7, "',prophoto3='", str77, "',prophoto5='", strnew2, "',prophoto6='", strnew62, "',prophoto7='", strnew72, "',prophoto8='", strnew82, "'  where  upper(product_name)='" + txt_Product_Name.Text.Trim().ToString().Replace("'", "\"").ToUpper() + "' and operatorid='FLIPDEEL'" };
                            SqlCommand sqlCommand1 = new SqlCommand(string.Concat(strArrays1));
                            clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand1);



                            //foreach (RepeaterItem rt in rptsec.Items)
                            //{


                            //    CheckBox chk = (CheckBox)rt.FindControl("chk");


                            //    Label lblCat = (Label)rt.FindControl("lblCat");


                            //    if (chk.Checked == true)
                            //    {

                            //        SqlCommand cmdin5 = new SqlCommand("insert into procat(catname,proname,operatorid) values('" + lblCat.Text.Trim() + "','" + txt_Product_Name.Text.Trim().ToString().Replace("'", "\"") + "','FLIPDEEL')");


                            //        clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin5);


                            //    }



                            //}

                            if (chk1.Checked == true)
                            {

                                SqlCommand cmdin5 = new SqlCommand("insert into procat(catname,proname,operatorid) values('Best Seller','" + txt_Product_Name.Text.Trim().ToString().Replace("'", "\"") + "','FLIPDEEL')");


                                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin5);


                            }

                            if (chk2.Checked == true)
                            {

                                SqlCommand cmdin5 = new SqlCommand("insert into procat(catname,proname,operatorid) values('Most Discount % Deals','" + txt_Product_Name.Text.Trim().ToString().Replace("'", "\"") + "','FLIPDEEL')");


                                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin5);


                            }

                            if (chk3.Checked == true)
                            {

                                SqlCommand cmdin5 = new SqlCommand("insert into procat(catname,proname,operatorid) values('Top Deals','" + txt_Product_Name.Text.Trim().ToString().Replace("'", "\"") + "','FLIPDEEL')");


                                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin5);


                            }
                            if (chk4.Checked == true)
                            {

                                SqlCommand cmdin6 = new SqlCommand("insert into procat(catname,proname,operatorid) values('Recently Viewed','" + txt_Product_Name.Text.Trim().ToString().Replace("'", "\"") + "','FLIPDEEL')");


                                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin6);


                            }



                            foreach (GridViewRow gr in GridView1.Rows)
                            {

                                TextBox txtNo = (TextBox)gr.FindControl("txtNo");

                                if (txtNo.Text.Trim() != "")
                                {

                                    SqlCommand cmdin6 = new SqlCommand("insert into prosize(size,proname,operatorid) values('" + txtNo.Text.Trim() + "','" + txt_Product_Name.Text.Trim().ToString().Replace("'", "\"") + "','FLIPDEEL')");


                                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin6);

                                }



                            }

                            foreach (GridViewRow gr2 in GridView2.Rows)
                            {

                                TextBox txtAge = (TextBox)gr2.FindControl("txtAge");

                                if (txtAge.Text.Trim() != "")
                                {

                                    SqlCommand cmdin7 = new SqlCommand("insert into proage(age,proname,operatorid) values('" + txtAge.Text.Trim() + "','" + txt_Product_Name.Text.Trim().ToString().Replace("'", "\"") + "','FLIPDEEL')");


                                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin7);

                                }



                            }


                            foreach (GridViewRow gr2 in GridView3.Rows)
                            {

                                TextBox txtColor = (TextBox)gr2.FindControl("txtColor");

                                if (txtColor.Text.Trim() != "")
                                {

                                    SqlCommand cmdin7 = new SqlCommand("insert into procolor(color,proname,operatorid) values('" + txtColor.Text.Trim() + "','" + txt_Product_Name.Text.Trim().ToString().Replace("'", "\"") + "','FLIPDEEL')");


                                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin7);

                                }



                            }







                        }
                    }

                }   

                            //SqlCommand sqlCommand2 = new SqlCommand("insert into product_details_allrecords (menu_name, sub_menu,product_code,product_name,about_product,product_desc,ProPhoto1,GST,TCS,entry_date,available,top_selling,new_arrival,on_sale) values(@menu_name_allrecords,@sub_menu_allrecords,@product_code_allrecords,@product_name_allrecords,@about_product_allrecords,@product_desc_allrecords,@ProPhoto1_allrecords,@GST_allrecords,@TCS_allrecords,@entry_date_allrecords,@available_allrecords,@top_selling_allrecords,@new_arrival_allrecords,@on_sale_allrecords)", this.conn);
                            //sqlCommand2.Parameters.AddWithValue("@menu_name_allrecords", this.ddl_Menu.SelectedItem.Text);
                            //sqlCommand2.Parameters.AddWithValue("@sub_menu_allrecords", this.ddl_Submenu.SelectedItem.Text);
                            //sqlCommand2.Parameters.AddWithValue("@product_code_allrecords", this.txtCode.Text.Trim());
                            //sqlCommand2.Parameters.AddWithValue("@product_name_allrecords", this.txt_Product_Name.Text.Trim());
                            //sqlCommand2.Parameters.AddWithValue("@about_product_allrecords", this.txt_About.Text.Trim());
                            //sqlCommand2.Parameters.AddWithValue("@product_desc_allrecords", "");
                            //sqlCommand2.Parameters.AddWithValue("@ProPhoto1_allrecords", str1.ToString());
                            //sqlCommand2.Parameters.AddWithValue("@GST_allrecords", this.txt_GST.Text.Trim());
                            //sqlCommand2.Parameters.AddWithValue("@TCS_allrecords", 0);
                            //sqlCommand2.Parameters.AddWithValue("@entry_date_allrecords", dateTime.ToString("dd/MM/yyyy").Replace("00:00:00.000", ""));
                            //sqlCommand2.Parameters.AddWithValue("@available_allrecords", "");
                            //sqlCommand2.Parameters.AddWithValue("@top_selling_allrecords", "Inactive");
                            //sqlCommand2.Parameters.AddWithValue("@new_arrival_allrecords", "Inactive");
                            //sqlCommand2.Parameters.AddWithValue("@on_sale_allrecords", "Inactive");
                            //if (num3 > 0 && sqlCommand2.ExecuteNonQuery() > 0)
                            //{
                                ScriptManager.RegisterStartupScript(this, base.GetType(), "alert", "alert('Product Uploaded Successfully.');window.location ='product_entry.aspx';", true);
                            //}
          
            
            }
            catch (Exception exception)
            {
            }
        }



        protected void txtMrp_TextChanged(object sender, EventArgs e)
        {
            if (txtMrp.Text.Trim() != "")
            {

                txtPrice.Text = (Convert.ToDecimal(txtMrp.Text.Trim()) * 80 / 100).ToString("F0");

            }

            else
            {
                txtPrice.Text = "";

            }
            Upload4.Focus();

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







        private void SetInitialRow2()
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
            ViewState["CurrentTable2"] = dt;

            GridView2.DataSource = dt;
            GridView2.DataBind();
        }


        private void AddNewRowToGrid2()
        {
            int rowIndex = 0;

            if (ViewState["CurrentTable2"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable2"];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                    {






                        TextBox txtAge = (TextBox)GridView2.Rows[rowIndex].Cells[1].FindControl("txtAge");





                        drCurrentRow = dtCurrentTable.NewRow();
                        drCurrentRow["RowNumber"] = i + 1;



                        dtCurrentTable.Rows[i - 1]["Column1"] = txtAge.Text.Trim();



                        rowIndex++;
                    }
                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable2"] = dtCurrentTable;

                    GridView2.DataSource = dtCurrentTable;
                    GridView2.DataBind();
                }
            }
            else
            {
                Response.Write("ViewState is null");
            }

            //Set Previous Data on Postbacks
            SetPreviousData2();
        }

        private void SetPreviousData2()
        {
            int rowIndex = 0;
            if (ViewState["CurrentTable2"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable2"];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {






                        TextBox txtAge = (TextBox)GridView2.Rows[rowIndex].Cells[1].FindControl("txtAge");






                        txtAge.Text = dt.Rows[i]["Column1"].ToString();



                        rowIndex++;
                    }
                }
            }
        }




        protected void btn_Click2(object sender, EventArgs e)
        {


            AddNewRowToGrid2();

        }








        private void SetInitialRow3()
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
            ViewState["CurrentTable3"] = dt;

            GridView3.DataSource = dt;
            GridView3.DataBind();
        }


        private void AddNewRowToGrid3()
        {
            int rowIndex = 0;

            if (ViewState["CurrentTable3"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable3"];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                    {






                        TextBox txtColor = (TextBox)GridView3.Rows[rowIndex].Cells[1].FindControl("txtColor");





                        drCurrentRow = dtCurrentTable.NewRow();
                        drCurrentRow["RowNumber"] = i + 1;



                        dtCurrentTable.Rows[i - 1]["Column1"] = txtColor.Text.Trim();



                        rowIndex++;
                    }
                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable3"] = dtCurrentTable;

                    GridView3.DataSource = dtCurrentTable;
                    GridView3.DataBind();
                }
            }
            else
            {
                Response.Write("ViewState is null");
            }

            //Set Previous Data on Postbacks
            SetPreviousData3();
        }

        private void SetPreviousData3()
        {
            int rowIndex = 0;
            if (ViewState["CurrentTable3"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable3"];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {






                        TextBox txtColor = (TextBox)GridView3.Rows[rowIndex].Cells[1].FindControl("txtColor");






                        txtColor.Text = dt.Rows[i]["Column1"].ToString();



                        rowIndex++;
                    }
                }
            }
        }




        protected void btn_Click3(object sender, EventArgs e)
        {


            AddNewRowToGrid3();

        }





















    }
}