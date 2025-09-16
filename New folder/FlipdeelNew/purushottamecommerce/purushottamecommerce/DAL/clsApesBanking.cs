using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Credimond.DAL
{
    [Serializable]
    public class clsAepsBanking
    {
        public string user_id { get; set; }
        public string token { get; set; }
        public string agent_id { get; set; }
        public string service_type { get; set; }
        public string mobile { get; set; }
        public string amount { get; set; }
        public string aadhaar { get; set; }
        public string bank { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string order_id { get; set; }
        public string timestamp { get; set; }
        public string checksum { get; set; }
        public string pidDataType { get; set; }
        public string pidData { get; set; }
        public string ci { get; set; }
        public string dc { get; set; }
        public string dpId { get; set; }
        public string errCode { get; set; }
        public string errInfo { get; set; }
        public string fCount { get; set; }
        public string tType { get; set; }
        public string hmac { get; set; }
        public string iCount { get; set; }
        public string mc { get; set; }
        public string mi { get; set; }
        public string nmPoints { get; set; }
        public string pCount { get; set; }
        public string pType { get; set; }
        public string qScore { get; set; }
        public string rdsId { get; set; }
        public string rdsVer { get; set; }
        public string sessionKey { get; set; }
        public string srno { get; set; }
        public string user_agent { get; set; }

    }

    public class clsAepsBankingRespose
    {
        public string status { get; set; }

        public string message { get; set; }

        public clsAepsBankingdata data { get; set; }
    }

    public class clsAepsBankingdata
    {
        public string fpay_id { get; set; }

        public string order_id { get; set; }

        public string status { get; set; }

        public string balance { get; set; }

        public string rrn { get; set; }

        public string mini_statement { get; set; }
    }

    public class clsAepsBankingMiniStatementcollection
    {
        public string date { get; set; }

        public string txnType { get; set; }

        public string amount { get; set; }

        public string narration { get; set; }
    }

    [Serializable]
    public class clsPayout
    {
        public string user_id { get; set; }
        public string token { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string account { get; set; }
        public string ifsc { get; set; }
        public string amount { get; set; }
        public string mode { get; set; }
        public string remark { get; set; }
        public string order_id { get; set; }
        public string timestamp { get; set; }
        public string checksum { get; set; }

    }

    public class clsPayoutRespose
    {
        public string status { get; set; }

        public string message { get; set; }

        public clsPayoutdata data { get; set; }
    }

    public class clsPayoutdata
    {
        public string fpay_id { get; set; }
        public string rrn { get; set; }

    }

    [Serializable]
    public class clsPayoutBalance
    {
        public string user_id { get; set; }
        public string token { get; set; }
    }

    [Serializable]
    public class clsPayoutBalanceRespose
    {
        public string status { get; set; }

        public string message { get; set; }

        public clsNetBankingBalancedata data { get; set; }
    }

    public class clsPayoutBalancedata
    {
        public float balance { get; set; }

    }
}