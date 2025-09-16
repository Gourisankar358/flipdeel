using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;

public class clsAssociate
{
    public static void ShowAutoPoolID (HttpContext hc)
    {
        StringBuilder sb = new StringBuilder();
        string FirstID = string.Empty;
        int check = 0;
        string sql = "SELECT AutoPoolID FROM tbl_AutoPoolZeon WHERE ASSID = 'F50555'";
        DataSet ds = clsDataElements.SelectStatement(sql);
        if (ds.Tables.Count > 0)
        {
            sb.Append("<div class='box-body table-responsive'>" +
                        "<table id='example2' class='table table-bordered table-hover'>");
            FirstID = ds.Tables[0].Rows[0]["AutoPoolID"].ToString();
            int rowcount = ds.Tables[0].Rows.Count;
            for (int i = 0; i < rowcount; i++)
            {
                if (check == 0)
                {
                    sb.Append("<tr>");
                }
                if (check >= 0 && check <= 5)
                {
                    sb.Append("<td><asp:LinkButton ID='LinkButton" + (i + 1) + "' runat='server' OnClick='LinkButton_Click' Text='" + ds.Tables[0].Rows[i]["AutoPoolID"].ToString() + "'></asp:LinkButton></td>");
                    check++;
                }
                if (check == 6)
                {
                    sb.Append("</tr>");
                    check = 0;
                }
            }
            if (check != 6 && check != 0)
            {
                sb.Append("</tr>");
                check = 0;
            }
            sb.Append("</table></div>");
        }
        //Literal1.Text = sb.ToString();
        //Literal1.DataBind();
        //return FirstID;
        hc.Response.Write(sb.ToString());
    }
}