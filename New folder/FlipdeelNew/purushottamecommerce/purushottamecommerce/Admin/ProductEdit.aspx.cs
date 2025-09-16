using FreeTextBoxControls;
using System;
using System.Configuration;
using System.Data;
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
    public partial class ProductEdit : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        private static string product_id;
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
            if (!base.IsPostBack && this.Page.Request["id"] != null)
            {


                SetInitialRow();
                SetInitialRow2();

                SetInitialRow3();
                ViewState["id"] = Page.Request["id"];



                SqlCommand sqlCommand = new SqlCommand(string.Concat("select * from product_details where id='", this.Page.Request["id"], "' and operatorid='FLIPDEEL'"));
                DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
                if (dataSet.Tables[0].Rows.Count > 0)
                {
                    this.ddl_Menu.Items.Clear();
                    this.ddl_Menu.Items.Insert(0, dataSet.Tables[0].Rows[0]["menu_name"].ToString());
                    this.ddl_Submenu.Items.Clear();
                    this.ddl_Submenu.Items.Insert(0, dataSet.Tables[0].Rows[0]["sub_menu"].ToString());
                    this.txtCode.Text = dataSet.Tables[0].Rows[0]["product_code"].ToString();
                    this.txt_Product_Name.Text = dataSet.Tables[0].Rows[0]["product_name"].ToString();
                    this.txt_About.Text = dataSet.Tables[0].Rows[0]["about_product"].ToString();
  
           
                    this.txtWeight.Text = dataSet.Tables[0].Rows[0]["Weight"].ToString();
                    this.txtMrp.Text = dataSet.Tables[0].Rows[0]["Mrp"].ToString();
                    this.txtPrice.Text = dataSet.Tables[0].Rows[0]["Price"].ToString();
                    this.txt_GST.Text = dataSet.Tables[0].Rows[0]["GST"].ToString();


                    ddlAvail.Items.Clear();

                    ddlAvail.Items.Insert(0, "UNAVAILABLE");

                    ddlAvail.Items.Insert(0, "AVAILABLE");

                    ddlAvail.Items.Remove(dataSet.Tables[0].Rows[0]["avail"].ToString());


                    ddlAvail.Items.Insert(0, dataSet.Tables[0].Rows[0]["avail"].ToString());





                    SqlCommand cmdsize = new SqlCommand("select * from prosize where upper(proname)='" + txt_Product_Name.Text.Trim().ToString().ToUpper() + "' and upper(operatorid)='" + dataSet.Tables[0].Rows[0]["operatorid"].ToString().ToUpper() + "' order by size");

                        DataSet dssize = clsDataElements.SelectStatement_passing_sqlcmd(cmdsize);

                        if (dssize.Tables[0].Rows.Count > 0)
                        {

                    
                            grid1.DataSource = dssize.Tables[0];


                            grid1.DataBind();


                        }
                        else
                        {
                            grid1.DataSource = null;


                            grid1.DataBind();

                        }



                        SqlCommand cmdage = new SqlCommand("select * from proage where upper(proname)='" + txt_Product_Name.Text.Trim().ToString().ToUpper() + "' and upper(operatorid)='FLIPDEEL' order by age");

                        DataSet dsage = clsDataElements.SelectStatement_passing_sqlcmd(cmdage);

                        if (dsage.Tables[0].Rows.Count > 0)
                        {


                            grid2.DataSource = dsage.Tables[0];


                            grid2.DataBind();


                        }
                        else
                        {
                            grid2.DataSource = null;


                            grid2.DataBind();

                        }



                        SqlCommand cmdcolor = new SqlCommand("select * from procolor where upper(proname)='" + txt_Product_Name.Text.Trim().ToString().ToUpper() + "' and upper(operatorid)='FLIPDEEL' order by color");

                        DataSet dscolor = clsDataElements.SelectStatement_passing_sqlcmd(cmdcolor);

                        if (dscolor.Tables[0].Rows.Count > 0)
                        {


                            grid3.DataSource = dscolor.Tables[0];


                            grid3.DataBind();


                        }
                        else
                        {
                            grid3.DataSource = null;


                            grid3.DataBind();

                        }


                        SqlCommand cmdcheck2 = new SqlCommand("select * from procat where catname='Best Seller' and upper(proname)='" + txt_Product_Name.Text.Trim().ToString().Replace("'", "\"").ToUpper() + "' and operatorid='FLIPDEEL'");

                        DataSet dscheck2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck2);


                        if (dscheck2.Tables[0].Rows.Count > 0)
                        {

                            chk1.Checked = true;


                        }

                        else
                        {

                            chk1.Checked = false;
                        }




                        SqlCommand cmdcheck3 = new SqlCommand("select * from procat where catname='Most Discount % Deals' and upper(proname)='" + txt_Product_Name.Text.Trim().ToString().Replace("'", "\"").ToUpper() + "' and operatorid='FLIPDEEL'");

                        DataSet dscheck3 = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck3);


                        if (dscheck3.Tables[0].Rows.Count > 0)
                        {

                            chk2.Checked = true;


                        }

                        else
                        {

                            chk2.Checked = false;
                        }






                        SqlCommand cmdcheck4 = new SqlCommand("select * from procat where catname='Top Deals' and upper(proname)='" + txt_Product_Name.Text.Trim().ToString().Replace("'", "\"").ToUpper() + "' and operatorid='FLIPDEEL'");

                        DataSet dscheck4 = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck4);


                        if (dscheck4.Tables[0].Rows.Count > 0)
                        {

                            chk3.Checked = true;


                        }

                        else
                        {

                            chk3.Checked = false;
                        }




                        SqlCommand cmdcheck40 = new SqlCommand("select * from procat where catname='Recently Viewed' and upper(proname)='" + txt_Product_Name.Text.Trim().ToString().Replace("'", "\"").ToUpper() + "' and operatorid='FLIPDEEL'");

                        DataSet dscheck40 = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck40);


                        if (dscheck40.Tables[0].Rows.Count > 0)
                        {

                            chk4.Checked = true;


                        }

                        else
                        {

                            chk4.Checked = false;
                        }




                    //SqlCommand cmdcat = new SqlCommand("select  catname from cat order by id");

                    //DataSet dscat = clsDataElements.SelectStatement_passing_sqlcmd(cmdcat);

                    //if (dscat.Tables[0].Rows.Count > 0)
                    //{
                    //    rptsec.DataSource = dscat.Tables[0];
                    //    rptsec.DataBind();

                    //    foreach (RepeaterItem rt in rptsec.Items)
                    //    {

                    //        CheckBox chk = (CheckBox)rt.FindControl("chk");


                    //        Label lblCat = (Label)rt.FindControl("lblCat");



                    //        SqlCommand cmdcheck = new SqlCommand("select * from procat where upper(catname)='" + lblCat.Text.Trim().ToString().ToUpper() + "' and upper(proname)='" + txt_Product_Name.Text.Trim().ToString().Replace("'", "\"").ToUpper() + "' and operatorid='FLIPDEEL'");

                    //        DataSet dscheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck);


                    //        if (dscheck.Tables[0].Rows.Count > 0)
                    //        {

                    //            chk.Checked = true;


                    //        }

                    //        else
                    //        {

                    //            chk.Checked = false;
                    //        }






                    //    }



                    //}



                    //else
                    //{
                    //    rptsec.DataSource = null;
                    //    rptsec.DataBind();


                    //}

                }


                else
                {
                    Response.Redirect("product_details.aspx");

                }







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
                        ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Select Category !!');", true);
                        this.ddl_Menu.Focus();
                        return;
                    }
                    else if (this.ddl_Submenu.SelectedItem.Text == "Select Sub-Menu")
                    {
                        ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Select Sub-Category !!');", true);
                        this.ddl_Submenu.Focus();
                        return;
                    }
                    else if (this.txtCode.Text.Trim() == "")
                    {
                        ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Enter Product Code !!');", true);
                        this.txtCode.Focus();
                        return;
                    }
                    else if (this.txt_Product_Name.Text.Trim() == "")
                    {
                        ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Enter Product Name !!');", true);
                        this.txt_Product_Name.Focus();
                        return;
                    }
          
                    else
                    {
              
             if (this.txtMrp.Text == "")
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
                                string[] strArrays = new string[] { "update product_details set prophoto1='", str1, "' where id='", ViewState["id"].ToString(), "'" };
                                SqlCommand sqlCommand = new SqlCommand(string.Concat(strArrays));
                                clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand);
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
                                string[] strArrays1 = new string[] { "update product_details set prophoto2='", str4, "' where id='", ViewState["id"].ToString(), "'" };
                                SqlCommand sqlCommand1 = new SqlCommand(string.Concat(strArrays1));
                                clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand1);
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
                                string[] strArrays2 = new string[] { "update product_details set prophoto3='", str77, "' where id='", ViewState["id"].ToString(), "'" };
                                SqlCommand sqlCommand2 = new SqlCommand(string.Concat(strArrays2));
                                clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand2);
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
                                string[] strArrays2 = new string[] { "update product_details set prophoto4='", str7, "' where id='", ViewState["id"].ToString(), "'" };
                                SqlCommand sqlCommand2 = new SqlCommand(string.Concat(strArrays2));
                                clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand2);
                            }




                            string strnew1 = "~/Admin/ProductPhoto/";
                            string strnew2 = "";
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

                                string[] strArrays2 = new string[] { "update product_details set prophoto5='", strnew2, "' where id='", ViewState["id"].ToString(), "'" };
                                SqlCommand sqlCommand2 = new SqlCommand(string.Concat(strArrays2));
                                clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand2);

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
                                string[] strArrays2 = new string[] { "update product_details set prophoto6='", strnew62, "' where id='", ViewState["id"].ToString(), "'" };
                                SqlCommand sqlCommand2 = new SqlCommand(string.Concat(strArrays2));
                                clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand2);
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

                                string[] strArrays2 = new string[] { "update product_details set prophoto7='", strnew72, "' where id='", ViewState["id"].ToString(), "'" };
                                SqlCommand sqlCommand2 = new SqlCommand(string.Concat(strArrays2));
                                clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand2);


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

                                string[] strArrays2 = new string[] { "update product_details set prophoto8='", strnew82, "' where id='", ViewState["id"].ToString(), "'" };
                                SqlCommand sqlCommand2 = new SqlCommand(string.Concat(strArrays2));
                                clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand2);

                            }
                      






                            this.conn.Open();

                            if(txtWeight.Text.Trim()=="")
                            {

txtWeight.Text="0";

                            }



                            DateTime universalTime = DateTime.Now.ToUniversalTime();
                            TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
                            string[] text = new string[] { "update product_details set product_name=N'", this.txt_Product_Name.Text.ToString().Replace("'", "\""), "',about_product =N'", this.txt_About.Text.ToString().Replace("'", "\""), "',com1='0',com2='0',com3='0',com4='0',mrp='", this.txtMrp.Text.Trim(), "',price='", this.txtPrice.Text.Trim(), "',bon1='0',bon2='0',bon3='0',bon4='0',gst='", this.txt_GST.Text.Trim(), "',weight='", this.txtWeight.Text.Trim(), "',avail='" + ddlAvail.SelectedItem.Text + "'  where id='", ViewState["id"].ToString(), "'" };
                            SqlCommand sqlCommand3 = new SqlCommand(string.Concat(text), this.conn);
                            sqlCommand3.ExecuteNonQuery();
                            this.conn.Close();


                            SqlCommand cmddel = new SqlCommand("delete from procat where upper(proname)='" + txt_Product_Name.Text.Trim().ToString().Replace("'", "\"").ToUpper() + "' and operatorid='FLIPDEEL'");

                            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmddel);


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


                            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Updated Successfully !!');window.location='product_details.aspx';", true);
                    
                    }
                }
            }
            catch (Exception exception)
            {
            }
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




        protected void grdview_menutype_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Label label = (Label)this.grid1.Rows[e.RowIndex].FindControl("lblId");
            int num = Convert.ToInt32(label.Text);
            SqlCommand sqlCommand = new SqlCommand(string.Concat("delete from prosize where id=", num), this.conn);
            this.conn.Open();
            int num1 = sqlCommand.ExecuteNonQuery();
            this.conn.Close();
            if (num1 > 0)
            {
                base.Response.Write("<script>alert('Record Deleted Successfully');</script>");
                SqlCommand cmdsize = new SqlCommand("select * from prosize where upper(proname)='" + txt_Product_Name.Text.Trim().ToString().ToUpper() + "' and upper(operatorid)='FLIPDEEL'");

                DataSet dssize = clsDataElements.SelectStatement_passing_sqlcmd(cmdsize);

                if (dssize.Tables[0].Rows.Count > 0)
                {


                    grid1.DataSource = dssize.Tables[0];


                    grid1.DataBind();


                }
                else
                {
                    grid1.DataSource = null;


                    grid1.DataBind();

                }

            }
        }






        protected void grdview_menutype_RowDeleting2(object sender, GridViewDeleteEventArgs e)
        {
            Label label = (Label)this.grid2.Rows[e.RowIndex].FindControl("lblId");
            int num = Convert.ToInt32(label.Text);
            SqlCommand sqlCommand = new SqlCommand(string.Concat("delete from proage where id=", num), this.conn);
            this.conn.Open();
            int num1 = sqlCommand.ExecuteNonQuery();
            this.conn.Close();
            if (num1 > 0)
            {
                base.Response.Write("<script>alert('Record Deleted Successfully');</script>");
                SqlCommand cmdsize = new SqlCommand("select * from proage where upper(proname)='" + txt_Product_Name.Text.Trim().ToString().ToUpper() + "' and upper(operatorid)='FLIPDEEL'");

                DataSet dssize = clsDataElements.SelectStatement_passing_sqlcmd(cmdsize);

                if (dssize.Tables[0].Rows.Count > 0)
                {


                    grid2.DataSource = dssize.Tables[0];


                    grid2.DataBind();


                }
                else
                {
                    grid2.DataSource = null;


                    grid2.DataBind();

                }

            }
        }


        protected void grdview_menutype_RowDeleting3(object sender, GridViewDeleteEventArgs e)
        {
            Label label = (Label)this.grid3.Rows[e.RowIndex].FindControl("lblId");
            int num = Convert.ToInt32(label.Text);
            SqlCommand sqlCommand = new SqlCommand(string.Concat("delete from procolor where id=", num), this.conn);
            this.conn.Open();
            int num1 = sqlCommand.ExecuteNonQuery();
            this.conn.Close();
            if (num1 > 0)
            {
                base.Response.Write("<script>alert('Record Deleted Successfully');</script>");
                SqlCommand cmdsize = new SqlCommand("select * from procolor where upper(proname)='" + txt_Product_Name.Text.Trim().ToString().ToUpper() + "' and upper(operatorid)='FLIPDEEL'");

                DataSet dssize = clsDataElements.SelectStatement_passing_sqlcmd(cmdsize);

                if (dssize.Tables[0].Rows.Count > 0)
                {


                    grid3.DataSource = dssize.Tables[0];


                    grid3.DataBind();


                }
                else
                {
                    grid3.DataSource = null;


                    grid3.DataBind();

                }

            }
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