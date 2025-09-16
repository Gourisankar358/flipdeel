using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;


namespace Credimond.Stockist
{
    public partial class BenList : System.Web.UI.Page
    {



        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.Session["StockId"] == null || this.Session["StockId"].ToString() == "")
            {
                base.Response.Redirect("../Login/Index.html");
                return;
            }



                if (!IsPostBack)
                {

                    bindadmin();
                    ddlAdmin.Items.Insert(0, "Select Beneficiary");

                    bindgrid();
       


                }

          
        }


        public void bindgrid()
        {

            string query = "select * from ben  where userid='" + Session["StockId"].ToString() + "'";

            if (ddlAdmin.SelectedItem.Text != "Select Beneficiary")
            {

                query += " and acno='"+ddlAdmin.SelectedItem.Value+"'";
    
            }


            if (txtFrom.Text.Trim()!="" && txtTo.Text.Trim()!="")
            {

                query += " and (cast(entrydate as date) between '" + Convert.ToDateTime(txtFrom.Text).ToString("dd-MMM-yyyy") + "' and '" + Convert.ToDateTime(txtTo.Text).ToString("dd-MMM-yyyy") + "')";

            }


            query += " order by id desc";


            SqlCommand cmd = new SqlCommand(query);

            DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);
            if (ds.Tables[0].Rows.Count > 0)
            {

                grid1.DataSource = ds.Tables[0];
                grid1.DataBind();

            }
            else
            {

                grid1.DataSource = null;
                grid1.DataBind();
             
            }

        }

        private void showmessage(string message)
        {
            string cleanmessage = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", "alert('" + cleanmessage + "');", true);
        }


        public void bindadmin()
        {
            SqlCommand cmd = new SqlCommand("select acname+'('+acno+')' as acname,acno from ben  where userid='" + Session["StockId"].ToString() + "' order by acname");
            DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlAdmin.DataSource = ds.Tables[0];
                ddlAdmin.DataTextField = "acname";
                ddlAdmin.DataValueField = "acno";
                ddlAdmin.DataBind();

            }
            else
            {
                ddlAdmin.DataSource = null;
                ddlAdmin.DataBind();

            }


        }

        protected void btnEd_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            GridViewRow gr = (GridViewRow)btn.NamingContainer;

            Label lblId = (Label)gr.FindControl("lblId");

            Response.Redirect("UserEdit.aspx?id="+lblId.Text+"");



        }
        protected void btnDel_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            GridViewRow gr = (GridViewRow)btn.NamingContainer;

            Label lblId = (Label)gr.FindControl("lblId");

            SqlCommand cmddel = new SqlCommand("delete from ben where id='" + lblId.Text + "'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmddel);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Deleted successfully');window.location='BenList.aspx';", true);



        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtFrom.Text.Trim() == "" && txtTo.Text.Trim() != "")
            {
                showmessage("Please write both from and to date");
                txtFrom.Focus();
                return;

            }


            if (txtFrom.Text.Trim() != "" && txtTo.Text.Trim() == "")
            {
                showmessage("Please write both from and to date");
                txtFrom.Focus();
                return;

            }





            if (txtFrom.Text.Trim() != "" && txtTo.Text.Trim() != "")
            {

                DateTime date1 = Convert.ToDateTime(txtFrom.Text);
                DateTime date2 = Convert.ToDateTime(txtTo.Text);

                if (date1 > date2)
                {


                    showmessage("From date can't be greater than to date");
                    txtFrom.Focus();
                    return;



                }






            }


            bindgrid();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {

            Response.Redirect("BenList.aspx");
        }







    }
}