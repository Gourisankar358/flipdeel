using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FeatureFinix
{
    public partial class Refresh : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {

                DateTime serverTime = DateTime.Now;

                DateTime utcTime = serverTime.ToUniversalTime();



                TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);

                SqlCommand cmdupdate2 = new SqlCommand("royalty");
                cmdupdate2.CommandType = CommandType.StoredProcedure;


                cmdupdate2.Parameters.AddWithValue("@date", Convert.ToDateTime(localTime));

                cmdupdate2.Parameters.AddWithValue("@fromdate", Convert.ToDateTime(localTime).AddMonths(-1).AddDays(14));

                cmdupdate2.Parameters.AddWithValue("@todate", Convert.ToDateTime(localTime).AddDays(-1));
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdupdate2);


            }



        }
    }
}