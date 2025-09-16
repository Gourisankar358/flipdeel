using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace purushottamecommerce.Admin
{
    public partial class PendingList : System.Web.UI.Page
    {
        public void bindgrid()
        {
            string str = "select * from cof where isnull(status,'')=''";
            if (this.txtFrom.Text.Trim() != "" && this.txtTo.Text.Trim() != "")
            {
                string str1 = str;
                string[] strArrays = new string[] { str1, " and (cast(date as date) between '", null, null, null, null };
                string[] strArrays1 = strArrays;
                DateTime dateTime = Convert.ToDateTime(this.txtFrom.Text);
                strArrays1[2] = dateTime.ToString("dd-MMM-yyyy");
                strArrays1[3] = "' and '";
                DateTime dateTime1 = Convert.ToDateTime(this.txtTo.Text);
                strArrays1[4] = dateTime1.ToString("dd-MMM-yyyy");
                strArrays1[5] = "')";
                str = string.Concat(strArrays1);
            }
            str = string.Concat(str, " order by id desc");
            DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(str));
            if (dataSet.Tables[0].Rows.Count > 0)
            {
                this.grid1.DataSource = dataSet.Tables[0];
                this.grid1.DataBind();
                return;
            }
            this.grid1.DataSource = null;
            this.grid1.DataBind();
      
        }

        protected void btnDel_Click(object sender, EventArgs e)
        {
            GridViewRow namingContainer = (GridViewRow)((Button)sender).NamingContainer;
            Label label = (Label)namingContainer.FindControl("lblId");
            SqlCommand sqlCommand = new SqlCommand(string.Concat("delete from pending where id='", label.Text, "'"));
            clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand);
   
            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Deleted successfully');window.location='PendingList.aspx';", true);
        }

        protected void btnEd_Click(object sender, EventArgs e)
        {
            GridViewRow namingContainer = (GridViewRow)((Button)sender).NamingContainer;
            Label label = (Label)namingContainer.FindControl("lblId");
            Label label1 = (Label)namingContainer.FindControl("lblAssId");
            if (label1.Text.Trim() == "Stockist")
            {
                base.Response.Redirect(string.Concat("CofEntry.aspx?id=", label.Text));
            }
            if (label1.Text.Trim() == "Distributor")
            {
                base.Response.Redirect(string.Concat("ManagerEntry.aspx?id=", label.Text));
            }
            if (label1.Text.Trim() == "Retailer")
            {
                base.Response.Redirect(string.Concat("SrEntry.aspx?id=", label.Text));
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (this.txtFrom.Text.Trim() == "" && this.txtTo.Text.Trim() != "")
            {
                this.showmessage("Please write both from and to date");
                this.txtFrom.Focus();
                return;
            }
            if (this.txtFrom.Text.Trim() != "" && this.txtTo.Text.Trim() == "")
            {
                this.showmessage("Please write both from and to date");
                this.txtFrom.Focus();
                return;
            }
            if (!(this.txtFrom.Text.Trim() != "") || !(this.txtTo.Text.Trim() != "") || !(Convert.ToDateTime(this.txtFrom.Text) > Convert.ToDateTime(this.txtTo.Text)))
            {
                this.bindgrid();
                return;
            }
            this.showmessage("From date can't be greater than to date");
            this.txtFrom.Focus();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            base.Response.Redirect("PendingList.aspx");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.Session["AdminID"] == null || this.Session["AdminID"].ToString() == "")
            {
                base.Response.Redirect("../Login/Index.html");
                return;
            }
            if (!base.IsPostBack)
            {
                this.bindgrid();
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }


        protected void btn1_click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            string a = btn.CommandArgument;

            if (a != "")
            {

                Response.AppendHeader("Content-Disposition", "attachment; filename=" + a + "");
                Response.TransmitFile(Server.MapPath("~/MemberPhoto/" + a + ""));
                Response.End();
            }

            else
            {

                showmessage("No file uploaded");
                return;


            }


        }
        protected void btnEd_Click4(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            GridViewRow gr = (GridViewRow)btn.NamingContainer;

            Label lblId = (Label)gr.FindControl("lblAssId");
            Label lblCeoId = (Label)gr.FindControl("lblCeoId");
            

            SqlCommand cmddel = new SqlCommand("update cof set status='ACTIVE' where assid='" + lblId.Text + "'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmddel);

            SqlCommand cmd = new SqlCommand("cofentry4");


            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@assid", lblId.Text.Trim());

            cmd.Parameters.AddWithValue("@ceoid", lblCeoId.Text.Trim());

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmd);

            ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Updated successfully');window.location='PendingList.aspx';", true);



        }


    }
}