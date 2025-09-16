using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.IO;
using System.Net;
using System.Text;
using System.Configuration;
public static class clsDataElements
{
    public static string con = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

//public static string con = "Data Source=127.0.0.1;Initial Catalog=db_enine;Network Library=;Packet Size=4096;Integrated Security=no; Connect Timeout=20000;pooling='true'; Max Pool Size=20000;User ID=dbo_enine;Password=Welcome@123#;Encrypt=no";
  
    
    public static string MyCon()
    {
        return con;
    }

    public static int InsertUpdateDelete(string query)
    {
        SqlConnection conn = new SqlConnection(con);
        SqlTransaction trans = null;
        int result = 0;
        try
        {
            conn.Open();
            trans = conn.BeginTransaction();
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Transaction = trans;
            result = cmd.ExecuteNonQuery();
            trans.Commit();
        }
        catch (Exception ex)
        {
            trans.Rollback();

        }
        finally
        {
            conn.Close();
        }
        return result;
    }

    public static int InsertUpdateDelete(ArrayList arr)
    {
        SqlConnection conn = new SqlConnection(con);
        SqlTransaction trans = null;
        int result = 0;
        try
        {
            conn.Open();
            trans = conn.BeginTransaction();
            SqlCommand cmd = new SqlCommand();
            cmd = conn.CreateCommand();
            cmd.Transaction = trans;
            foreach (string query in arr)
            {
                cmd.CommandText = query;
                result += cmd.ExecuteNonQuery();
            }     
            trans.Commit();
        }
        catch (Exception ex)
        {
            trans.Rollback();
        }
        finally
        {
            conn.Close();
        }
        return result;
    }

    public static int InsertUpdateDelete_passing_sqlcmd(SqlCommand sqlcmd)
    {
        SqlConnection conn = new SqlConnection(con);
        int result = 0;
        sqlcmd.Connection = conn;
        sqlcmd.CommandTimeout = 600;
        conn.Open();
        result = sqlcmd.ExecuteNonQuery();
        conn.Close();
        return result;
    }

    public static DataSet SelectStatement_passing_sqlcmd(SqlCommand sqlcmd)
    {
        SqlConnection conn = new SqlConnection(con);
        DataSet DS = new DataSet();
        SqlDataAdapter mList;
        try
        {
            sqlcmd.Connection = conn;
            conn.Open();

            mList = new SqlDataAdapter(sqlcmd);
            mList.Fill(DS);
        }
        catch (Exception ex)
        {
            return null;
        }
        finally
        {
            if (sqlcmd != null)
            {
                sqlcmd.Dispose();
            }
            if (conn != null)
            {
                conn.Close();
                conn.Dispose();
            }
        }
        return DS;

    }

    public static void SelectStatement_passing_sqlcmd(ref SqlCommand sqlcmd, out DataSet DS)
    {

        SqlConnection conn = new SqlConnection(con);
        DS = new DataSet();
        SqlDataAdapter mList;
        try
        {
            sqlcmd.Connection = conn;
            conn.Open();

            mList = new SqlDataAdapter(sqlcmd);
            mList.Fill(DS);
        }
        catch (Exception ex)
        {
            //return null;
        }
        finally
        {
            if (sqlcmd != null)
            {
                sqlcmd.Dispose();
            }
            if (conn != null)
            {
                conn.Close();
                conn.Dispose();
            }
        }
        //return DS;

    }

    public static DataSet SelectStatement(string query)
    {
        SqlConnection conn = new SqlConnection(con);
        DataSet listDS = new DataSet();
        SqlDataAdapter mList;
        SqlCommand Cmd = new SqlCommand();

        try
        {
            conn.Open();
            Cmd = new SqlCommand(query, conn);

            mList = new SqlDataAdapter(Cmd);
            mList.Fill(listDS);
        }
        catch (Exception ex)
        {
            return null;
        }
        finally
        {
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
            if (conn != null)
            {
                conn.Close();
                conn.Dispose();
            }
        }
        return listDS;
    }

    public static string SPExecute(SqlCommand sqlcmd)
    {
        SqlConnection conn = new SqlConnection(con);
        sqlcmd.Connection = conn;
        conn.Open();
        sqlcmd.ExecuteNonQuery();

        string msg = sqlcmd.Parameters["@msg"].Value.ToString();
        return msg;
    }

    public static string GetIpAddress()
    {
        //string hostName = Dns.GetHostName(); // Retrive the Name of HOST

        ////Get the IP
        //string myIP = Dns.GetHostByName(hostName).AddressList[0].ToString();
        //return myIP;

        //2nd way
        string visitorip = string.Empty;
        if (System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null)
        {
            visitorip = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"].ToString();
        }
        else if (System.Web.HttpContext.Current.Request.UserHostAddress.Length != null)
        {
            visitorip = System.Web.HttpContext.Current.Request.UserHostAddress;
        }
        return visitorip;
    }

    public static int GenerateRandomNo()
    {
        int _min = 1000;
        int _max = 9999;
        Random _rdm = new Random();
        return _rdm.Next(_min, _max);
    }

    public static string NumberToText(int number)
    {
        if (number == 0) return "Zero";
        int[] num = new int[4];
        int first = 0;
        int u, h, t;
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        if (number < 0)
        {
            sb.Append("Minus ");
            number = -number;
        }
        string[] words0 = { "", "One ", "Two ", "Three ", "Four ", "Five ", "Six ", "Seven ", "Eight ", "Nine " };
        string[] words1 = { "Ten ", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ", "Fifteen ", "Sixteen ", "Seventeen ", "Eighteen ", "Nineteen " };
        string[] words2 = { "Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ", "Seventy ", "Eighty ", "Ninety " };
        string[] words3 = { "Thousand ", "Lakh ", "Crore " };
        num[0] = number % 1000; // units 
        num[1] = number / 1000;
        num[2] = number / 100000;
        num[1] = num[1] - 100 * num[2]; // thousands 
        num[3] = number / 10000000; // crores 
        num[2] = num[2] - 100 * num[3]; // lakhs 
        for (int i = 3; i > 0; i--)
        {
            if (num[i] != 0)
            {
                first = i;
                break;
            }
        }
        for (int i = first; i >= 0; i--)
        {
            if (num[i] == 0) continue;
            u = num[i] % 10; // ones 
            t = num[i] / 10;
            h = num[i] / 100; // hundreds 
            t = t - 10 * h; // tens 
            if (h > 0) sb.Append(words0[h] + "Hundred ");
            if (u > 0 || t > 0)
            {
                //if (h > 0 || i == 0) sb.Append("and ");
                if (t == 0)
                    sb.Append(words0[u]);
                else if (t == 1)
                    sb.Append(words1[u]);
                else
                    sb.Append(words2[t - 2] + words0[u]);
            }
            if (i != 0) sb.Append(words3[i - 1]);
        }

        // TextBox2.Text = "Rupees " + sb.ToString().TrimEnd() + " Only";
        return sb.ToString().TrimEnd();
    }

    public static string NumberText(string amount)
    {
        string AmtInWord = "";
        string TotalAmt = amount.Trim();
        string currency1 = "Rupees ";
        string _currency1 = " Paise  ";
        string[] no1 = TotalAmt.Split('.');
        if ((no1[0] != null) && (no1[1] != null))
        {
            int Number = Convert.ToInt32(no1[0]);
            int deciml = Convert.ToInt32(no1[1]);
            string _number = NumberToText(Number);
            string _deciml = NumberToText(deciml);

            AmtInWord = currency1 + _number.Trim() + " and " + _deciml.Trim() + _currency1;
        }
        return AmtInWord;
    }
    public static string Authenticate(SqlCommand sqlcmd)
    {
        SqlConnection conn = new SqlConnection(con);
        sqlcmd.Connection = conn;
        conn.Open();
        sqlcmd.ExecuteNonQuery();

        string msg = sqlcmd.Parameters["@msg"].Value.ToString();
        return msg;
    }
    public static string sendMessage(string phoneNo, string message)
    {
        string url = "http://login.bulksmsgateway.in/sendmessage.php";
        string result = "";
        string OPTINS = "FUTFIN";
        message = HttpUtility.UrlPathEncode(message);
        String strPost = "?user=" + HttpUtility.UrlPathEncode("finix2") + "&password=" + HttpUtility.UrlPathEncode("499143") + "&sender=" + HttpUtility.UrlPathEncode(OPTINS) + "&mobile=" + HttpUtility.UrlPathEncode(phoneNo) + "&type=" + HttpUtility.UrlPathEncode("3") + "&message=" + message;
        StreamWriter myWriter = null;
        HttpWebRequest objRequest = (HttpWebRequest)WebRequest.Create(url + strPost);
        objRequest.Method = "POST";
        objRequest.ContentLength = Encoding.UTF8.GetByteCount(strPost);
        objRequest.ContentType = "application/x-www-form-urlencoded";
        try
        {
            myWriter = new StreamWriter(objRequest.GetRequestStream());
            myWriter.Write(strPost);
        }
        catch (Exception e)
        {
            return e.Message;
        }
        finally
        {
            myWriter.Close();
        }
        HttpWebResponse objResponse = (HttpWebResponse)objRequest.GetResponse();
        using (StreamReader sr = new StreamReader(objResponse.GetResponseStream()))
        {
            result = sr.ReadToEnd();
        }
        return result;
    }

}