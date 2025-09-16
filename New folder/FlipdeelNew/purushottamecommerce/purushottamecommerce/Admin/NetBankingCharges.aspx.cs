using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Credimond.SuperAdmin
{
    public partial class NetBankingCharges : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminID"] == null || Session["AdminID"].ToString() == "")
            {

                Response.Redirect("../Login/Index.html");

            }

            else
            {

                if (!IsPostBack)
                {
                    ViewState["trantype"] = "";

                    SqlCommand cmd = new SqlCommand("select * from netbankingcharges order by id desc");

                    DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        rpt1.DataSource = ds.Tables[0];
                        rpt1.DataBind();


                    }
                    else
                    {
                        rpt1.DataSource = null;
                        rpt1.DataBind();

                    }

                }
            }
        }

        private void showmessage(string message)
        {
            string cleanmessage = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", "alert('" + cleanmessage + "');", true);


        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            if (ddlType.SelectedItem.Text == "Select Transfer Type")
            {
                showmessage("Please select transfer  type");
                ddlType.Focus();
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

                SqlCommand cmdcheck2 = new SqlCommand("select * from netbankingcharges where TransType='" + ddlType.SelectedItem.Text + "' and ( " + txtAmountFrom.Text.ToString() + " between AmountFrom and AmountTo or " + txtAmountTo.Text.ToString() + " between AmountFrom and AmountTo)");

                DataSet dscheck2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck2);


                if (dscheck2.Tables[0].Rows.Count > 0)
                {
                    showmessage("Charges for the Transaction Type with same amount Already exists!");
                    ddlType.Focus();
                    return;
                }



                SqlCommand cmdin = new SqlCommand("insert into netbankingcharges(TransType,AmountFrom,AmountTo,Charges) values('" + ddlType.SelectedItem.Text + "','" + txtAmountFrom.Text.Trim() + "','" + txtAmountTo.Text.Trim() + "','" + txtCharges.Text.Trim() + "')");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);


                ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Record inserted successfully.');window.location='NetBankingCharges.aspx';", true);

            }

            else
            {
                SqlCommand cmdcheck2 = new SqlCommand("select * from netbankingcharges where id not in ('" + hfid.Value.ToString() + "') and TransType='" + ddlType.SelectedItem.Text + "' and ( " + txtAmountFrom.Text.ToString() + " between AmountFrom and AmountTo or " + txtAmountTo.Text.ToString() + " between AmountFrom and AmountTo)");

                DataSet dscheck2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck2);


                if (dscheck2.Tables[0].Rows.Count > 0)
                {
                    showmessage("Charges for the Transaction Type with same amount Already exists!");
                    ddlType.Focus();
                    return;
                }

                SqlCommand cmdup = new SqlCommand("update netbankingcharges set TransType='" + ddlType.SelectedItem.Text + "' ,AmountFrom='" + txtAmountFrom.Text.Trim() + "' ,AmountTo='" + txtAmountTo.Text.Trim() + "',Charges='" + txtCharges.Text.Trim() + "' where Id='" + hfid.Value.ToString() + "'");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup);


                ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Record updated successfully.');window.location='NetBankingCharges.aspx';", true);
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
                ddlType.SelectedValue = ds.Tables[0].Rows[0]["TransType"].ToString();
                txtAmountFrom.Text = ds.Tables[0].Rows[0]["AmountFrom"].ToString();
                txtAmountTo.Text = ds.Tables[0].Rows[0]["AmountTo"].ToString();
                txtCharges.Text = ds.Tables[0].Rows[0]["Charges"].ToString();
            }
            ViewState["trantype"] = "Edit";

        }

        protected void btndelete_click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            string a = btn.CommandArgument;


            SqlCommand cmddel = new SqlCommand("delete from netbankingcharges where id='" + a + "'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmddel);

            ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Deleted successfully.');window.location='NetBankingCharges.aspx';", true);

        }
    }
}