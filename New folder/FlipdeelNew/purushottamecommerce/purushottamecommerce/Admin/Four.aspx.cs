using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;using System.Configuration;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace purushottamecommerce.Admin
{
    public partial class Four : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        protected void BindGrid()
        {
            DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select * from four order by id desc"));
            if (dataSet.Tables[0].Rows.Count <= 0)
            {
                this.grdview_menutype.DataSource = null;
                this.grdview_menutype.DataBind();
                return;
            }
            this.grdview_menutype.DataSource = dataSet.Tables[0];
            this.grdview_menutype.DataBind();
        }

        protected void btndel_click(object sender, EventArgs e)
        {
            LinkButton linkButton = (LinkButton)sender;
            SqlCommand sqlCommand = new SqlCommand(string.Concat("delete from four where id=", linkButton.CommandArgument), this.conn);
            this.conn.Open();
            int num = sqlCommand.ExecuteNonQuery();
            this.conn.Close();
            if (num > 0)
            {
                base.Response.Write("<script>alert('Record Deleted Successfully');</script>");
                this.BindGrid();
            }
        }












        protected void btnedit_click(object sender, EventArgs e)
        {
            string commandArgument = ((LinkButton)sender).CommandArgument;
            this.ViewState["id"] = commandArgument;


            SqlCommand cmd = new SqlCommand("select * from four");

            DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

            if (ds.Tables[0].Rows.Count > 0)
            {


                bindcat();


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
                    sqlCommand.CommandText = "select product_code from product_details where   product_code like @Search + '%'";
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

        protected void grdview_menutype_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            this.grdview_menutype.PageIndex = e.NewPageIndex;
            this.BindGrid();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["filogin"] == null)
            {
                Response.Redirect("../Login/index.html");


            }
           
            if (!base.IsPostBack)
            {
                this.ViewState["id"] = "";
                bindcat();

                BindGrid();




            }
        }


        public void bindcat()
        {

            SqlCommand cmd = new SqlCommand("select * from menu order by menu_id");

            DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

            if (ds.Tables[0].Rows.Count > 0)
            {

             




                SqlCommand cmd9 = new SqlCommand("select * from four");

                DataSet ds9 = clsDataElements.SelectStatement_passing_sqlcmd(cmd9);



                if (ds9.Tables[0].Rows.Count > 0)
                {

     





                }







            }





        }







        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }

        protected void sub_menu_Click(object sender, EventArgs e)
        {


            //if (ViewState["id"] == "")
            //{
            //    showmessage("Please edit and update");
            //    return;

            //}

            if (Upload1.HasFile == true)
            {

                System.Drawing.Image img = System.Drawing.Image.FromStream(Upload1.PostedFile.InputStream);
                int height = img.Height;
                int width = img.Width;

                if (width != 650 || height != 792)
                {

                    showmessage("Electronics image size should be 650px X 792px");

                    return;


                }



            }



            if (Upload2.HasFile == true)
            {

                System.Drawing.Image img = System.Drawing.Image.FromStream(Upload2.PostedFile.InputStream);
                int height = img.Height;
                int width = img.Width;

                if (width != 650 || height != 792)
                {

                    showmessage("Latest Collection image size should be 650px X 792px");

                    return;


                }



            }



            if (Upload3.HasFile == true)
            {

                System.Drawing.Image img = System.Drawing.Image.FromStream(Upload3.PostedFile.InputStream);
                int height = img.Height;
                int width = img.Width;

                if (width != 650 || height != 792)
                {

                    showmessage("Fashion image size should be 650px X 792px");

                    return;


                }



            }



            if (Upload4.HasFile == true)
            {

                System.Drawing.Image img = System.Drawing.Image.FromStream(Upload4.PostedFile.InputStream);
                int height = img.Height;
                int width = img.Width;

                if (width != 650 || height != 792)
                {

                    showmessage("Beauty image size should be 650px X 792px");

                    return;


                }



            }



            if (Upload5.HasFile == true)
            {

                System.Drawing.Image img = System.Drawing.Image.FromStream(Upload5.PostedFile.InputStream);
                int height = img.Height;
                int width = img.Width;

                if (width != 650 || height != 792)
                {

                    showmessage("Kitchen image size should be 650px X 792px");

                    return;


                }



            }



            if (Upload6.HasFile == true)
            {

                System.Drawing.Image img = System.Drawing.Image.FromStream(Upload6.PostedFile.InputStream);
                int height = img.Height;
                int width = img.Width;

                if (width != 650 || height != 792)
                {

                    showmessage("Furniture image size should be 650px X 792px");

                    return;


                }



            }



            if (Upload7.HasFile == true)
            {

                System.Drawing.Image img = System.Drawing.Image.FromStream(Upload7.PostedFile.InputStream);
                int height = img.Height;
                int width = img.Width;

                if (width != 650 || height != 792)
                {

                    showmessage("Travel image size should be 650px X 792px");

                    return;


                }



            }

            if (Upload8.HasFile == true)
            {

                System.Drawing.Image img = System.Drawing.Image.FromStream(Upload8.PostedFile.InputStream);
                int height = img.Height;
                int width = img.Width;

                if (width != 650 || height != 792)
                {

                    showmessage("Grocery image size should be 650px X 792px");

                    return;


                }



            }













            if (Upload1.HasFile == true)
            {
                string extension = "";
                string str = "";
                string str1 = "";
                extension = Path.GetExtension(this.Upload1.FileName);
                DateTime now = DateTime.Now;
                str = string.Concat(now.ToString("yyyyMMdd_HHmmssffff"), extension);
                str1 = string.Concat("../ProductImg/", str);
                this.Upload1.SaveAs(base.MapPath(str1));

                SqlCommand cmdin2 = new SqlCommand("update four set filename1='"+str.ToString()+"'");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);

            }




            if (Upload2.HasFile == true)
            {
                string extension = "";
                string str = "";
                string str1 = "";
                extension = Path.GetExtension(this.Upload2.FileName);
                DateTime now = DateTime.Now;
                str = string.Concat(now.ToString("yyyyMMdd_HHmmssffff"), extension);
                str1 = string.Concat("../ProductImg/", str);
                this.Upload2.SaveAs(base.MapPath(str1));

                SqlCommand cmdin2 = new SqlCommand("update four set filename2='" + str.ToString() + "'");



                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);
            }


            if (Upload3.HasFile == true)
            {
                string extension = "";
                string str = "";
                string str1 = "";
                extension = Path.GetExtension(this.Upload3.FileName);
                DateTime now = DateTime.Now;
                str = string.Concat(now.ToString("yyyyMMdd_HHmmssffff"), extension);
                str1 = string.Concat("../ProductImg/", str);
                this.Upload3.SaveAs(base.MapPath(str1));

                SqlCommand cmdin2 = new SqlCommand("update four set filename3='" + str.ToString() + "'");


                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);

            }


            if (Upload4.HasFile == true)
            {
                string extension = "";
                string str = "";
                string str1 = "";
                extension = Path.GetExtension(this.Upload4.FileName);
                DateTime now = DateTime.Now;
                str = string.Concat(now.ToString("yyyyMMdd_HHmmssffff"), extension);
                str1 = string.Concat("../ProductImg/", str);
                this.Upload4.SaveAs(base.MapPath(str1));

                SqlCommand cmdin2 = new SqlCommand("update four set filename4='" + str.ToString() + "'");



                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);

            }







            if (Upload5.HasFile == true)
            {
                string extension = "";
                string str = "";
                string str1 = "";
                extension = Path.GetExtension(this.Upload5.FileName);
                DateTime now = DateTime.Now;
                str = string.Concat(now.ToString("yyyyMMdd_HHmmssffff"), extension);
                str1 = string.Concat("../ProductImg/", str);
                this.Upload5.SaveAs(base.MapPath(str1));

                SqlCommand cmdin2 = new SqlCommand("update four set filename5='" + str.ToString() + "'");



                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);

            }




            if (Upload6.HasFile == true)
            {
                string extension = "";
                string str = "";
                string str1 = "";
                extension = Path.GetExtension(this.Upload6.FileName);
                DateTime now = DateTime.Now;
                str = string.Concat(now.ToString("yyyyMMdd_HHmmssffff"), extension);
                str1 = string.Concat("../ProductImg/", str);
                this.Upload6.SaveAs(base.MapPath(str1));

                SqlCommand cmdin2 = new SqlCommand("update four set filename6='" + str.ToString() + "'");



                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);

            }








            if (Upload7.HasFile == true)
            {
                string extension = "";
                string str = "";
                string str1 = "";
                extension = Path.GetExtension(this.Upload7.FileName);
                DateTime now = DateTime.Now;
                str = string.Concat(now.ToString("yyyyMMdd_HHmmssffff"), extension);
                str1 = string.Concat("../ProductImg/", str);
                this.Upload7.SaveAs(base.MapPath(str1));

                SqlCommand cmdin2 = new SqlCommand("update four set filename7='" + str.ToString() + "'");



                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);

            }




            if (Upload8.HasFile == true)
            {
                string extension = "";
                string str = "";
                string str1 = "";
                extension = Path.GetExtension(this.Upload8.FileName);
                DateTime now = DateTime.Now;
                str = string.Concat(now.ToString("yyyyMMdd_HHmmssffff"), extension);
                str1 = string.Concat("../ProductImg/", str);
                this.Upload8.SaveAs(base.MapPath(str1));

                SqlCommand cmdin2 = new SqlCommand("update four set filename8='" + str.ToString() + "'");



                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);

            }





            //if (ViewState["id"] != "")
            //{

            //SqlCommand cmdin = new SqlCommand("update four set cat1='" + ddlCat1.SelectedItem.Text + "',cat2='" + ddlCat2.SelectedItem.Text + "',cat3='" + ddlCat3.SelectedItem.Text + "',cat4='" + ddlCat4.SelectedItem.Text + "',subcat1='" + ddlCat1.SelectedItem.Value + "',subcat2='" + ddlCat2.SelectedItem.Value + "',subcat3='" + ddlCat3.SelectedItem.Value + "',subcat4='" + ddlCat4.SelectedItem.Value + "'");



            //    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);


            //}


            showmessage("Updated Successfully.");
            BindGrid();








        }

















    }
}