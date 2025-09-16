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
    public partial class noticeentry : System.Web.UI.Page
    {
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat("select * from notice where batchid='", this.lblBatch.Text.Trim(), "'"))).Tables[0].Rows.Count == 0)
            {
                DateTime universalTime = DateTime.Now.ToUniversalTime();
                DateTime dateTime = TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
                if (this.txtHead.Text.Trim() == "")
                {
                    this.showmessage("Please write  heading");
                    this.txtHead.Focus();
                    return;
                }
                if (this.txtDes.Text.Trim() == "")
                {
                    this.showmessage("Please write description");
                    this.txtDes.Focus();
                    return;
                }
                string[] strArrays = new string[] { "insert into notice( head, des, date, type, batchid) values('", this.txtHead.Text.Trim(), "','", this.txtDes.Text.Trim(), "','", null, null, null, null, null, null };
                string[] str = strArrays;
                DateTime dateTime1 = Convert.ToDateTime(dateTime);
                str[5] = dateTime1.ToString("dd-MMM-yyyy");
                str[6] = "','";
                str[7] = "";
                str[8] = "','";
                str[9] = this.lblBatch.Text.Trim();
                str[10] = "')";
                SqlCommand sqlCommand = new SqlCommand(string.Concat(str));
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand);
            }
            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Entered successfully');window.location='NoticeEntry.aspx';", true);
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
                DateTime universalTime = DateTime.Now.ToUniversalTime();
                TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
                int num = 0;
                int num1 = 0;
                int num2 = 0;
                int num3 = 0;
                int num4 = 0;
                int num5 = 0;
                int num6 = 0;
                int num7 = 0;
                int millisecond = DateTime.Now.Millisecond;
                num = int.Parse(millisecond.ToString());
                int second = DateTime.Now.Second;
                num1 = int.Parse(second.ToString()) + 25;
                int second1 = DateTime.Now.Second;
                num2 = int.Parse(second1.ToString()) + 112;
                int second2 = DateTime.Now.Second;
                num3 = int.Parse(second2.ToString()) + 199;
                int second3 = DateTime.Now.Second;
                num4 = int.Parse(second3.ToString()) + 161;
                int second4 = DateTime.Now.Second;
                num5 = int.Parse(second4.ToString()) + 12;
                int second5 = DateTime.Now.Second;
                num6 = int.Parse(second5.ToString()) + 15;
                int millisecond1 = DateTime.Now.Millisecond;
                num7 = int.Parse(millisecond1.ToString());
                int num8 = (new Random()).Next(1111, 9999);
                string str = num8.ToString();
                object[] objArray = new object[] { str, num7, num, num1, num2, num3, num4, num5, num6 };
                string str1 = string.Concat(objArray);
                string upper = str1.Substring(0, 6).ToUpper();
                string.Concat("EX", upper);
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(new SqlCommand("update batchhits set hitcount=hitcount+1"));
                DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select top 1 hitcount from batchhits order by id desc"));
                this.lblBatch.Text = dataSet.Tables[0].Rows[0]["hitcount"].ToString();
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }
    }
}