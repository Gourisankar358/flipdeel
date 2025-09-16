using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Web.Services;
using System.Web.Script.Services;
using System.Collections.Generic;

namespace purushottamecommerce.Op
{
    public partial class Left : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SqlCommand cmd = new SqlCommand("select isnull(seller,'') as seller,isnull(products,'') as products,isnull(order1,'') as order1,isnull(order2,'') as order2 from operator where opid='"+Request.Cookies["fologin"].Value.ToString()+"'");

                DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

                if (ds.Tables[0].Rows.Count > 0)
                {

                    if (ds.Tables[0].Rows[0]["seller"].ToString().ToUpper() == "YES")
                    {

                        li1.Visible = true;

                    }
                    else
                    {
                        li1.Visible = false;

                    }

                    if (ds.Tables[0].Rows[0]["products"].ToString().ToUpper() == "YES")
                    {

                        li2.Visible = true;

                    }
                    else
                    {
                        li2.Visible = false;

                    }



                    if (ds.Tables[0].Rows[0]["order1"].ToString().ToUpper() == "YES")
                    {

                        li3.Visible = true;

                    }
                    else
                    {
                        li3.Visible = false;

                    }

                    if (ds.Tables[0].Rows[0]["order2"].ToString().ToUpper() == "YES")
                    {

                        li4.Visible = true;

                    }
                    else
                    {
                        li4.Visible = false;

                    }



                }



            }

        }
    }
}