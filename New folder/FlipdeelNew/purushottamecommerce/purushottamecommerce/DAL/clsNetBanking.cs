using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Credimond.DAL
{
    [Serializable]
    public class clsImpsNetBanking
    {
        public float amount { get; set; }
        public string payment_type { get; set; }
        public string ifsc { get; set; }
        public string number { get; set; }
        public string note { get; set; }
        public string udf1 { get; set; }
        public string udf2 { get; set; }
        public string udf3 { get; set; }
        public string beneficiary_name { get; set; }
        public string reference_number { get; set; }
    }


 



    [Serializable]
    public class clsNeftNetBanking
    {
        public float amount { get; set; }
        public string payment_type { get; set; }
        public string ifsc { get; set; }
        public string number { get; set; }
        public string note { get; set; }
        public string udf1 { get; set; }
        public string udf2 { get; set; }
        public string udf3 { get; set; }
        public string beneficiary_name { get; set; }
        public string reference_number { get; set; }
    }

    [Serializable]
    public class clsRtgsNetBanking
    {
        public float amount { get; set; }
        public string payment_type { get; set; }
        public string ifsc { get; set; }
        public string number { get; set; }
        public string note { get; set; }
        public string udf1 { get; set; }
        public string udf2 { get; set; }
        public string udf3 { get; set; }
        public string beneficiary_name { get; set; }
        public string reference_number { get; set; }
    }

    [Serializable]
    public class clsUpiNetBanking
    {
        public float amount { get; set; }
        public string payment_type { get; set; }
        public string upi_id { get; set; }
        public string note { get; set; }
        public string udf1 { get; set; }
        public string udf2 { get; set; }
        public string udf3 { get; set; }
        public string beneficiary_name { get; set; }
        public string reference_number { get; set; }
    }

    [Serializable]
    public class clsUpiAccNoNetBanking
    {
        public float amount { get; set; }
        public string payment_type { get; set; }
        public string ifsc { get; set; }
        public string number { get; set; }
        public string note { get; set; }
        public string udf1 { get; set; }
        public string udf2 { get; set; }
        public string udf3 { get; set; }
        public string beneficiary_name { get; set; }
        public string reference_number { get; set; }
    }

    [Serializable]
    public class clsNetBankingRespose
    {
        public string success { get; set; }

        public string message { get; set; }

        public clsNetBankingdata data { get; set; }
    }

    public class clsNetBankingdata
    {
        public int id { get; set; }

        public System.DateTime txn_time { get; set; }

        public System.DateTime created_at { get; set; }

        public string txn_type { get; set; }

        public string status { get; set; }

        public float amount { get; set; }

        public float charges_gst { get; set; }

        public float settled_amount { get; set; }

        public string bank_ref_num { get; set; }

        public string closing_balance { get; set; }

        public string payment_type { get; set; }

        public string reference_number { get; set; }
        public string transfer_reason { get; set; }
        public string transfer_beneficiary_name { get; set; }

        public string transfer_account_number { get; set; }

        public string transfer_upi_id { get; set; }

        public string transfer_account_ifsc { get; set; }

        public string transfer_note { get; set; }

        public string transfer_udf1 { get; set; }

        public string transfer_udf2 { get; set; }

        public string transfer_udf3 { get; set; }

        public string transfer_account_holder { get; set; }

        public string txn_id { get; set; }
    }












    [Serializable]
    public class clsNetBankingRespose2
    {
        public string success { get; set; }

        public string message { get; set; }

        public clsNetBankingdata2 data { get; set; }
    }

    public class clsNetBankingdata2
    {
        public float order_id { get; set; }

        public int bank_account_id { get; set; }

        public string txn_type { get; set; }


        public float amount { get; set; }


        public string status { get; set; }


        public string purpose { get; set; }


        public string bank_remark { get; set; }

        public string ref_id { get; set; }
        public System.DateTime created_at { get; set; }



   

    }















    [Serializable]
    public class clsNetBankingStatusRespose
    {
        public string success { get; set; }

        public string message { get; set; }

        public string reason { get; set; }
    }

    [Serializable]
    public class clsNetBankingBalanceRespose
    {
        public string success { get; set; }

        public string message { get; set; }

        public clsNetBankingBalancedata data { get; set; }
    }

    public class clsNetBankingBalancedata
    {

        public float wallet_balance { get; set; }
        public float trade_balance { get; set; }
        public float payout_balance { get; set; }

    }

    [Serializable]
    public class clsNetBankingFetchStatusRespose
    {
        public string success { get; set; }

        public string message { get; set; }

        public clsNetBankingFetchStatusdata data { get; set; }
    }

    public class clsNetBankingFetchStatusdata
    {
        public int id { get; set; }

        public System.DateTime txn_time { get; set; }

        public System.DateTime created_at { get; set; }

        public string txn_type { get; set; }

        public string status { get; set; }

        public float amount { get; set; }

        public float charges_gst { get; set; }

        public float settled_amount { get; set; }

        public string bank_ref_num { get; set; }

        public string closing_balance { get; set; }

        public string payment_type { get; set; }

        public string reference_number { get; set; }
        public string transfer_reason { get; set; }

        public string transfer_beneficiary_name { get; set; }

        public string transfer_account_number { get; set; }

        public string transfer_account_ifsc { get; set; }

        public string transfer_upi_id { get; set; }

        public string transfer_note { get; set; }

        public string transfer_udf1 { get; set; }

        public string transfer_udf2 { get; set; }

        public string transfer_udf3 { get; set; }

        public string transfer_account_holder { get; set; }


    }






















    [Serializable]
    public class clsNetBankingFetchStatusRespose2
    {
        public string success { get; set; }

        public string message { get; set; }

        public clsNetBankingFetchStatusdata2 data { get; set; }
    }

    public class clsNetBankingFetchStatusdata2
    {


        public string order_id { get; set; }

        public string reference_id { get; set; }

        public string status { get; set; }


        public string opr_txn_id { get; set; }

        public string remark { get; set; }


    }
















    [Serializable]
    public class addben
    {
  
        public string bene_account_number { get; set; }
        public string ifsc_code { get; set; }
        public string recepient_name { get; set; }
        public string email_id { get; set; }
        public string mobile_number { get; set; }
  
    }


    [Serializable]
    public class AddBenRespose
    {
        public string success { get; set; }

        public string message { get; set; }

        public bendata data { get; set; }
    }

    public class bendata
    {
        public int bank_account_id { get; set; }
        public string bene_account_number { get; set; }
        public string ifsc_code { get; set; }
        public string recepient_name { get; set; }
        public string email_id { get; set; }
        public string mobile_number { get; set; }
        public string status { get; set; }
        public string remark { get; set; }

    }



}