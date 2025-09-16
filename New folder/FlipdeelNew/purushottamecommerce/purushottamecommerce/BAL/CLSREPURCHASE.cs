using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Data;
using System.Data.SqlClient;
 public class CLSREPURCHASE
 {
     ClsDAL objdl = new ClsDAL();
     public DataTable loginnUser(int OperationId, string username, string password, out string Msg)
     {
         Msg = string.Empty;
         SqlParameter[] param = new SqlParameter[4];
         param[0] = new SqlParameter("@Operation", SqlDbType.Int);
         param[0].Direction = ParameterDirection.Input;
         param[0].Value = OperationId;

         param[1] = new SqlParameter("@UserID", SqlDbType.VarChar, 100);
         param[1].Direction = ParameterDirection.Input;
         param[1].Value = username;

         param[2] = new SqlParameter("@Password", SqlDbType.VarChar, 100);
         param[2].Direction = ParameterDirection.Input;
         param[2].Value = password;

         param[3] = new SqlParameter("@msg", SqlDbType.VarChar, 100);
         param[3].Direction = ParameterDirection.Output;

         DataTable dt = objdl.Return_DataTablle("Repu_login", param);
         Msg = Convert.ToString(param[3].Value);
         return dt;

     }
     public DataTable FmemberDetails(int operationID, string LoginID)
     {
         SqlParameter[] param = new SqlParameter[2];

         param[0] = new SqlParameter("@Operation", SqlDbType.Int);
         param[0].Direction = ParameterDirection.Input;
         param[0].Value = operationID;

         param[1] = new SqlParameter("@ASSID", SqlDbType.VarChar, 100);
         param[1].Direction = ParameterDirection.Input;
         param[1].Value = LoginID;

         DataTable dt = objdl.Return_DataTablle("Repu_login", param);
         return dt;
     }


     public int ChangePassword(int operationID, string LoginID, string OldPasswors, string NewPassword, out string Msg)
     {
         Msg = string.Empty;
         SqlParameter[] param = new SqlParameter[5];

         param[0] = new SqlParameter("@Operation", SqlDbType.Int);
         param[0].Direction = ParameterDirection.Input;
         param[0].Value = operationID;

         param[1] = new SqlParameter("@UserID", SqlDbType.VarChar, 100);
         param[1].Direction = ParameterDirection.Input;
         param[1].Value = LoginID;

         param[2] = new SqlParameter("@Password", SqlDbType.VarChar, 100);
         param[2].Direction = ParameterDirection.Input;
         param[2].Value = OldPasswors;

         param[3] = new SqlParameter("@NewPassword", SqlDbType.VarChar, 100);
         param[3].Direction = ParameterDirection.Input;
         param[3].Value = NewPassword;

         param[4] = new SqlParameter("@msg", SqlDbType.VarChar, 100);
         param[4].Direction = ParameterDirection.Output;
         int result = objdl.Edit_update_Delete("Repu_login", param);
         Msg = Convert.ToString(param[4].Value);
         return result;

     }
     public DataTable FetchBvvalue(int operationID , string ID)
     {
         SqlParameter[] param = new SqlParameter[2];

         param[0] = new SqlParameter("@Operation", SqlDbType.Int);
         param[0].Direction = ParameterDirection.Input;
         param[0].Value = operationID;

         param[1] = new SqlParameter("@UserID", SqlDbType.VarChar,100);
         param[1].Direction = ParameterDirection.Input;
         param[1].Value = ID;

         DataTable dt = objdl.Return_DataTablle("Repu_login", param);
         return dt;
     }

     public DataTable fetchEpinByValue(int operationID, string ID, string Bvvalue)
     {
         SqlParameter[] param = new SqlParameter[3];

         param[0] = new SqlParameter("@Operation", SqlDbType.Int);
         param[0].Direction = ParameterDirection.Input;
         param[0].Value = operationID;

         param[1] = new SqlParameter("@UserID", SqlDbType.VarChar, 100);
         param[1].Direction = ParameterDirection.Input;
         param[1].Value = ID;


         param[2] = new SqlParameter("@Bvvalue", SqlDbType.VarChar, 100);
         param[2].Direction = ParameterDirection.Input;
         param[2].Value = Bvvalue;

         DataTable dt = objdl.Return_DataTablle("Repu_login", param);
         return dt;
     }


 }
