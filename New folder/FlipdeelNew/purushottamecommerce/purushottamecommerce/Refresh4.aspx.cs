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
    public partial class Refresh4 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {

                DateTime serverTime = DateTime.Now;

                DateTime utcTime = serverTime.ToUniversalTime();



                TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);

                SqlCommand cmdupdate2 = new SqlCommand("managecom");
                cmdupdate2.CommandType = CommandType.StoredProcedure;


                cmdupdate2.Parameters.AddWithValue("@date", Convert.ToDateTime(localTime));

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdupdate2);


            }



        }
    }
}