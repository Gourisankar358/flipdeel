using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
/// <summary>
/// Summary description for Class1
/// </summary>

public class TreeShow2
{
    SqlConnection con;
    SqlCommand cmd;
    SqlDataAdapter da;
    DataSet ds;
    DataTable dt;
    // SqlDataReader dr;
    string sql;

    int status;
	public TreeShow2()
	{
        string s = clsDataElements.con;
        con = new SqlConnection(s);
	}
    string msg;

    public void find(string TableName, string apid, out string Left, out string Middle, out string Right)
    {
        Left = "";
        Right = "";
        Middle = "";

        con.Open();

        string sql = "select AutoPoolID from " + TableName + " where REFERENCE_ID='" + apid + "' and SIDE='A'";
        da = new SqlDataAdapter(sql, con);
        ds = new DataSet();
        da.Fill(ds, "TableName");
        // con.Close();
        if (ds.Tables["TableName"].Rows.Count > 0)
        {
            Left = ds.Tables["TableName"].Rows[0]["AutoPoolID"].ToString();
        }


        string sql2 = "select AutoPoolID from " + TableName + " where REFERENCE_ID='" + apid + "' and SIDE='B'";
        da = new SqlDataAdapter(sql2, con);
        ds = new DataSet();
        da.Fill(ds, "TableName");
        con.Close();
        if (ds.Tables["TableName"].Rows.Count > 0)
        {
            Middle = ds.Tables["TableName"].Rows[0]["AutoPoolID"].ToString();
        }

        string sql1 = "select AutoPoolID from " + TableName + " where REFERENCE_ID='" + apid + "' and SIDE='C'";
        da = new SqlDataAdapter(sql1, con);
        ds = new DataSet();
        da.Fill(ds, "TableName");
        con.Close();
        if (ds.Tables["TableName"].Rows.Count > 0)
        {
            Right = ds.Tables["TableName"].Rows[0]["AutoPoolID"].ToString();
        }

        con.Close();
    }

    public DataTable fillUserDetail(string TableName, string apid)
    {
        DataTable ufill = new DataTable();
        da = new SqlDataAdapter("select * from " + TableName + " where AutoPoolID='" + apid + "'", con);
        da.Fill(ufill);
        return ufill;

    }
}
