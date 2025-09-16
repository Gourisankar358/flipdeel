using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PHINIX.Admin
{
    public partial class Charges : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
 

                if (!IsPostBack)
                {
                    ViewState["trantype"] = "";

                    SqlCommand cmd = new SqlCommand("select * from netbankingcharges order by id desc");

                    DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        GridView1.DataSource = ds.Tables[0];
                        GridView1.DataBind();


                    }
                    else
                    {
                        GridView1.DataSource = null;
                        GridView1.DataBind();

                    }

                }
           
        }
        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            SqlCommand cmd = new SqlCommand("select * from netbankingcharges order by id desc");

            DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

            if (ds.Tables[0].Rows.Count > 0)
            {
                GridView1.DataSource = ds.Tables[0];
                GridView1.DataBind();


            }
            else
            {
                GridView1.DataSource = null;
                GridView1.DataBind();

            }
        }


        private void showmessage(string message)
        {
            string cleanmessage = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", "alert('" + cleanmessage + "');", true);


        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            //if (ddlType.SelectedItem.Text == "Select Transfer Type")
            //{
            //    showmessage("Please select transfer  type");
            //    ddlType.Focus();
            //    return;

            //}
            if (TextBox1.Text.Trim() == "")
            {
                showmessage("Please write  password");
                TextBox1.Focus();
                return;


            }
            if (TextBox1.Text.Trim() != "Welcome@12345678#")
            {
                showmessage("Please write valid  password");
                TextBox1.Focus();
                return;


            }
            if (txtAmountFrom.Text.Trim() == "")
            {
                showmessage("Amount From can`t be blank!");
                txtAmountFrom.Focus();
                return;

            }
            if (txtAmountTo.Text.Trim() == "")
            {
                showmessage("Amount To can`t be blank!");
                txtAmountTo.Focus();
                return;

            }
            if (txtCharges.Text.Trim() == "")
            {
                showmessage("Charges can`t be blank!");
                txtCharges.Focus();
                return;

            }
            if (ViewState["trantype"].ToString() == "")
            {

                SqlCommand cmdcheck2 = new SqlCommand("select * from netbankingcharges where  ( " + txtAmountFrom.Text.ToString() + " between AmountFrom and AmountTo or " + txtAmountTo.Text.ToString() + " between AmountFrom and AmountTo) and TransType='" + ddlType.SelectedItem.Text + "'");

                DataSet dscheck2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck2);


                if (dscheck2.Tables[0].Rows.Count > 0)
                {
                    showmessage("Charges for  same amount Already exists!");
          
                    return;
                }



                SqlCommand cmdin = new SqlCommand("insert into netbankingcharges(TransType,AmountFrom,AmountTo,Charges) values('"+ddlType.SelectedItem.Text+"','" + txtAmountFrom.Text.Trim() + "','" + txtAmountTo.Text.Trim() + "','" + txtCharges.Text.Trim() + "')");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);


                ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Record inserted successfully.');window.location='Charges.aspx';", true);

            }

            else
            {
                SqlCommand cmdcheck2 = new SqlCommand("select * from netbankingcharges where id not in ('" + hfid.Value.ToString() + "') and TransType='" + ddlType.SelectedItem.Text + "' and ( " + txtAmountFrom.Text.ToString() + " between AmountFrom and AmountTo or " + txtAmountTo.Text.ToString() + " between AmountFrom and AmountTo)");

                DataSet dscheck2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck2);


                if (dscheck2.Tables[0].Rows.Count > 0)
                {
                    showmessage("Charges for the  same amount Already exists!");
              
                    return;
                }

                SqlCommand cmdup = new SqlCommand("update netbankingcharges set TransType='" + ddlType.SelectedItem.Text + "' ,AmountFrom='" + txtAmountFrom.Text.Trim() + "' ,AmountTo='" + txtAmountTo.Text.Trim() + "',Charges='" + txtCharges.Text.Trim() + "' where Id='" + hfid.Value.ToString() + "'");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup);


                ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Record updated successfully.');window.location='Charges.aspx';", true);
            }



        }

        protected void btnedit_click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            string a = btn.CommandArgument;

            SqlCommand cmd = new SqlCommand("select * from netbankingcharges where id='" + a + "'");

            DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);


            if (ds.Tables[0].Rows.Count > 0)
            {
                hfid.Value = ds.Tables[0].Rows[0]["Id"].ToString();
             
                txtAmountFrom.Text = ds.Tables[0].Rows[0]["AmountFrom"].ToString();
                txtAmountTo.Text = ds.Tables[0].Rows[0]["AmountTo"].ToString();
                txtCharges.Text = ds.Tables[0].Rows[0]["Charges"].ToString();

                ddlType.Items.Clear();
                ddlType.Items.Insert(0, "RTGS");
                ddlType.Items.Insert(0, "NEFT");
                ddlType.Items.Insert(0, "IMPS");

                ddlType.Items.Remove(ds.Tables[0].Rows[0]["transtype"].ToString());

                ddlType.Items.Insert(0,ds.Tables[0].Rows[0]["transtype"].ToString());


            }
            ViewState["trantype"] = "Edit";

        }

        protected void btndelete_click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            string a = btn.CommandArgument;


            SqlCommand cmddel = new SqlCommand("delete from netbankingcharges where id='" + a + "'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmddel);

            ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Deleted successfully.');window.location='Charges.aspx';", true);

        }
    }
}