using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Web.Script.Services;
using System.Web.Services;
using System.Configuration;

using System.Collections.Generic;
namespace purushottamecommerce
{
    public partial class Video : System.Web.UI.Page
    {

        private CLSBAL balobj = new CLSBAL();

        [ScriptMethod]
        [WebMethod]
        public static List<string> GetPrCompletionList(string prefixText, int count)
        {
            List<string> strs;
            using (SqlConnection sqlConnection = new SqlConnection())
            {
                sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;
                using (SqlCommand sqlCommand = new SqlCommand())
                {
                    sqlCommand.CommandText = "(select distinct product_name from product_details where   product_name like @Search + '%') union (select sub_menu  from product_details where   sub_menu like @Search + '%') union (select menu_name  from product_details where   menu_name like @Search + '%') ";
                    sqlCommand.Parameters.AddWithValue("@Search", prefixText);
                    sqlCommand.Connection = sqlConnection;
                    sqlConnection.Open();
                    List<string> strs1 = new List<string>();
                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            strs1.Add(sqlDataReader["product_name"].ToString());
                        }
                    }
                    sqlConnection.Close();
                    strs = strs1;
                }
            }
            return strs;
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!base.IsPostBack)
            {
                //this.ltrBrand.Text = "";
                //DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select * from brandlogo_image order by id desc"));
                //if (dataSet.Tables[0].Rows.Count > 0)
                //{
                //    for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
                //    {
                //        Literal literal = this.ltrBrand;
                //        object text = literal.Text;
                //        object[] item = new object[] { text, "<div class='slide' >\t<img src='ProductImg/", dataSet.Tables[0].Rows[i]["files"], "' class='img-responsive' alt='' width='336px' height='174px' >\t</div>" };
                //        literal.Text = string.Concat(item);
                //    }
                //}
                //else
                //{
                //    this.ltrBrand.Text = "";
                //}

                this.ltrBrand.Text = "";
                DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select * from brandlogo_image order by id desc"));
                if (dataSet.Tables[0].Rows.Count <= 0)
                {
                    this.ltrBrand.Text = "";
                    return;
                }
                for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
                {
                    Literal literal = this.ltrBrand;
                    object text = literal.Text;
                    object[] item = new object[] { text, "<div class='slide' >\t<img src='ProductImg/", dataSet.Tables[0].Rows[i]["files"], "' class='img-responsive' alt='' width='336px' height='174px' >\t</div>" };
                    literal.Text = string.Concat(item);
                }

                SqlCommand cmd = new SqlCommand("Select * from video order by id desc");

                DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    //ltr.Text="";

                    //for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    //{
                    //    ltr.Text += "<a class='example-image-link' href="+ds.Tables[0].Rows[i]["files"]+" data-lightbox='example-set' data-title='Click the right half of the image to move forward.'><img class='example-image' src="+ds.Tables[0].Rows[i]["files"]+" alt='' style='margin-bottom: 20px; border: #0B7E11 2px solid;' /></a>";

                    //}

                    rpt.DataSource = ds.Tables[0];
                    rpt.DataBind();

                }
                else
                {
                    rpt.DataSource = null;
                    rpt.DataBind();

                }




            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }
    }
}