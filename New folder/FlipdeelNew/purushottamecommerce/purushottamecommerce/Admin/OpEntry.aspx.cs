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
    public partial class OpEntry : System.Web.UI.Page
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
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("select * from operator order by id desc", this.conn);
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

            Label lblMob = (Label)this.grdview_menutype.Rows[e.RowIndex].FindControl("lblMob");


            int num = Convert.ToInt32(label.Text);
           
         
            this.conn.Open();
            SqlCommand sqlCommand = new SqlCommand(string.Concat("delete from operator where id=", num), this.conn);
            


            int num1 = sqlCommand.ExecuteNonQuery();


            SqlCommand cmddel = new SqlCommand("delete from tbl_login where userid='" + lblMob.Text.Trim() + "'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmddel);


            this.conn.Close();




            if (num1 > 0)
            {
                base.Response.Write("<script>alert('Operator Deleted Successfully');</script>");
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

                SqlCommand cmdupdate = new SqlCommand("update batchhits set hitcount=hitcount+1");
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdupdate);

                SqlCommand cmd48 = new SqlCommand("select top 1 hitcount from batchhits order by id desc");

                DataSet ds48 = clsDataElements.SelectStatement_passing_sqlcmd(cmd48);
                lblBatch.Text = ds48.Tables[0].Rows[0]["hitcount"].ToString();
                this.BindGrid();
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }



        protected void ed_click(object sender, EventArgs e)
        {

            LinkButton btn = (LinkButton)sender;

            GridViewRow gr = (GridViewRow)btn.NamingContainer;


            Label lblsubmenu_id = (Label)gr.FindControl("lblsubmenu_id");

            ViewState["id"] = lblsubmenu_id.Text;

            SqlCommand cmd = new SqlCommand("select * from operator where id='" + lblsubmenu_id.Text.Trim() + "'");

            DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

            if (ds.Tables[0].Rows.Count > 0)
            {

                txtOpname.Text = ds.Tables[0].Rows[0]["opname"].ToString();


                txtOpMob.Text = ds.Tables[0].Rows[0]["opid"].ToString();



                txtEmail.Text = ds.Tables[0].Rows[0]["email"].ToString();


                txtPass.Text = ds.Tables[0].Rows[0]["password"].ToString();

                txtOpMob.ReadOnly = true;


                if (ds.Tables[0].Rows[0]["seller"].ToString().ToUpper() == "YES")
                {
                    chk1.Checked = true;

                }

                else
                {
                    chk1.Checked = false;

                }


                if (ds.Tables[0].Rows[0]["products"].ToString().ToUpper() == "YES")
                {
                    chk2.Checked = true;

                }

                else
                {
                    chk2.Checked = false;

                }

                if (ds.Tables[0].Rows[0]["order1"].ToString().ToUpper() == "YES")
                {
                    chk3.Checked = true;

                }

                else
                {
                    chk3.Checked = false;

                }


                if (ds.Tables[0].Rows[0]["order2"].ToString().ToUpper() == "YES")
                {
                    chk4.Checked = true;

                }

                else
                {
                    chk4.Checked = false;

                }













            }





        }

        protected void sub_menu_Click(object sender, EventArgs e)
        {


 

                if (txtOpname.Text.Trim() == "")
                {

                    showmessage("Please write operator name");
                    txtOpname.Focus();
                    return;

                }



                if (txtOpMob.Text.Trim() == "")
                {

                    showmessage("Please write operator mobile no.");
                    txtOpMob.Focus();
                    return;

                }



  



                if (txtOpMob.Text.Trim().Length !=10)
                {

                    showmessage("Please write 10 digit operator mobile no.");
                    txtOpMob.Focus();
                    return;

                }


                if (txtPass.Text.Trim() == "")
                {

                    showmessage("Please write operator password");
                    txtPass.Focus();
                    return;

                }


                string seller = "NO", products = "NO", orders1 = "NO", orders2 = "NO";

                if (chk1.Checked == true)
                {
                    seller = "YES";

                }

                if (chk2.Checked == true)
                {
                    products = "YES";

                }
                if (chk3.Checked == true)
                {
                    orders1 = "YES";

                }

                if (chk4.Checked == true)
                {
                    orders2 = "YES";

                }









                if (ViewState["id"] == "")
                {

                    SqlCommand cmd = new SqlCommand("select * from operator where batchid='" + lblBatch.Text.Trim() + "'");

                    DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);


                    if (ds.Tables[0].Rows.Count == 0)
                    {

                    SqlCommand cmd8 = new SqlCommand("select * from operator where opid='" + txtOpMob.Text.Trim() + "'");

                    DataSet ds8 = clsDataElements.SelectStatement_passing_sqlcmd(cmd8);


                    if (ds8.Tables[0].Rows.Count > 0)
                    {
                        showmessage("Operator mobile no. already exists");
                        txtOpMob.Focus();
                        return;


                    }

                    SqlCommand cmdin = new SqlCommand("insert into operator(batchid,opid,opname,email,password,seller,products,order1,order2) values('" + lblBatch.Text.Trim() + "','" + txtOpMob.Text.Trim() + "','" + txtOpname.Text.Trim() + "','" + txtEmail.Text.Trim() + "','" + txtPass.Text.Trim() + "','" + seller + "','" + products + "','" + orders1 + "','" + orders2 + "')");

                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);


                    SqlCommand cmdin2 = new SqlCommand("insert into tbl_login(userid,password,loginperson,status) values('" + txtOpMob.Text.Trim() + "','" + txtPass.Text.Trim() + "','OPERATOR','1')");


                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);
                    }
                    

            ScriptManager.RegisterStartupScript(this, base.GetType(), "alert", "alert('Operator Created Successfully');window.location ='OpEntry.aspx';", true);
                
                }

                else
                {


                    SqlCommand cmdin = new SqlCommand("update operator set opname='" + txtOpname.Text.Trim() + "',email='" + txtEmail.Text.Trim() + "',password='" + txtPass.Text.Trim() + "',seller='" + seller + "',products='" + products + "',order1='" + orders1 + "',order2='" + orders2 + "' where id='" + ViewState["id"] + "'");

                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);


                    SqlCommand cmdin2 = new SqlCommand("update tbl_login set password='" + txtPass.Text.Trim() + "' where userid='" + txtOpMob.Text.Trim() + "'");


                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);
                      ScriptManager.RegisterStartupScript(this, base.GetType(), "alert", "alert('Operator Updated Successfully');window.location ='OpEntry.aspx';", true);
                
                }




         
           
        }





    }
}