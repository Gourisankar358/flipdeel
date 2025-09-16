using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Credimond.DAL;
using System.Web.Script.Serialization;
using System.Net;
using System.IO;

namespace purushottamecommerce.Operator
{
    public partial class index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["fologin"] == null)
            {
                Response.Redirect("../Login/index.html");


            }
           
            if (!base.IsPostBack)
            {






            }
        }













      




    }
}