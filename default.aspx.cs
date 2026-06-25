using System;
using System.Collections.Generic;
using System.Linq;
using BIIS_PORTAL;

namespace BIIS_PORTAL
{
    public partial class _default : System.Web.UI.Page
    {

        public bool IS_USER_COMMISSIONER { get; set; }
   

        protected void Page_Load(object sender, EventArgs e)
        {


            //remove session as commissioneer
            string username = Session["username"]?.ToString();

            if (username == "RONQUILLO260209")
            {
                IS_USER_COMMISSIONER = true;
            }
            //


            if (Session["USER_ID"] == null)
            {
                Response.Redirect("~/login.aspx");

                return;
            }


            var userGroups = Session["USER_GROUPS"] as IEnumerable<Helper.BISystemCentralHelper.Usergroup>;


            if(userGroups.FirstOrDefault(fe => fe.GroupId == "B6470AB264AE4A3CB7DE7DDD1F5551D1") != null)
            {
                IS_USER_COMMISSIONER = true;
            }

        }



      
    }
}