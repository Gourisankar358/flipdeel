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
    public partial class Self : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        private DataSet ds;

        private SqlDataAdapter da;

        private SqlCommand cmd;
   

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.Session["AdminID"] == null || this.Session["AdminID"].ToString() == "")
            {
                base.Response.Redirect("../Login/Index.html");
            }
            if (!base.IsPostBack)
            {

                SqlCommand cmd = new SqlCommand("select * from ranks where rankid>1 order by id");


                DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

                if (ds.Tables[0].Rows.Count > 0)
                {

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {


                        if (i == 0)
                        {
                            txt1.Text = ds.Tables[0].Rows[i]["selfamt"].ToString();
                        }

                        if (i == 1)
                        {
                            txt2.Text = ds.Tables[0].Rows[i]["selfamt"].ToString();
                        }


                        if (i == 2)
                        {
                            txt3.Text = ds.Tables[0].Rows[i]["selfamt"].ToString();
                        }
                        if (i == 3)
                        {
                            txt4.Text = ds.Tables[0].Rows[i]["selfamt"].ToString();
                        }
                        if (i == 4)
                        {
                            txt5.Text = ds.Tables[0].Rows[i]["selfamt"].ToString();
                        }

                        if (i == 5)
                        {
                            txt6.Text = ds.Tables[0].Rows[i]["selfamt"].ToString();
                        }
                        if (i == 6)
                        {
                            txt7.Text = ds.Tables[0].Rows[i]["selfamt"].ToString();
                        }


                        if (i == 7)
                        {
                            txt8.Text = ds.Tables[0].Rows[i]["selfamt"].ToString();
                        }




                    }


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




                if (txt1.Text.Trim() == "")
                {
                    this.showmessage("Please write target amount for all the ranks");
                    txt1.Focus();
                    return;
                }

                if (txt2.Text.Trim() == "")
                {
                    this.showmessage("Please write target amount for all the ranks");
                    txt2.Focus();
                    return;
                }


                if (txt3.Text.Trim() == "")
                {
                    this.showmessage("Please write target amount for all the ranks");
                    txt3.Focus();
                    return;
                }


                if (txt4.Text.Trim() == "")
                {
                    this.showmessage("Please write target amount for all the ranks");
                    txt4.Focus();
                    return;
                }


                if (txt5.Text.Trim() == "")
                {
                    this.showmessage("Please write target amount for all the ranks");
                    txt5.Focus();
                    return;
                }

                if (txt6.Text.Trim() == "")
                {
                    this.showmessage("Please write target amount for all the ranks");
                    txt6.Focus();
                    return;
                }

                if (txt7.Text.Trim() == "")
                {
                    this.showmessage("Please write target amount for all the ranks");
                    txt7.Focus();
                    return;
                }

                if (txt8.Text.Trim() == "")
                {
                    this.showmessage("Please write target amount for all the ranks");
                    txt8.Focus();
                    return;
                }




                SqlCommand cmdup2 = new SqlCommand("update ranks set selfamt='"+txt1.Text.Trim()+"' where rankid=2");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup2);

                SqlCommand cmdup3 = new SqlCommand("update ranks set selfamt='" + txt2.Text.Trim() + "' where rankid=3");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup3);


                SqlCommand cmdup4 = new SqlCommand("update ranks set selfamt='" + txt3.Text.Trim() + "' where rankid=4");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup4);




                SqlCommand cmdup5 = new SqlCommand("update ranks set selfamt='" + txt4.Text.Trim() + "' where rankid=5");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup5);


                SqlCommand cmdup6 = new SqlCommand("update ranks set selfamt='" + txt5.Text.Trim() + "' where rankid=6");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup6);

                SqlCommand cmdup7 = new SqlCommand("update ranks set selfamt='" + txt6.Text.Trim() + "' where rankid=7");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup7);

                SqlCommand cmdup8 = new SqlCommand("update ranks set selfamt='" + txt7.Text.Trim() + "' where rankid=8");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup8);

                SqlCommand cmdup9 = new SqlCommand("update ranks set selfamt='" + txt8.Text.Trim() + "' where rankid=9");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup9);








                            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Record Inserted Successfully');window.location ='Self.aspx';", true);
              


        }










    }
}