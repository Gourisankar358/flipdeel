using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Data;
using System.Data.SqlClient;


    public class CLSBAL
    {
        ClsDAL objdl = new ClsDAL();
        public DataTable loginnUser(int OperationId, string username, string password, out string Msg)
        {
            Msg = string.Empty;
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@Action", SqlDbType.Int);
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

            DataTable dt = objdl.Return_DataTablle("proc_Login", param);
            Msg = Convert.ToString(param[3].Value);
            return dt;

        }
        public DataTable FmemberDetails(int operationID,string LoginID)
        {
            SqlParameter[] param = new SqlParameter[2];

            param[0] = new SqlParameter("@Action", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;

            param[1] = new SqlParameter("@ASSID", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = LoginID;

            DataTable dt = objdl.Return_DataTablle("proc_Associate", param);
            return dt;
        }
        public DataTable FetchTeam(int operationID, string LoginID)
        {
            SqlParameter[] param = new SqlParameter[2];

            param[0] = new SqlParameter("@Action", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;

            param[1] = new SqlParameter("@ASSID", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = LoginID;

            DataTable dt = objdl.Return_DataTablle("proc_Associate", param);
            return dt;
        }

        public DataTable FetchNoProduct(int operationID)
        {
            SqlParameter[] param = new SqlParameter[1];

            param[0] = new SqlParameter("@Action", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;


            DataTable dt = objdl.Return_DataTablle("proc_Associate", param);
            return dt;
        }

        public DataTable FetchFrancahise(int operationID, string ID,out string MSg)
        {
            MSg = string.Empty;
            SqlParameter[] param = new SqlParameter[3];

            param[0] = new SqlParameter("@Action", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;

            param[1] = new SqlParameter("@UserID", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = ID;

            param[2] = new SqlParameter("@msg", SqlDbType.VarChar, 100);
            param[2].Direction = ParameterDirection.Output;

            DataTable dt = objdl.Return_DataTablle("proc_Login", param);
             MSg = Convert.ToString(param[2].Value);
            return dt;
        }
        public DataTable FetchSprill(string Action, string InputID, string Loginid,out string Name)
        {
            Name = string.Empty;
            SqlParameter[] param = new SqlParameter[4];

            param[0] = new SqlParameter("@Action", SqlDbType.VarChar,100);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = Action;
            param[1] = new SqlParameter("@InputID", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = InputID;
            param[2] = new SqlParameter("@LoginID", SqlDbType.VarChar, 100);
            param[2].Direction = ParameterDirection.Input;
            param[2].Value = Loginid;
            param[3] = new SqlParameter("@Name", SqlDbType.VarChar, 100);
            param[3].Direction = ParameterDirection.Output;

          

            DataTable dt = objdl.Return_DataTablle("proc_IsChild", param);
            Name = Convert.ToString(param[3].Value);
            return dt;
        }


        public DataTable CreateID(int operationID)
        {
            SqlParameter[] param = new SqlParameter[1];

            param[0] = new SqlParameter("@Action", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;


            DataTable dt = objdl.Return_DataTablle("proc_Associate", param);
            return dt;
        }

        public DataTable CreateBill()
        {
            SqlParameter[] param = new SqlParameter[0];


            DataTable dt = objdl.Return_DataTablle("billcreate",param);
            return dt;
        }

        public DataTable FetchState(int operationID)
        {
            SqlParameter[] param = new SqlParameter[1];

            param[0] = new SqlParameter("@Action", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;


            DataTable dt = objdl.Return_DataTablle("proc_Associate", param);
            return dt;
        }



        public int AddAssociate(int Action, string ID, string Password, string Name,  string Profession, string Mobile, 
            string Email,  string logby, string Referenceid, string SpilID,string spillname,string referencename,string side,string epin,string price,string panno, out string MSg)
        {
            SqlParameter[] param = new SqlParameter[17];
            MSg = string.Empty;
            param[0] = new SqlParameter("@Action", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = Action;

            param[1] = new SqlParameter("@ASSID", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = ID;

            param[2] = new SqlParameter("@PASSWORD", SqlDbType.VarChar, 100);
            param[2].Direction = ParameterDirection.Input;
            param[2].Value = Password;

            param[3] = new SqlParameter("@NAME", SqlDbType.VarChar, 100);
            param[3].Direction = ParameterDirection.Input;
            param[3].Value = Name;

         


            param[4] = new SqlParameter("@PROFESSION", SqlDbType.VarChar, 100);
            param[4].Direction = ParameterDirection.Input;
            param[4].Value = Profession;

            param[5] = new SqlParameter("@MOBILE_NO", SqlDbType.VarChar, 100);
            param[5].Direction = ParameterDirection.Input;
            param[5].Value = Mobile;

         

   

            param[6] = new SqlParameter("@EMAIL_ID", SqlDbType.VarChar, 100);
            param[6].Direction = ParameterDirection.Input;
            param[6].Value = Email;

    
            param[7] = new SqlParameter("@LogBy", SqlDbType.VarChar, 100);
            param[7].Direction = ParameterDirection.Input;
            param[7].Value = logby;

            param[8] = new SqlParameter("@REFERENCE_ID", SqlDbType.VarChar, 100);
            param[8].Direction = ParameterDirection.Input;
            param[8].Value = Referenceid;

            param[9] = new SqlParameter("@SPRIL_ID", SqlDbType.VarChar, 100);
            param[9].Direction = ParameterDirection.Input;
            param[9].Value = SpilID;

            param[10] = new SqlParameter("@SPRIL_Name", SqlDbType.VarChar, 100);
            param[10].Direction = ParameterDirection.Input;
            param[10].Value = spillname;


            param[11] = new SqlParameter("@REFERENCE_NAME", SqlDbType.VarChar, 100);
            param[11].Direction = ParameterDirection.Input;
            param[11].Value = referencename;


            param[12] = new SqlParameter("@side", SqlDbType.VarChar, 100);
            param[12].Direction = ParameterDirection.Input;
            param[12].Value = side;


            param[13] = new SqlParameter("@EPIN", SqlDbType.VarChar, 100);
            param[13].Direction = ParameterDirection.Input;
            param[13].Value = epin;



            param[14] = new SqlParameter("@joiningprice", SqlDbType.VarChar, 100);
            param[14].Direction = ParameterDirection.Input;
            param[14].Value = price;



            param[15] = new SqlParameter("@PAN_NO", SqlDbType.VarChar, 100);
            param[15].Direction = ParameterDirection.Input;
            param[15].Value = panno;



            param[16] = new SqlParameter("@msg", SqlDbType.VarChar, 100);
            param[16].Direction = ParameterDirection.Output;


            int result = objdl.Edit_update_Delete("proc_Associate", param);
            MSg = Convert.ToString(param[16].Value);
            return result;
        
        }











        public int AddShop(int Action, string ID, string Password, string Name, string Profession, string Mobile,
            string Email, string logby, string Referenceid, string SpilID, string spillname, string referencename, string side, string epin, string price, string panno, out string MSg)
        {
            SqlParameter[] param = new SqlParameter[17];
            MSg = string.Empty;
            param[0] = new SqlParameter("@Action", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = Action;

            param[1] = new SqlParameter("@ASSID", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = ID;

            param[2] = new SqlParameter("@PASSWORD", SqlDbType.VarChar, 100);
            param[2].Direction = ParameterDirection.Input;
            param[2].Value = Password;

            param[3] = new SqlParameter("@NAME", SqlDbType.VarChar, 100);
            param[3].Direction = ParameterDirection.Input;
            param[3].Value = Name;




            param[4] = new SqlParameter("@PROFESSION", SqlDbType.VarChar, 100);
            param[4].Direction = ParameterDirection.Input;
            param[4].Value = Profession;

            param[5] = new SqlParameter("@MOBILE_NO", SqlDbType.VarChar, 100);
            param[5].Direction = ParameterDirection.Input;
            param[5].Value = Mobile;





            param[6] = new SqlParameter("@EMAIL_ID", SqlDbType.VarChar, 100);
            param[6].Direction = ParameterDirection.Input;
            param[6].Value = Email;


            param[7] = new SqlParameter("@LogBy", SqlDbType.VarChar, 100);
            param[7].Direction = ParameterDirection.Input;
            param[7].Value = logby;

            param[8] = new SqlParameter("@REFERENCE_ID", SqlDbType.VarChar, 100);
            param[8].Direction = ParameterDirection.Input;
            param[8].Value = Referenceid;

            param[9] = new SqlParameter("@SPRIL_ID", SqlDbType.VarChar, 100);
            param[9].Direction = ParameterDirection.Input;
            param[9].Value = SpilID;

            param[10] = new SqlParameter("@SPRIL_Name", SqlDbType.VarChar, 100);
            param[10].Direction = ParameterDirection.Input;
            param[10].Value = spillname;


            param[11] = new SqlParameter("@REFERENCE_NAME", SqlDbType.VarChar, 100);
            param[11].Direction = ParameterDirection.Input;
            param[11].Value = referencename;


            param[12] = new SqlParameter("@side", SqlDbType.VarChar, 100);
            param[12].Direction = ParameterDirection.Input;
            param[12].Value = side;


            param[13] = new SqlParameter("@EPIN", SqlDbType.VarChar, 100);
            param[13].Direction = ParameterDirection.Input;
            param[13].Value = epin;



            param[14] = new SqlParameter("@joiningprice", SqlDbType.VarChar, 100);
            param[14].Direction = ParameterDirection.Input;
            param[14].Value = price;



            param[15] = new SqlParameter("@PAN_NO", SqlDbType.VarChar, 100);
            param[15].Direction = ParameterDirection.Input;
            param[15].Value = panno;



            param[16] = new SqlParameter("@msg", SqlDbType.VarChar, 100);
            param[16].Direction = ParameterDirection.Output;


            int result = objdl.Edit_update_Delete("proc_Associate", param);
            MSg = Convert.ToString(param[16].Value);
            return result;

        }













        public DataTable FmemberPersonalDetails(int operationID, string LoginID)
        {
            SqlParameter[] param = new SqlParameter[2];

            param[0] = new SqlParameter("@Action", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;

            param[1] = new SqlParameter("@ASSID", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = LoginID;

            DataTable dt = objdl.Return_DataTablle("proc_Associate", param);
            return dt;
        }

        public int ChangePassword(int operationID, string LoginID, string OldPasswors, string NewPassword, out string Msg)
        {
            Msg = string.Empty;
            SqlParameter[] param = new SqlParameter[5];

            param[0] = new SqlParameter("@Action", SqlDbType.Int);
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
            int result = objdl.Edit_update_Delete("proc_Login", param);
            Msg = Convert.ToString(param[4].Value);
            return result;
    
        }

        public int AddProduct(string operationID, string Name, string price, string photo, string ProductDetails, string Createdby,  int bv)
        {
      
            SqlParameter[] param = new SqlParameter[7];

            param[0] = new SqlParameter("@Action", SqlDbType.VarChar,100);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;

     


            param[1] = new SqlParameter("@Product_Name", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = Name;

            param[2] = new SqlParameter("@Product_Price", SqlDbType.VarChar, 100);
            param[2].Direction = ParameterDirection.Input;
            param[2].Value = price;

            param[3] = new SqlParameter("@Product_Image", SqlDbType.VarChar, 100);
            param[3].Direction = ParameterDirection.Input;
            param[3].Value = photo;
            param[4] = new SqlParameter("@productDescroption", SqlDbType.VarChar, 200);
            param[4].Direction = ParameterDirection.Input;
            param[4].Value = ProductDetails;
            param[5] = new SqlParameter("@LogId", SqlDbType.VarChar, 100);
            param[5].Direction = ParameterDirection.Input;
            param[5].Value = Createdby;

            param[6] = new SqlParameter("@bvvalue", SqlDbType.BigInt);
            param[6].Direction = ParameterDirection.Input;
            param[6].Value = bv;





            int result = objdl.Edit_update_Delete("SP_Product", param);
      
            return result;

        }
        public DataTable FetchAllproduct(string operationID)
        {
            SqlParameter[] param = new SqlParameter[1];

            param[0] = new SqlParameter("@Action", SqlDbType.VarChar,100);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;



            DataTable dt = objdl.Return_DataTablle("SP_Product", param);
            return dt;
        }

        public DataTable FetchallAssociateDetails(int operationID, string Assid, String Fromdate, string todate, out int count)
        {
            count =0;
            SqlParameter[] param = new SqlParameter[5];

            param[0] = new SqlParameter("@Action", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;
            param[1] = new SqlParameter("@fromdate", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = Fromdate;
            param[2] = new SqlParameter("@todate", SqlDbType.VarChar, 100);
            param[2].Direction = ParameterDirection.Input;
            param[2].Value = todate;
            param[3] = new SqlParameter("@ASSID", SqlDbType.VarChar, 100);
            param[3].Direction = ParameterDirection.Input;
            param[3].Value = Assid;

            param[4] = new SqlParameter("@count", SqlDbType.Int);
            param[4].Direction = ParameterDirection.Output;
      

            DataTable dt = objdl.Return_DataTablle("proc_Associate", param);
            count = Convert.ToInt32(param[4].Value);
            return dt;
        }

        public int ComissionCalculate(int operationID, string ASSID, string Epin, out string Msg)
        {
            Msg = string.Empty;
            SqlParameter[] param = new SqlParameter[4];

            param[0] = new SqlParameter("@Action", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;

            param[1] = new SqlParameter("@EPIN", SqlDbType.VarChar,100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = Epin;
            param[2] = new SqlParameter("@ASSID", SqlDbType.VarChar, 100);
            param[2].Direction = ParameterDirection.Input;
            param[2].Value = ASSID;
            param[3] = new SqlParameter("@msg", SqlDbType.VarChar, 100);
            param[3].Direction = ParameterDirection.Output;
            int result = objdl.Edit_update_Delete("SP_Comission", param);
            Msg = Convert.ToString(param[3].Value);
            return result;

        }
        public DataTable FetchProductNameAndID(int operationID )
        {
    
            SqlParameter[] param = new SqlParameter[1];

            param[0] = new SqlParameter("@OperationID", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;

            DataTable dt = new DataTable();

             dt = objdl.Return_DataTablle("Sp_Repurchase", param);
             return dt;
    
     

        }
        public DataTable FetchProductDetails(int operationID, string Productid)
        {
      
            SqlParameter[] param = new SqlParameter[2];

            param[0] = new SqlParameter("@OperationID", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;

            param[1] = new SqlParameter("@ProductID", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = Productid;
            DataTable dt = new DataTable();

            dt = objdl.Return_DataTablle("Sp_Repurchase", param);
            return dt;

        }
        public DataTable FetchDistributor(int operationID, string DostributorId)
        {

            SqlParameter[] param = new SqlParameter[2];

            param[0] = new SqlParameter("@OperationID", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;

            param[1] = new SqlParameter("@ASSID", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = DostributorId;
            DataTable dt = new DataTable();

            dt = objdl.Return_DataTablle("Sp_Repurchase", param);
            return dt;

        }

        public int InsertRepurchase(string assid,string assname,string productname,decimal bv,decimal qty,decimal totalbv,string billno,string type,decimal amount,DateTime date)
        {

            SqlParameter[] param = new SqlParameter[10];

            param[0] = new SqlParameter("@assid", SqlDbType.VarChar);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = assid;

            param[1] = new SqlParameter("@assname", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = assname;

            param[2] = new SqlParameter("@productname", SqlDbType.VarChar);
            param[2].Direction = ParameterDirection.Input;
            param[2].Value = productname;


            param[3] = new SqlParameter("@bv", SqlDbType.Decimal);
            param[3].Direction = ParameterDirection.Input;
            param[3].Value = bv;

            param[4] = new SqlParameter("@qty", SqlDbType.Decimal, 100);
            param[4].Direction = ParameterDirection.Input;
            param[4].Value = qty;

            param[5] = new SqlParameter("@totalbv", SqlDbType.Decimal);
            param[5].Direction = ParameterDirection.Input;
            param[5].Value = totalbv;

            param[6] = new SqlParameter("@billno", SqlDbType.VarChar);
            param[6].Direction = ParameterDirection.Input;
            param[6].Value = billno;

            param[7] = new SqlParameter("@type", SqlDbType.VarChar, 100);
            param[7].Direction = ParameterDirection.Input;
            param[7].Value = type;

            param[8] = new SqlParameter("@amount", SqlDbType.Decimal);
            param[8].Direction = ParameterDirection.Input;
            param[8].Value = amount;


            param[9] = new SqlParameter("@date", SqlDbType.DateTime);
            param[9].Direction = ParameterDirection.Input;
            param[9].Value = date;


            int Result = objdl.Edit_update_Delete("saleentry", param);
            return Result;

        }









        public int InsertRepurchaseSummary(string assid, string assname, decimal totalbv, decimal amount, decimal amount2, string billno, string type, DateTime date)
        {

            SqlParameter[] param = new SqlParameter[8];

            param[0] = new SqlParameter("@assid", SqlDbType.VarChar);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = assid;

            param[1] = new SqlParameter("@assname", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = assname;

            param[2] = new SqlParameter("@totalbv", SqlDbType.Decimal);
            param[2].Direction = ParameterDirection.Input;
            param[2].Value = totalbv;


            param[3] = new SqlParameter("@amount", SqlDbType.Decimal);
            param[3].Direction = ParameterDirection.Input;
            param[3].Value = amount;

            param[4] = new SqlParameter("@payamount", SqlDbType.Decimal);
            param[4].Direction = ParameterDirection.Input;
            param[4].Value = amount2;

            param[5] = new SqlParameter("@billno", SqlDbType.VarChar, 100);
            param[5].Direction = ParameterDirection.Input;
            param[5].Value = billno;

            param[6] = new SqlParameter("@type", SqlDbType.VarChar);
            param[6].Direction = ParameterDirection.Input;
            param[6].Value = type;

            param[7] = new SqlParameter("@date", SqlDbType.DateTime);
            param[7].Direction = ParameterDirection.Input;
            param[7].Value = date;

            int Result = objdl.Edit_update_Delete("salesummaryentry", param);
            return Result;

        }



        public int bpupdate(string assid,  decimal bv,  DateTime date)
        {



            SqlParameter[] param = new SqlParameter[3];

            param[0] = new SqlParameter("@assid", SqlDbType.VarChar);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = assid;

            param[1] = new SqlParameter("@bp", SqlDbType.Decimal, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = bv;

            param[2] = new SqlParameter("@date", SqlDbType.DateTime);
            param[2].Direction = ParameterDirection.Input;
            param[2].Value = date;


          

            int Result = objdl.Edit_update_Delete("bpupdate", param);
            return Result;



        }







        public int bpupdate4(string assid, decimal bv, DateTime date)
        {



            SqlParameter[] param = new SqlParameter[3];

            param[0] = new SqlParameter("@assid", SqlDbType.VarChar);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = assid;

            param[1] = new SqlParameter("@bp", SqlDbType.Decimal, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = bv;

            param[2] = new SqlParameter("@date", SqlDbType.DateTime);
            param[2].Direction = ParameterDirection.Input;
            param[2].Value = date;




            int Result = objdl.Edit_update_Delete("bpupdate4", param);
            return Result;



        }






        public int bpupdate2(string assid, decimal bv, DateTime date)
        {



            SqlParameter[] param = new SqlParameter[3];

            param[0] = new SqlParameter("@assid", SqlDbType.VarChar);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = assid;

            param[1] = new SqlParameter("@bp", SqlDbType.Decimal, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = bv;

            param[2] = new SqlParameter("@date", SqlDbType.DateTime);
            param[2].Direction = ParameterDirection.Input;
            param[2].Value = date;




            int Result = objdl.Edit_update_Delete("bprepurchaseupdate", param);
            return Result;



        }









        public DataTable FetchRepurchase(int operationID)
        {

            SqlParameter[] param = new SqlParameter[1];

            param[0] = new SqlParameter("@OperationID", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;


            DataTable dt = new DataTable();

            dt = objdl.Return_DataTablle("Sp_Repurchase", param);
            return dt;

        }
        public int RepuchaseComission(int operationID,out string MSG)
        {

            SqlParameter[] param = new SqlParameter[2];

            param[0] = new SqlParameter("@OperationID", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;

            param[1] = new SqlParameter("@Msg", SqlDbType.VarChar,100);
            param[1].Direction = ParameterDirection.Output;
        
            int result = objdl.Edit_update_Delete("Sp_Repurchase", param);
            MSG = Convert.ToString(param[1].Value);
            return result;

        }
        public DataTable FetchRecomission(int operationID) 
        {

            SqlParameter[] param = new SqlParameter[1];

            param[0] = new SqlParameter("@OperationID", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;
            DataTable dt = new  DataTable();


            dt = objdl.Return_DataTablle("Sp_Repurchase", param);

            return dt;

        }
        public DataTable fetchLastComissionDate(int operationID)
        {

            SqlParameter[] param = new SqlParameter[1];

            param[0] = new SqlParameter("@OperationID", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;
            DataTable dt = new DataTable();


            dt = objdl.Return_DataTablle("Sp_Repurchase", param);

            return dt;

        }

        public int UpdateRutchase(int operationID)
        {

            SqlParameter[] param = new SqlParameter[1];

            param[0] = new SqlParameter("@OperationID", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = operationID;
            DataTable dt = new DataTable();

            int result = objdl.Edit_update_Delete("Sp_Repurchase", param);
           return result;

        }

       public int AddReAssociate(int Action, string ID, string Password, string Name, string fatherName, string DOB, string Address, string Distric, string State, string Poncode, string sex, string Bllod, string Profession, string Mobile,
    string panno, string Email, string Addharno, string AccontHolderName, string acno, string bankName, string accounttype, string Ofsccode, string branchname, string Nominee, string Relation, string photo, string logby, string Referenceid,string Epin,  out string MSg)
        {
            SqlParameter[] param = new SqlParameter[30];
            MSg = string.Empty;
            param[0] = new SqlParameter("@Action", SqlDbType.Int);
            param[0].Direction = ParameterDirection.Input;
            param[0].Value = Action;

            param[1] = new SqlParameter("@ASSID", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Input;
            param[1].Value = ID;

            param[2] = new SqlParameter("@PASSWORD", SqlDbType.VarChar, 100);
            param[2].Direction = ParameterDirection.Input;
            param[2].Value = Password;

            param[3] = new SqlParameter("@NAME", SqlDbType.VarChar, 100);
            param[3].Direction = ParameterDirection.Input;
            param[3].Value = Name;

            param[4] = new SqlParameter("@FATHER", SqlDbType.VarChar, 100);
            param[4].Direction = ParameterDirection.Input;
            param[4].Value = fatherName;

            param[5] = new SqlParameter("@DOB", SqlDbType.VarChar, 100);
            param[5].Direction = ParameterDirection.Input;
            param[5].Value = DOB;


            param[6] = new SqlParameter("@ADDRESS", SqlDbType.VarChar, 100);
            param[6].Direction = ParameterDirection.Input;
            param[6].Value = Address;


            param[7] = new SqlParameter("@DIST", SqlDbType.VarChar, 100);
            param[7].Direction = ParameterDirection.Input;
            param[7].Value = Distric;

            param[8] = new SqlParameter("@STATE", SqlDbType.VarChar, 100);
            param[8].Direction = ParameterDirection.Input;
            param[8].Value = State;

            param[9] = new SqlParameter("@PIN", SqlDbType.VarChar, 100);
            param[9].Direction = ParameterDirection.Input;
            param[9].Value = Poncode;

            param[10] = new SqlParameter("@SEX", SqlDbType.VarChar, 100);
            param[10].Direction = ParameterDirection.Input;
            param[10].Value = sex;
            param[11] = new SqlParameter("@BLOODGROUP", SqlDbType.VarChar, 100);
            param[11].Direction = ParameterDirection.Input;
            param[11].Value = Bllod;
            param[12] = new SqlParameter("@PROFESSION", SqlDbType.VarChar, 100);
            param[12].Direction = ParameterDirection.Input;
            param[12].Value = Profession;

            param[13] = new SqlParameter("@MOBILE_NO", SqlDbType.VarChar, 100);
            param[13].Direction = ParameterDirection.Input;
            param[13].Value = Mobile;

            param[14] = new SqlParameter("@PAN_NO", SqlDbType.VarChar, 100);
            param[14].Direction = ParameterDirection.Input;
            param[14].Value = panno;

            //param[15] = new SqlParameter("@SPRIL_ID", SqlDbType.VarChar, 100);
            //param[15].Direction = ParameterDirection.Input;
            //param[15].Value = SpilID;

            param[15] = new SqlParameter("@EMAIL_ID", SqlDbType.VarChar, 100);
            param[15].Direction = ParameterDirection.Input;
            param[15].Value = Email;

            param[16] = new SqlParameter("@AADHAR_NO", SqlDbType.VarChar, 100);
            param[16].Direction = ParameterDirection.Input;
            param[16].Value = Addharno;

            param[17] = new SqlParameter("@AC_HOLDER_NAME", SqlDbType.VarChar, 100);
            param[17].Direction = ParameterDirection.Input;
            param[17].Value = AccontHolderName;

            param[18] = new SqlParameter("@ACCOUNT_NO", SqlDbType.VarChar, 100);
            param[18].Direction = ParameterDirection.Input;
            param[18].Value = acno;
            param[19] = new SqlParameter("@BANK_NAME", SqlDbType.VarChar, 100);
            param[19].Direction = ParameterDirection.Input;
            param[19].Value = bankName;

            param[20] = new SqlParameter("@AC_TYPE", SqlDbType.VarChar, 100);
            param[20].Direction = ParameterDirection.Input;
            param[20].Value = accounttype;

            param[21] = new SqlParameter("@IFCS_CODE", SqlDbType.VarChar, 100);
            param[21].Direction = ParameterDirection.Input;
            param[21].Value = Ofsccode;

            param[22] = new SqlParameter("@AC_BRANCH_NAME", SqlDbType.VarChar, 100);
            param[22].Direction = ParameterDirection.Input;
            param[22].Value = branchname;

            param[23] = new SqlParameter("@NOMINEE_NAME", SqlDbType.VarChar, 100);
            param[23].Direction = ParameterDirection.Input;
            param[23].Value = Nominee;

            param[24] = new SqlParameter("@NOMINEE_RELATION", SqlDbType.VarChar, 100);
            param[24].Direction = ParameterDirection.Input;
            param[24].Value = Relation;

            param[25] = new SqlParameter("@MEMBER_PHOTO", SqlDbType.VarChar, 100);
            param[25].Direction = ParameterDirection.Input;
            param[25].Value = photo;
            param[26] = new SqlParameter("@LogBy", SqlDbType.VarChar, 100);
            param[26].Direction = ParameterDirection.Input;
            param[26].Value = logby;

            param[27] = new SqlParameter("@REFERENCE_ID", SqlDbType.VarChar, 100);
            param[27].Direction = ParameterDirection.Input;
            param[27].Value = Referenceid;

            param[28] = new SqlParameter("@msg", SqlDbType.VarChar, 100);
            param[28].Direction = ParameterDirection.Output;

            param[29] = new SqlParameter("@EPIN", SqlDbType.VarChar, 100);
            param[29].Direction = ParameterDirection.Input;
            param[29].Value = Epin;

            int result = objdl.Edit_update_Delete("proc_ReAssociate", param);
            MSg = Convert.ToString(param[28].Value);
            return result;

        }
       public DataTable FetchRepurchaseByid(int operationID,string ID)
       {

           SqlParameter[] param = new SqlParameter[2];

           param[0] = new SqlParameter("@OperationID", SqlDbType.Int);
           param[0].Direction = ParameterDirection.Input;
           param[0].Value = operationID;

           param[1] = new SqlParameter("@ASSID", SqlDbType.VarChar,100);
           param[1].Direction = ParameterDirection.Input;
           param[1].Value = ID;



           DataTable dt = new DataTable();

           dt = objdl.Return_DataTablle("Sp_Repurchase", param);
           return dt;

       }
       public int InsertGalleryPhoto(int operationID, string Image,string Thumbnail,string Title,  string EntryBy,string Category)
       {

           SqlParameter[] param = new SqlParameter[6];

           param[0] = new SqlParameter("@OperationID", SqlDbType.Int);
           param[0].Direction = ParameterDirection.Input;
           param[0].Value = operationID;

           param[1] = new SqlParameter("@Image", SqlDbType.VarChar, 100);
           param[1].Direction = ParameterDirection.Input;
           param[1].Value = Image;

           param[2] = new SqlParameter("@Entryby", SqlDbType.Decimal);
           param[2].Direction = ParameterDirection.Input;
           param[2].Value = EntryBy;

           param[3] = new SqlParameter("@Image1", SqlDbType.VarChar, 100);
           param[3].Direction = ParameterDirection.Input;
           param[3].Value = Thumbnail;

           param[4] = new SqlParameter("@Title", SqlDbType.VarChar, 100);
           param[4].Direction = ParameterDirection.Input;
           param[4].Value = Title;

 

           param[5] = new SqlParameter("@Category", SqlDbType.VarChar, 100);
           param[5].Direction = ParameterDirection.Input;
           param[5].Value = Category;




           int Result = objdl.Edit_update_Delete("Gallery", param);
           return Result;

       }
       public DataTable FetchGalleryImage(int operationID)
       {

           SqlParameter[] param = new SqlParameter[1];

           param[0] = new SqlParameter("@OperationID", SqlDbType.Int);
           param[0].Direction = ParameterDirection.Input;
           param[0].Value = operationID;
             DataTable dt = new DataTable();

             dt = objdl.Return_DataTablle("Gallery", param);
           return dt;

       }
       public DataTable FetchGalleryimageByid(int operationID,int ID)
       {

           SqlParameter[] param = new SqlParameter[2];

           param[0] = new SqlParameter("@OperationID", SqlDbType.Int);
           param[0].Direction = ParameterDirection.Input;
           param[0].Value = operationID;

           param[1] = new SqlParameter("@imageID", SqlDbType.Int);
           param[1].Direction = ParameterDirection.Input;
           param[1].Value = ID;
           DataTable dt = new DataTable();

           dt = objdl.Return_DataTablle("Gallery", param);
           return dt;

       }

       public int DeleteGalleryimage(int operationID, int ID)
       {

           SqlParameter[] param = new SqlParameter[2];

           param[0] = new SqlParameter("@OperationID", SqlDbType.Int);
           param[0].Direction = ParameterDirection.Input;
           param[0].Value = operationID;

           param[1] = new SqlParameter("@imageID", SqlDbType.Int);
           param[1].Direction = ParameterDirection.Input;
           param[1].Value = ID;

           int Result = objdl.Edit_update_Delete("Gallery", param);
           return Result;

       }
       public int UpdateGalleryImage2(int operationID, string Title, int ID, string category)
       {

           SqlParameter[] param = new SqlParameter[4];

           param[0] = new SqlParameter("@OperationID", SqlDbType.Int);
           param[0].Direction = ParameterDirection.Input;
           param[0].Value = operationID;

           param[1] = new SqlParameter("@imageID", SqlDbType.Int);
           param[1].Direction = ParameterDirection.Input;
           param[1].Value = ID;


           param[2] = new SqlParameter("@Title", SqlDbType.VarChar, 200);
           param[2].Direction = ParameterDirection.Input;
           param[2].Value = Title;



           param[3] = new SqlParameter("@Category", SqlDbType.VarChar, 200);
           param[3].Direction = ParameterDirection.Input;
           param[3].Value = category;





           int Result = objdl.Edit_update_Delete("Gallery", param);
           return Result;

       }

       public int UpdateGalleryImage(int operationID,string image, string Thimbnail,string Title,  int ID,string category)
       {

           SqlParameter[] param = new SqlParameter[6];

           param[0] = new SqlParameter("@OperationID", SqlDbType.Int);
           param[0].Direction = ParameterDirection.Input;
           param[0].Value = operationID;

           param[1] = new SqlParameter("@imageID", SqlDbType.Int);
           param[1].Direction = ParameterDirection.Input;
           param[1].Value = ID;

           param[2] = new SqlParameter("@Image", SqlDbType.VarChar, 200);
           param[2].Direction = ParameterDirection.Input;
           param[2].Value = image;

           param[3] = new SqlParameter("@Image1", SqlDbType.VarChar, 200);
           param[3].Direction = ParameterDirection.Input;
           param[3].Value = Thimbnail;

           param[4] = new SqlParameter("@Title", SqlDbType.VarChar, 200);
           param[4].Direction = ParameterDirection.Input;
           param[4].Value = Title;



           param[5] = new SqlParameter("@Category", SqlDbType.VarChar, 200);
           param[5].Direction = ParameterDirection.Input;
           param[5].Value = category;





           int Result = objdl.Edit_update_Delete("Gallery", param);
           return Result;

       }

       public DataTable FetchAsoociateByParentId(int operationID, string ID)
       {

           SqlParameter[] param = new SqlParameter[2];

           param[0] = new SqlParameter("@Action", SqlDbType.Int);
           param[0].Direction = ParameterDirection.Input;
           param[0].Value = operationID;

           param[1] = new SqlParameter("@ASSID", SqlDbType.VarChar,200);
           param[1].Direction = ParameterDirection.Input;
           param[1].Value = ID;

           DataTable Result = objdl.Return_DataTablle("proc_Associate", param);

           return Result;
       }



       public DataTable FetchReAllproduct(int OperationId)
       {
           SqlParameter[] param = new SqlParameter[1];
           param[0] = new SqlParameter("@Operation", SqlDbType.Int);
           param[0].Direction = ParameterDirection.Input;
           param[0].Value = OperationId;
           DataTable dt = objdl.Return_DataTablle("SP_Product", param);

           return dt;

       }

       public int AddReProduct(int OperationId, string Name, string price, string photo, string ProductDetails, string Createdby, decimal Profit, decimal refmoney, string price2, decimal profit2)
       {

           SqlParameter[] param = new SqlParameter[10];
           param[0] = new SqlParameter("@Operation", SqlDbType.Int);
           param[0].Direction = ParameterDirection.Input;
           param[0].Value = OperationId;

           param[1] = new SqlParameter("@Product_Name", SqlDbType.VarChar, 100);
           param[1].Direction = ParameterDirection.Input;
           param[1].Value = Name;
           param[2] = new SqlParameter("@Product_Price", SqlDbType.VarChar, 100);
           param[2].Direction = ParameterDirection.Input;
           param[2].Value = price;

           param[3] = new SqlParameter("@Product_Image", SqlDbType.VarChar, 100);
           param[3].Direction = ParameterDirection.Input;
           param[3].Value = photo;

           param[4] = new SqlParameter("@Product_Details", SqlDbType.VarChar, 100);
           param[4].Direction = ParameterDirection.Input;
           param[4].Value = ProductDetails;

           param[5] = new SqlParameter("@Created_By", SqlDbType.VarChar, 100);
           param[5].Direction = ParameterDirection.Input;
           param[5].Value = Createdby;
           param[6] = new SqlParameter("@profitvalue", SqlDbType.Decimal);
           param[6].Direction = ParameterDirection.Input;
           param[6].Value = Profit;


           param[7] = new SqlParameter("@price2", SqlDbType.VarChar, 100);
           param[7].Direction = ParameterDirection.Input;
           param[7].Value = price2;



           param[8] = new SqlParameter("@profit2", SqlDbType.Decimal);
           param[8].Direction = ParameterDirection.Input;
           param[8].Value = profit2;




           param[9] = new SqlParameter("@refmoney", SqlDbType.Decimal);
           param[9].Direction = ParameterDirection.Input;
           param[9].Value = refmoney;








           int result = objdl.Edit_update_Delete("SP_Product", param);



           return result;

       }

       public DataTable ReProductDeatilsByID(int OperationId, string Pcode)
       {
           SqlParameter[] param = new SqlParameter[2];
           param[0] = new SqlParameter("@Operation", SqlDbType.Int);
           param[0].Direction = ParameterDirection.Input;
           param[0].Value = OperationId;

           param[1] = new SqlParameter("@Product_Code", SqlDbType.VarChar, 100);
           param[1].Direction = ParameterDirection.Input;
           param[1].Value = Pcode;
           DataTable dt = objdl.Return_DataTablle("SP_Product", param);

           return dt;

       }
       public int DeleteReproduct(int OperationId, string Productcode)
       {

           SqlParameter[] param = new SqlParameter[2];
           param[0] = new SqlParameter("@Operation", SqlDbType.Int);
           param[0].Direction = ParameterDirection.Input;
           param[0].Value = OperationId;

           param[1] = new SqlParameter("@Product_Code", SqlDbType.VarChar, 100);
           param[1].Direction = ParameterDirection.Input;
           param[1].Value = Productcode;



           int result = objdl.Edit_update_Delete("SP_Product", param);



           return result;

       }
       public DataTable FetchAllReproductByName(int OperationId, string Pname)
       {
           SqlParameter[] param = new SqlParameter[2];
           param[0] = new SqlParameter("@Operation", SqlDbType.Int);
           param[0].Direction = ParameterDirection.Input;
           param[0].Value = OperationId;

           param[1] = new SqlParameter("@Product_Name", SqlDbType.VarChar, 100);
           param[1].Direction = ParameterDirection.Input;
           param[1].Value = Pname;
           DataTable dt = objdl.Return_DataTablle("SP_Product", param);

           return dt;

       }
       public int UpdateReProductWithImage(int OperationId, string Name, string price, string photo, string ProductDetails, string ID, decimal Profit, decimal refmoney, string price2, decimal profit2)
       {

           SqlParameter[] param = new SqlParameter[10];
           param[0] = new SqlParameter("@Operation", SqlDbType.Int);
           param[0].Direction = ParameterDirection.Input;
           param[0].Value = OperationId;

           param[1] = new SqlParameter("@Product_Name", SqlDbType.VarChar, 100);
           param[1].Direction = ParameterDirection.Input;
           param[1].Value = Name;
           param[2] = new SqlParameter("@Product_Price", SqlDbType.VarChar, 100);
           param[2].Direction = ParameterDirection.Input;
           param[2].Value = price;

           param[3] = new SqlParameter("@Product_Image", SqlDbType.VarChar, 100);
           param[3].Direction = ParameterDirection.Input;
           param[3].Value = photo;

           param[4] = new SqlParameter("@Product_Details", SqlDbType.VarChar, 100);
           param[4].Direction = ParameterDirection.Input;
           param[4].Value = ProductDetails;



           param[5] = new SqlParameter("@Product_Code", SqlDbType.VarChar, 100);
           param[5].Direction = ParameterDirection.Input;
           param[5].Value = ID;
           param[6] = new SqlParameter("@profitvalue", SqlDbType.Decimal);
           param[6].Direction = ParameterDirection.Input;
           param[6].Value = Profit;


           param[7] = new SqlParameter("@refmoney", SqlDbType.Decimal);
           param[7].Direction = ParameterDirection.Input;
           param[7].Value = refmoney;


           param[8] = new SqlParameter("@price2", SqlDbType.VarChar, 100);
           param[8].Direction = ParameterDirection.Input;
           param[8].Value = price2;



           param[9] = new SqlParameter("@profit2", SqlDbType.Decimal);
           param[9].Direction = ParameterDirection.Input;
           param[9].Value = profit2;

           int result = objdl.Edit_update_Delete("SP_Product", param);



           return result;

       }

       public int UpdateReProductWithOutImage(int OperationId, string Name, string price, string ProductDetails, string ID, decimal Profit, decimal refmoney, string price2, decimal profit2)
       {

           SqlParameter[] param = new SqlParameter[9];
           param[0] = new SqlParameter("@Operation", SqlDbType.Int);
           param[0].Direction = ParameterDirection.Input;
           param[0].Value = OperationId;

           param[1] = new SqlParameter("@Product_Name", SqlDbType.VarChar, 100);
           param[1].Direction = ParameterDirection.Input;
           param[1].Value = Name;
           param[2] = new SqlParameter("@Product_Price", SqlDbType.VarChar, 100);
           param[2].Direction = ParameterDirection.Input;
           param[2].Value = price;
           param[3] = new SqlParameter("@Product_Details", SqlDbType.VarChar, 100);
           param[3].Direction = ParameterDirection.Input;
           param[3].Value = ProductDetails;
           param[4] = new SqlParameter("@Product_Code", SqlDbType.VarChar, 100);
           param[4].Direction = ParameterDirection.Input;
           param[4].Value = ID;
           param[5] = new SqlParameter("@profitvalue", SqlDbType.Decimal);
           param[5].Direction = ParameterDirection.Input;
           param[5].Value = Profit;


           param[6] = new SqlParameter("@refmoney", SqlDbType.Decimal);
           param[6].Direction = ParameterDirection.Input;
           param[6].Value = refmoney;



           param[7] = new SqlParameter("@price2", SqlDbType.VarChar, 100);
           param[7].Direction = ParameterDirection.Input;
           param[7].Value = price2;



           param[8] = new SqlParameter("@profit2", SqlDbType.Decimal);
           param[8].Direction = ParameterDirection.Input;
           param[8].Value = profit2;
           int result = objdl.Edit_update_Delete("SP_Product", param);
           return result;

       }
    }
