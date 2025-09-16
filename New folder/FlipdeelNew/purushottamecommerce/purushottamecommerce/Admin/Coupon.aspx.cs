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
    public partial class Coupon : System.Web.UI.Page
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
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("select * from coupon order by id desc", this.conn);
            DataSet dataSet = new DataSet();
            sqlDataAdapter.Fill(dataSet);
            this.grdview_menutype.DataSource = dataSet;
            this.grdview_menutype.DataBind();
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
            if (this.Session["AdminID"] == null || this.Session["AdminID"].ToString() == "")
            {
                base.Response.Redirect("../Login/Index.html");
            }
            if (!base.IsPostBack)
            {
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(new SqlCommand("update batchhits set hitcount=hitcount+1"));
                DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select top 1 hitcount from batchhits order by id desc"));
                this.lblBatch.Text = dataSet.Tables[0].Rows[0]["hitcount"].ToString();
    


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

            SqlCommand cmd = new SqlCommand("select * from batch where isnull(batchid,'')='"+lblBatch.Text.Trim()+"'");

            DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

            if(ds.Tables[0].Rows.Count==0)
            {


                if (this.txtNo.Text.Trim() == "")
                {
                    this.showmessage("Please write no. of coupons");
                    this.txtNo.Focus();
                    return;
                }


                if (this.txtPer.Text.Trim() == "")
                {
                    this.showmessage("Please write percentage");
                    this.txtPer.Focus();
                    return;
                }




                SqlCommand cmdin = new SqlCommand("insert into batch(batchid) values('"+lblBatch.Text.Trim()+"')");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);
                Random rnd = new Random();

                for (int i = 0; i < Convert.ToInt32(txtNo.Text); i++)
                {
          
                    string pinnofinal1 = rnd.Next(111111, 999999).ToString();


                    SqlCommand cmdin2 = new SqlCommand("insert into coupon(per,no,type,assignid) values('" + txtPer.Text.Trim() + "','"+pinnofinal1.ToString()+"','UNUSED','')");

                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);

                }



     
                        }
                     



                            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Record Inserted Successfully');window.location ='Coupon.aspx';", true);
              


        }










    }
}