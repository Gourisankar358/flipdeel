using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;


namespace purushottamecommerce.SeniorCommander
{
    public partial class ComList : System.Web.UI.Page
    {
        public void bindgrid()
        {
  
            string str = "select c.assid,c.com,cast(c.date as date) as date,s.name,c.fromid,c.fromlevel,c.orderid  from comm c inner join cof s on c.assid=s.assid    where c.assid='"+Request.Cookies["fclogin"].Value.ToString()+"' and c.com<>0.00";
            if (this.txtFrom.Text.Trim() != "" && this.txtTo.Text.Trim() != "")
            {
                string str1 = str;
                string[] strArrays = new string[] { str1, " and (cast(c.date as date) between '", null, null, null, null };
                string[] strArrays1 = strArrays;
                DateTime dateTime = Convert.ToDateTime(this.txtFrom.Text);
                strArrays1[2] = dateTime.ToString("dd-MMM-yyyy");
                strArrays1[3] = "' and '";
                DateTime dateTime1 = Convert.ToDateTime(this.txtTo.Text);
                strArrays1[4] = dateTime1.ToString("dd-MMM-yyyy");
                strArrays1[5] = "')";
                str = string.Concat(strArrays1);
            }
            str = string.Concat(str, "  order by c.id desc");
            DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(str));
            if (dataSet.Tables[0].Rows.Count > 0)
            {
                this.grid1.DataSource = dataSet.Tables[0];
                this.grid1.DataBind();
                return;
            }
            this.grid1.DataSource = null;
            this.grid1.DataBind();
            this.showmessage("No records found");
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
            base.Response.Redirect("ComList.aspx");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["fclogin"] == null)
            {
                Response.Redirect("../Login/index.html");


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





        protected void grdview_menutype_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            this.grid1.PageIndex = e.NewPageIndex;
            this.bindgrid();
        }





    }
}