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
    public partial class submenu : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        private DataSet ds;

        private SqlDataAdapter da;

        private SqlCommand cmd;
        protected void BindGrid()
        {
            if (this.conn.State == ConnectionState.Closed)
            {
                this.conn.Open();
            }
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("select * from submenu order by submenu_id desc", this.conn);
            DataSet dataSet = new DataSet();
            sqlDataAdapter.Fill(dataSet);
            this.grdview_menutype.DataSource = dataSet;
            this.grdview_menutype.DataBind();
        }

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

        protected void grdview_menutype_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            this.grdview_menutype.PageIndex = e.NewPageIndex;
            this.BindGrid();
        }

        protected void grdview_menutype_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Label label = (Label)this.grdview_menutype.Rows[e.RowIndex].FindControl("lblsubmenu_id");
            int num = Convert.ToInt32(label.Text);
            SqlCommand sqlCommand = new SqlCommand(string.Concat("delete from submenu where submenu_id=", num), this.conn);
            this.conn.Open();
            int num1 = sqlCommand.ExecuteNonQuery();
            this.conn.Close();
            if (num1 > 0)
            {
                base.Response.Write("<script>alert('Submenu Deleted Successfully');</script>");
                this.BindGrid();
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

                ViewState["id"] = "";
                txt_sub_menu.ReadOnly = false;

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
                this.BindGrid();
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }

        protected void sub_menu_Click(object sender, EventArgs e)
        {
            try
            {




                if (ViewState["id"] == "")
                {



                    if (this.txt_sub_menu.Text.Trim() == "")
                    {
                        this.showmessage("Please write sub-menu");
                        this.txt_sub_menu.Focus();
                    }
                    else
                    {
                        DataTable dataTable = new DataTable();
                        string[] upper = new string[] { "select * from submenu where  upper(submenu_name)='", this.txt_sub_menu.Text.ToString().ToUpper(), "'" };
                        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat(upper), this.conn);
                        sqlDataAdapter.Fill(dataTable);
                        if (dataTable.Rows.Count > 0)
                        {
                            this.showmessage("This sub-menu  already exists");
                        }
                        else
                        {

                            if (Upload.HasFile == false)
                            {
                                this.showmessage("Please upload sub-menu image");
                                this.Upload.Focus();
                                return;
                            }


                            System.Drawing.Image img = System.Drawing.Image.FromStream(Upload.PostedFile.InputStream);
                            int height = img.Height;
                            int width = img.Width;

                            if (width != 750 || height != 1000)
                            {

                                showmessage("size should be 750px X 1000px");

                                return;


                            }

                            string extension = "";
                            string str = "";
                            string str1 = "";
                            extension = System.IO.Path.GetExtension(this.Upload.FileName);
                            DateTime now = DateTime.Now;
                            str = string.Concat(now.ToString("yyyyMMdd_HHmmssffff"), extension);
                            str1 = string.Concat("../ProductImg/", str);
                            this.Upload.SaveAs(base.MapPath(str1));



                            string str2 = this.txt_sub_menu.Text.ToUpper();
                            if (this.Ddl_Name.SelectedItem.Text.ToString() != null || this.Ddl_Name.SelectedItem.Text.ToString() != " ")
                            {
                                HttpContext.Current.Session["menu_name"] = this.Ddl_Name.SelectedItem.Text;
                                HttpContext.Current.Session["menu_id"] = this.Ddl_Name.SelectedValue;
                                if (this.conn.State == ConnectionState.Closed)
                                {
                                    this.conn.Open();
                                }
                                SqlCommand sqlCommand = new SqlCommand("insert into submenu (submenu_name,menu_id,menu_name,filename) values(@submenu_name,@menu_id,@menu_name,'" + str + "')", this.conn);
                                sqlCommand.Parameters.AddWithValue("@submenu_name", str2);
                                sqlCommand.Parameters.AddWithValue("@menu_id", HttpContext.Current.Session["menu_id"].ToString());
                                sqlCommand.Parameters.AddWithValue("@menu_name", HttpContext.Current.Session["menu_name"].ToString());
                                if (sqlCommand.ExecuteNonQuery() > 0)
                                {
                                    ScriptManager.RegisterStartupScript(this, base.GetType(), "alert", "alert('Sub-menu Created Successfully');window.location ='submenu.aspx';", true);
                                }
                                this.txt_sub_menu.Text = string.Empty;
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, base.GetType(), "alert", "alert('Please Enter Submenu name !!');window.location ='submenu.aspx';", true);
                            }







                        }
                    }


                }

                else
                {


                    if (Upload.HasFile == true)
                    {

                        System.Drawing.Image img = System.Drawing.Image.FromStream(Upload.PostedFile.InputStream);
                        int height = img.Height;
                        int width = img.Width;

                        if (width != 750 || height != 1000)
                        {

                            showmessage("size should be 750px X 1000px");

                            return;


                        }



                    }



                    SqlCommand cmdup4 = new SqlCommand("update submenu set menu_name='" + Ddl_Name.SelectedItem.Text + "',menu_id='" + Ddl_Name.SelectedItem.Value + "' where submenu_id='" + ViewState["id"] + "'");

                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup4);
                    if (Upload.HasFile == true)
                    {
                        string extension = "";
                        string str = "";
                        string str1 = "";
                        extension = System.IO.Path.GetExtension(this.Upload.FileName);
                        DateTime now = DateTime.Now;
                        str = string.Concat(now.ToString("yyyyMMdd_HHmmssffff"), extension);
                        str1 = string.Concat("../ProductImg/", str);
                        this.Upload.SaveAs(base.MapPath(str1));
                        SqlCommand cmdup5 = new SqlCommand("update submenu set filename='" + str.ToString() + "' where submenu_id='" + ViewState["id"] + "'");

                        clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup5);

                    }
                    ScriptManager.RegisterStartupScript(this, base.GetType(), "alert", "alert('Updated Successfully');window.location ='submenu.aspx';", true);

                }













            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                ScriptManager.RegisterStartupScript(this, base.GetType(), "alert", string.Concat("alert('", exception.Message, "');"), true);
            }
        }







        protected void btnedit_click(object sender, EventArgs e)
        {
            string commandArgument = ((LinkButton)sender).CommandArgument;
            this.ViewState["id"] = commandArgument;
            txt_sub_menu.ReadOnly = true;
            SqlCommand sqlCommand = new SqlCommand(string.Concat("select * from submenu where submenu_id='", this.ViewState["id"], "'"));
            DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
            if (dataSet.Tables[0].Rows.Count > 0)
            {
      

                this.txt_sub_menu.Text = dataSet.Tables[0].Rows[0]["submenu_name"].ToString();



                Ddl_Name.Items.Clear();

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
                Ddl_Name.Items.Remove(Ddl_Name.Items.FindByText(dataSet.Tables[0].Rows[0]["menu_name"].ToString()));

                Ddl_Name.Items.Insert(0, new ListItem(dataSet.Tables[0].Rows[0]["menu_name"].ToString(), dataSet.Tables[0].Rows[0]["menu_id"].ToString()));


            }
        }














    }
}