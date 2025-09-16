using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;


    public class ClsDAL
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ToString());
        public void Doconnection()
        {
            if ((con.State == ConnectionState.Closed) || (con.State == ConnectionState.Broken))
            {
                con.Open();
            }


        }
        public void Disconnect()
        {

            if (con.State == ConnectionState.Open)
            {

                con.Close();
            }


        }

        public DataTable Return_DataTablle(string sp_name, SqlParameter[] param)
        {
            DataTable dtmain = new DataTable();
            Doconnection();
            SqlCommand cmd = new SqlCommand(sp_name, con);
            cmd.CommandType = CommandType.StoredProcedure;

            if (param.Length > 0)
            {
                for (int i = 0; i < param.Length; i++)
                {
                    cmd.Parameters.Add(param[i]);
                }

            }
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dtmain);
            Disconnect();
            return dtmain;

        }
        public Int32 Edit_update_Delete(string sp_name, SqlParameter[] param)
        {
            DataTable dtmain = new DataTable();
            Doconnection();
            SqlCommand cmd = new SqlCommand(sp_name, con);
            cmd.CommandType = CommandType.StoredProcedure;

            if (param.Length > 0)
            {
                for (int i = 0; i < param.Length; i++)
                {
                    cmd.Parameters.Add(param[i]);
                }

            }
            Int32 val = cmd.ExecuteNonQuery();
            Disconnect();
            return val;

        }

    }
