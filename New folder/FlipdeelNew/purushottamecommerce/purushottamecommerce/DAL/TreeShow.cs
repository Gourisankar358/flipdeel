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
public class TreeShow
{
    SqlConnection con;
    SqlCommand cmd;
    SqlDataAdapter da;
    DataSet ds;
    DataTable dt;
    // SqlDataReader dr;
    string sql;

    int status;
	public TreeShow()
	{
        //con = new SqlConnection(ConfigurationSettings.AppSettings["str"]);
        string s = clsDataElements.MyCon();
        con = new SqlConnection(s);
	}
    string msg;

    public void find(string apid, out string Left, out string Right)
    {
        Left = "";
        Right = "";
        // cmd = new SqlCommand("select ASSID from tbl_RelationMaster where REFERENCE_ID=" + apid + " and SIDE='L'", con);
        con.Open();
        string sql = "select ASSID from tbl_RelationMaster where REFERENCE_ID='" + apid + "' and SIDE='L'";
        da = new SqlDataAdapter(sql, con);
        ds = new DataSet();
        da.Fill(ds, "tbl_RelationMaster");
        // con.Close();
        if (ds.Tables["tbl_RelationMaster"].Rows.Count > 0)
        {
            Left = ds.Tables["tbl_RelationMaster"].Rows[0]["ASSID"].ToString();
        }
        string sql1 = "select ASSID from tbl_RelationMaster where REFERENCE_ID='" + apid + "' and SIDE='R'";
        da = new SqlDataAdapter(sql1, con);
        ds = new DataSet();
        da.Fill(ds, "tbl_RelationMaster");
        con.Close();
        if (ds.Tables["tbl_RelationMaster"].Rows.Count > 0)
        {
            Right = ds.Tables["tbl_RelationMaster"].Rows[0]["ASSID"].ToString();
        }
        con.Close();
    }

    public DataTable fillUserDetail(string apid)
    {
        DataTable ufill = new DataTable();
        da = new SqlDataAdapter("select * from tbl_RelationMaster where ASSID='" + apid + "'", con);
        da.Fill(ufill);
        return ufill;

    }
}