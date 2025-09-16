using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Data;
using System.Data.SqlClient;
 public class CLSadminBAL
    {
        ClsDAL objdl = new ClsDAL();
        public DataTable FetchBookDetails(int operationID, string fromdate,string Todate,string ID)
        {
            SqlParameter[] param = new SqlParameter[4];

            param[0] = new SqlParameter("@operationId", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;
            param[1] = new SqlParameter("@Fromdate", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = fromdate;
            param[2] = new SqlParameter("@todate", SqlDbType.VarChar, 100);
            param[2].Direction = ParameterDirection.Input;
            param[2].Value = Todate;
            param[3] = new SqlParameter("@BookID", SqlDbType.VarChar, 100);
            param[3].Direction = ParameterDirection.Input;
            param[3].Value = ID;

            DataTable dt = objdl.Return_DataTablle("AdminReport", param);
            return dt;
        }


        public DataTable FetchParkDetails(int operationID, string fromdate, string Todate, string ID)
        {
            SqlParameter[] param = new SqlParameter[4];

            param[0] = new SqlParameter("@operationId", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;
            param[1] = new SqlParameter("@Fromdate", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = fromdate;
            param[2] = new SqlParameter("@todate", SqlDbType.VarChar, 100);
            param[2].Direction = ParameterDirection.Input;
            param[2].Value = Todate;
            param[3] = new SqlParameter("@Customerid", SqlDbType.VarChar, 100);
            param[3].Direction = ParameterDirection.Input;
            param[3].Value = ID;

            DataTable dt = objdl.Return_DataTablle("AdminReport", param);
            return dt;
        }

        public DataTable FetchParkingReport(int operationID)
        {
            SqlParameter[] param = new SqlParameter[1];

            param[0] = new SqlParameter("@operationId", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;

            DataTable dt = objdl.Return_DataTablle("AdminReport", param);
            return dt;
        }

        public DataTable FetchParkinSerach(int operationID,string CustomerID)
        {
            SqlParameter[] param = new SqlParameter[2];

            param[0] = new SqlParameter("@operationId", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;


            param[1] = new SqlParameter("@Customerid", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = CustomerID;
            DataTable dt = objdl.Return_DataTablle("AdminReport", param);
            return dt;
        }


        public DataTable FetchTourReportByStatus(int operationID, string Status)
        {
            SqlParameter[] param = new SqlParameter[2];

            param[0] = new SqlParameter("@operationId", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;


            param[1] = new SqlParameter("@Status", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = Status;
            DataTable dt = objdl.Return_DataTablle("AdminReport", param);
            return dt;
        }

        public DataTable FetchTourReport(int operationID)
        {
            SqlParameter[] param = new SqlParameter[1];

            param[0] = new SqlParameter("@operationId", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;


            DataTable dt = objdl.Return_DataTablle("AdminReport", param);
            return dt;
        }

        public DataTable FetchTourReportByDate(int operationID,string Fromdate,string Todate)
        {
            SqlParameter[] param = new SqlParameter[3];

            param[0] = new SqlParameter("@operationId", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;
            param[1] = new SqlParameter("@Fromdate", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = Fromdate;
            param[2] = new SqlParameter("@todate", SqlDbType.VarChar, 100);
            param[2].Direction = ParameterDirection.Input;
            param[2].Value = Todate;


            DataTable dt = objdl.Return_DataTablle("AdminReport", param);
            return dt;
        }

        public DataTable FetchTourReportByBookid(int operationID, string Bookid)
        {
            SqlParameter[] param = new SqlParameter[2];

            param[0] = new SqlParameter("@operationId", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;
            param[1] = new SqlParameter("@BookID", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = Bookid;
 


            DataTable dt = objdl.Return_DataTablle("AdminReport", param);
            return dt;
        }

        public DataTable FetchTranscation(int operationID)
        {
            SqlParameter[] param = new SqlParameter[1];

            param[0] = new SqlParameter("@operationId", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;


            DataTable dt = objdl.Return_DataTablle("AdminReport", param);
            return dt;
        }

        public DataTable FetchTranctionReportByDate(int operationID, string Fromdate, string Todate)
        {
            SqlParameter[] param = new SqlParameter[3];

            param[0] = new SqlParameter("@operationId", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;
            param[1] = new SqlParameter("@Fromdate", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = Fromdate;
            param[2] = new SqlParameter("@todate", SqlDbType.VarChar, 100);
            param[2].Direction = ParameterDirection.Input;
            param[2].Value = Todate;


            DataTable dt = objdl.Return_DataTablle("AdminReport", param);
            return dt;
        }

        public DataTable FetRate(int operationID)
        {
            SqlParameter[] param = new SqlParameter[1];

            param[0] = new SqlParameter("@operationId", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;



            DataTable dt = objdl.Return_DataTablle("AdminReport", param);
            return dt;
        }

        public int  InsertBook(int operationID,string name,string Custid,string Mobile, string Addhar,string Driver,string voter, string Otp,string Password, string Userid, out string Msg)
        {
            Msg = string.Empty;
            SqlParameter[] param = new SqlParameter[11];

            param[0] = new SqlParameter("@operationId", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;
            param[1] = new SqlParameter("@Name", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = name;
            param[2] = new SqlParameter("@mobile", SqlDbType.VarChar, 100);
            param[2].Direction = ParameterDirection.Input;
            param[2].Value = Mobile;
            param[3] = new SqlParameter("@Addharno", SqlDbType.VarChar, 100);
            param[3].Direction = ParameterDirection.Input;
            param[3].Value = Addhar;
            param[4] = new SqlParameter("@driver", SqlDbType.VarChar, 100);
            param[4].Direction = ParameterDirection.Input;
            param[4].Value = Driver;
            param[5] = new SqlParameter("@Voter", SqlDbType.VarChar, 100);
            param[5].Direction = ParameterDirection.Input;
            param[5].Value = voter;
            param[6] = new SqlParameter("@otp", SqlDbType.VarChar, 100);
            param[6].Direction = ParameterDirection.Input;
            param[6].Value = Otp;
            param[7] = new SqlParameter("@password", SqlDbType.VarChar, 100);
            param[7].Direction = ParameterDirection.Input;
            param[7].Value = Password;
            param[8] = new SqlParameter("@Customerid", SqlDbType.VarChar, 100);
            param[8].Direction = ParameterDirection.Input;
            param[8].Value = Custid;

            param[9] = new SqlParameter("@entryby", SqlDbType.VarChar, 100);
            param[9].Direction = ParameterDirection.Input;
            param[9].Value = Userid;
            param[10] = new SqlParameter("@Msg", SqlDbType.VarChar, 100);
            param[10].Direction = ParameterDirection.Output;
       
            int result = objdl.Edit_update_Delete("AdminReport", param);
            Msg = Convert.ToString(param[10].Value);
            return result;

        }

        public DataTable DuplicateMobile(int operationID, string Mobile)
        {
            SqlParameter[] param = new SqlParameter[2];

            param[0] = new SqlParameter("@operationId", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;
            param[1] = new SqlParameter("@mobile", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = Mobile;



            DataTable dt = objdl.Return_DataTablle("AdminReport", param);
            return dt;
        }

        public DataTable DuplicateAddhar(int operationID, string Addhar)
        {
            SqlParameter[] param = new SqlParameter[2];

            param[0] = new SqlParameter("@operationId", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;
            param[1] = new SqlParameter("@Addharno", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = Addhar;



            DataTable dt = objdl.Return_DataTablle("AdminReport", param);
            return dt;
        }
        public DataTable FetchPassword(int operationID, string Password)
        {
            SqlParameter[] param = new SqlParameter[2];

            param[0] = new SqlParameter("@operationId", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;
            param[1] = new SqlParameter("@password", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = Password;

            DataTable dt = objdl.Return_DataTablle("AdminReport", param);
            return dt;
        }
        public DataTable CreateCustomerid(int operationID)
        {
            SqlParameter[] param = new SqlParameter[1];

            param[0] = new SqlParameter("@operationId", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;


            DataTable dt = objdl.Return_DataTablle("AdminReport", param);
            return dt;
        }
        public DataTable FetchBooking(int operationID, string Loginid )
        {
            SqlParameter[] param = new SqlParameter[2];

            param[0] = new SqlParameter("@operationId", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;
            param[1] = new SqlParameter("@entryby", SqlDbType.VarChar);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = Loginid;

            DataTable dt = objdl.Return_DataTablle("AdminReport", param);
            return dt;
        }

        public DataTable FetchBookingByCustid(int operationID, string Custmerid)
        {
            SqlParameter[] param = new SqlParameter[2];

            param[0] = new SqlParameter("@operationId", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;
            param[1] = new SqlParameter("@Customerid", SqlDbType.VarChar);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = Custmerid;

            DataTable dt = objdl.Return_DataTablle("AdminReport", param);
            return dt;
        }
        public DataTable FetchArea(int operationID)
        {
            SqlParameter[] param = new SqlParameter[1];

            param[0] = new SqlParameter("@operationId", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;


            DataTable dt = objdl.Return_DataTablle("AdminReport", param);
            return dt;
        }
        public DataTable FetchParkArea(int operationID, String AreaName)
        {
            SqlParameter[] param = new SqlParameter[2];

            param[0] = new SqlParameter("@operationId", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;

            param[1] = new SqlParameter("@AreaName", SqlDbType.VarChar,100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = AreaName;
            DataTable dt = objdl.Return_DataTablle("AdminReport", param);
            return dt;
        }

        public DataTable FetchParkAreaAddress(int operationID, String AreaName)
        {
            SqlParameter[] param = new SqlParameter[2];

            param[0] = new SqlParameter("@operationId", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;

            param[1] = new SqlParameter("@ParkName", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = AreaName;
            DataTable dt = objdl.Return_DataTablle("AdminReport", param);
            return dt;
        }
        public DataTable FetchBookdetailsBymo(int operationID, String Mobile)
        {
            SqlParameter[] param = new SqlParameter[2];

            param[0] = new SqlParameter("@operationId", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;

            param[1] = new SqlParameter("@mobile", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = Mobile;
            DataTable dt = objdl.Return_DataTablle("AdminReport", param);
            return dt;
        }

        public int InsertBook(int operationID, String Mobile)
        {
            SqlParameter[] param = new SqlParameter[2];

            param[0] = new SqlParameter("@operationId", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;

            param[1] = new SqlParameter("@mobile", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = Mobile;
            int Result = objdl.Edit_update_Delete("AdminReport", param);
            return Result;
        }
    }
