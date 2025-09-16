using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Configuration;


namespace purushottamecommerce.Admin
{
    public partial class PinList : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        private DataSet ds;

        private SqlDataAdapter da;

        private SqlCommand cmd;
        public void bindgrid()
        {
       



            string query="select * from pincode where 1=1";


            if(Ddl_Name.SelectedItem.Text!="--Select Menu--")
            {

             query +=" and upper(menu)='"+Ddl_Name.SelectedItem.Text.ToString().ToUpper()+"'";

            }

            if(txtNo.Text.Trim()!="")
            {

           query +=" and pin='"+txtNo.Text.Trim()+"'";

            }



                query +=" order by id desc";




            SqlCommand cmd=new SqlCommand(query);

            DataSet ds=clsDataElements.SelectStatement_passing_sqlcmd(cmd);


            if(ds.Tables[0].Rows.Count>0)
            {

                grid1.DataSource=ds.Tables[0];
                grid1.DataBind();


            }

            else
            {

           grid1.DataSource=null;
                grid1.DataBind();
            }



        }

        protected void btnDel_Click(object sender, EventArgs e)
        {
            GridViewRow namingContainer = (GridViewRow)((Button)sender).NamingContainer;
            Label label = (Label)namingContainer.FindControl("lblId");
            Label label1 = (Label)namingContainer.FindControl("lblAssId");
            SqlCommand sqlCommand = new SqlCommand(string.Concat("delete from Officer where id='", label.Text, "'"));
            clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand);
            SqlCommand sqlCommand1 = new SqlCommand(string.Concat("delete from tbl_login where userid='", label1.Text, "'"));
            clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand1);
            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Deleted successfully');window.location='OfficerView.aspx';", true);
        }

        protected void btnEd_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            Label label = (Label)((GridViewRow)button.NamingContainer).FindControl("lblId");
            base.Response.Redirect(string.Concat("OfficerEdit.aspx?id=", label.Text));
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            bindgrid();
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            base.Response.Redirect("PinList.aspx");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["filogin"] == null)
            {
                Response.Redirect("../Login/index.html");


            }
            if (!base.IsPostBack)
            {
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

                Ddl_Name.Items.Insert(0, "--Select Menu--");

                this.bindgrid();
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }


        protected void grdview_menutype_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            this.grid1.PageIndex = e.NewPageIndex;
            this.bindgrid();
        }




        protected void grdview_menutype_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Label label = (Label)this.grid1.Rows[e.RowIndex].FindControl("lblId");
            int num = Convert.ToInt32(label.Text);
            SqlCommand sqlCommand = new SqlCommand(string.Concat("delete from pincode where id=", num), this.conn);
            this.conn.Open();
            int num1 = sqlCommand.ExecuteNonQuery();
            this.conn.Close();
            if (num1 > 0)
            {
                base.Response.Write("<script>alert('Record Deleted Successfully');</script>");
                this.bindgrid();
            }
        }




    }
}