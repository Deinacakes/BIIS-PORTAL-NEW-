
using BIIS_PORTAL.Helper;
using Dapper;
using DATA_ENCRYPTION;
using Microsoft.AspNet.Identity;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web.UI;

namespace BIIS_PORTAL
{
    public partial class login : System.Web.UI.Page
    {
        int no_of_login_attemps = 5;

        public string LoginMessage { get; set; }

        protected void Page_Init(object sender, EventArgs e)
        {
            //txtUsername.Focus();
            //txtUsername.Text = "kikz";//
            //txtPassword.Text = "q";//

            //Session["USER_ID"] = "0499A1911B814A298CAD4F8C316C13E9";
            //Response.Redirect(Request.QueryString["returnUrl"] ?? "~/", true);
        }

        private void Check_Login_Attemps(string UserId)
        {
            using (OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["BI_PORTAL_OracleDataAccessClient"].ConnectionString))
            {
            // NEW CODE LOGIN ATTEMP

            repeat:
                var account_login_attemp = conn.QueryFirstOrDefault<dynamic>("SELECT * FROM USER_LOGIN_ATTEMP WHERE USER_ID = :USER_ID", new { USER_ID = UserId });

                if (account_login_attemp == null)
                {
                    conn.Execute("INSERT INTO USER_LOGIN_ATTEMP (USER_ID, NO_OF_FAILED_ATTEMP) VALUES (:USER_ID, '0')", new { USER_ID = UserId }); //INSERT NEW RECORD
                    goto repeat;
                }
                else
                {

                    int tmpNoOfAttemps = Convert.ToInt32(account_login_attemp.NO_OF_FAILED_ATTEMP);
                    int NewNoOfAttemps = tmpNoOfAttemps + 1;

                    DateTime NewLoginTime = DateTime.Now;
                    if (NewNoOfAttemps == no_of_login_attemps)
                    {
                        NewLoginTime = DateTime.Now.AddMinutes(5);
                    }
                    else if (NewNoOfAttemps > no_of_login_attemps)
                    {
                        DateTime tmpNextLoginTime = account_login_attemp.NEXT_LOGIN_TIME;
                        NewLoginTime = tmpNextLoginTime.AddMinutes(5);
                    }
                    conn.Execute("UPDATE USER_LOGIN_ATTEMP SET NO_OF_FAILED_ATTEMP = :NO_OF_FAILED_ATTEMP, NEXT_LOGIN_TIME = :NEXT_LOGIN_TIME WHERE USER_ID = :USER_ID", new { NO_OF_FAILED_ATTEMP = NewNoOfAttemps, NEXT_LOGIN_TIME = NewLoginTime, USER_ID = UserId });
                }

                // NEW CODE
            }
        }

        private void Check_Login_Attemp1(string UserId)
        {
            using (OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["BI_PORTAL_OracleDataAccessClient"].ConnectionString))
            {
            // NEW CODE LOGIN ATTEMP

            repeat:
                var account_login_attemp = conn.QueryFirstOrDefault<dynamic>("SELECT * FROM USER_LOGIN_ATTEMP WHERE USER_ID = :USER_ID", new { USER_ID = UserId });

                if (account_login_attemp == null)
                {
                    conn.Execute("INSERT INTO USER_LOGIN_ATTEMP (USER_ID, NO_OF_FAILED_ATTEMP) VALUES (:USER_ID, '0')", new { USER_ID = UserId }); //INSERT NEW RECORD
                    goto repeat;
                }
                else
                {

                   
                }

                // NEW CODE
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                string username = txtUsername.Text.Trim().ToUpper();
                string password = txtPassword.Text.Trim();
                string internetOrIntranet = "0";


                using (OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["BI_PORTAL_OracleDataAccessClient"].ConnectionString))
                {

                    var account = conn.QueryFirstOrDefault<dynamic>("SELECT * FROM USER_ACCOUNTS WHERE UPPER(USERNAME) = :USERNAME", new { USERNAME = username.ToUpper() });

                    if (account == null)
                    {
                        LoginMessage = "Invalid username and password";
                        pcLoginMessage.ShowOnPageLoad = true;
                        return;
                    }

                    if (account.STATUS != "ENABLED")
                    {
                        LoginMessage = "Account disabled. Contact the administrator.";
                        pcLoginMessage.ShowOnPageLoad = true;
                        return;
                    }


                    var ph = new PasswordHasher();
                    PasswordVerificationResult phResult = ph.VerifyHashedPassword(account.PASSWORD, password);

                    if (phResult == PasswordVerificationResult.Failed)
                    {
                        Check_Login_Attemps(account.USER_ID);
                        LoginMessage = "Invalid username and password";
                        pcLoginMessage.ShowOnPageLoad = true;
                        return;
                    }
                    else if (phResult == PasswordVerificationResult.SuccessRehashNeeded)
                    {
                        Check_Login_Attemps(account.USER_ID);
                        LoginMessage = "Invalid username and password";
                        pcLoginMessage.ShowOnPageLoad = true;
                        return;
                    }
                    else
                    {
                        Check_Login_Attemp1(account.USER_ID);
                        //check next_login_time
                        var account_login_attemp = conn.QueryFirstOrDefault<dynamic>("SELECT * FROM USER_LOGIN_ATTEMP WHERE USER_ID = :USER_ID", new { USER_ID = account.USER_ID });
                        int tmpNoOfAttemps = Convert.ToInt32(account_login_attemp.NO_OF_FAILED_ATTEMP);

                        if (tmpNoOfAttemps >= no_of_login_attemps)
                        {
                            DateTime tmpNextLoginTime = account_login_attemp.NEXT_LOGIN_TIME;

                            if (tmpNextLoginTime < DateTime.Now)
                            {
                                goto continueLogin;
                            }
                            else
                            {
                                LoginMessage = "Wait for the next login date & time [" + tmpNextLoginTime.ToString() + "]";
                                pcLoginMessage.ShowOnPageLoad = true;
                                return;
                            }
                        }
                        else
                        {
                            goto continueLogin;
                        }


                    continueLogin:
                        conn.Execute("UPDATE USER_LOGIN_ATTEMP SET NO_OF_FAILED_ATTEMP = '0', NEXT_LOGIN_TIME = null WHERE USER_ID = :USER_ID", new { USER_ID = account.USER_ID });
                        try
                        {
                            // WEB CONTENTS
                            string qry1 = string.Format("SELECT ID as Id, PARENT_ID as ParentId, PAGE_NAME as PageName, PAGE_ADDRESS as PageAddress, POSITION as Position, APP_NAME as AppName, PAGE_TITLE as PageTitle FROM WEB_CONTENT WHERE ID IN (SELECT PAGE_ID FROM USER_GROUPS_PAGE_ACCESS WHERE USER_GROUPS_ID IN (SELECT USER_GROUPS_ID FROM USER_GROUPS_ASSIGN WHERE USER_ID = '{0}' AND USER_GROUPS_ID IN (SELECT ID FROM USER_GROUPS WHERE GROUP_ACCESS_TYPE LIKE '%{1}%'))) ORDER BY ID", account.USER_ID, "0");

                            var webContents = conn.Query<BISystemCentralHelper.Webcontent>(qry1);

                            // USER GROUPS
                            string qry2 = string.Format(" SELECT USER_GROUPS.ID as GroupId, USER_GROUPS.GROUP_NAME as GroupName, USER_GROUPS.GROUP_DESC as GroupDesc, USER_GROUPS.GROUP_ACCESS_TYPE as GroupAccessType FROM USER_GROUPS_ASSIGN INNER JOIN USER_GROUPS ON USER_GROUPS_ASSIGN.USER_GROUPS_ID = USER_GROUPS.ID WHERE USER_GROUPS_ASSIGN.USER_ID = '{0}'", account.USER_ID);

                            var userGroups = conn.Query<BISystemCentralHelper.Usergroup>(qry2);


                            Session["USER_ID"] = account.USER_ID;
                            Session["USERNAME"] = account.USERNAME;
                            Session["DISPLAY_NAME"] = account.DISPLAY_NAME;

                            //  Session["EMP_IMG"] = responseUserInfo.Data.Picture.Photo;

                            Session["USER_GROUPS"] = userGroups;
                            Session["USER_WEB_CONTENT"] = webContents;


                            Session["UNRES_PAGE"] = conn.Query<string>("SELECT LOWER(PAGE_ADDR) FROM UNRES_PAGE").ToList();



                            var connStrASIS = ConfigurationManager.ConnectionStrings["BI_ASIS_OracleDataAccessClient"].ConnectionString;
                            using (var connAsis = new OracleConnection(connStrASIS))
                            {

                                var empInfo = connAsis.QueryFirstOrDefault<dynamic>("SELECT * FROM EMP_INFO WHERE USER_ID = :USER_ID", new { USER_ID = account.USER_ID });



                                Session["FULLNAME"] = empInfo.FULLNAME;

                                Session["EMP_NO"] = empInfo.EMP_NO;
                                Session["EMP_ID_NO"] = empInfo.EMP_ID_NO;
                                Session["EMP_MOTHER_UNIT"] = empInfo.MOTHER_UNIT;
                                Session["EMP_PRESENT_DIV_CLUSTER"] = empInfo.PRESENT_DIV_CLUSTER;
                                Session["EMP_NATURE_OF_APPOINTMENT"] = empInfo.NATURE_APPOINT;
                                Session["EMP_EMPLOYMENT_STATUS"] = empInfo.EMPLOY_STATUS;
                                Session["EMP_PLANTILLA"] = empInfo.PLANTILLA;
                                Session["EMP_DESIGNATION"] = empInfo.DESIGNATION;

                                //ARIS TELLER CODE
                                Session["USER_ARIS_TELLER_CODE"] = empInfo.TELLER_CODE_ARIS;

                                //LocationSection
                                Session["EMP_PRESENT_DIV_CLUSTER_NAME"] = connAsis.QueryFirstOrDefault<string>(sql: "SELECT CLUSTER_NAME FROM DIVISION_CLUSTER WHERE (ID = :ID)", param: new { ID = empInfo.PRESENT_DIV_CLUSTER });

                                Session["EMP_NATURE_OF_APPOINTMENT_NAME"] = connAsis.QueryFirstOrDefault<string>(sql: "SELECT NATURE_APPOINT FROM LK_NATURE_APPOINT WHERE (ID = :ID)", param: new { ID = empInfo.NATURE_APPOINT });

                                Session["EMP_PLANTILLA_NAME"] = connAsis.QueryFirstOrDefault<string>(sql: "SELECT PLANTILLA FROM LK_PLANTILLA WHERE (ID = :ID)", param: new { ID = empInfo.PLANTILLA });

                                Session["USER_LOC_CODE"] = empInfo.ASSIGNED_LOC;

                                Session["USER_LOC_NAME"] = conn.QueryFirstOrDefault<string>(sql: "SELECT LOCATION_NAME FROM LOCATION WHERE (LOCATION_CODE = :LOCATION)", param: new
                                { LOCATION = empInfo.ASSIGNED_LOC });

                                //BI DIP OFFICE CODE
                                Session["OFFICE_CODE"] = connAsis.QueryFirstOrDefault<string>(sql: "SELECT OFFICE_CODE FROM DIVISION_CLUSTER WHERE (ID = :ID)", param: new { ID = empInfo.PRESENT_DIV_CLUSTER });
                                //end of Location
                            }

                            Response.Redirect(Request.QueryString["returnUrl"] ?? "~/", true);
                        }
                        catch (Exception ex)
                        {
                            LoginMessage = "System Error.";
                            pcLoginMessage.ShowOnPageLoad = true;
                        }




                    }

                }
            }
            else
            {
                Session.Clear();
                Session.Abandon();
            }
        }

        protected void cbPanelReset_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            cbPanelReset.JSProperties["cpError"] = null;


            try
            {
                UserReset userReset = null;
                using (var connAsis = new  OracleConnection(ConfigurationManager.ConnectionStrings["BI_ASIS_OracleDataAccessClient"].ConnectionString))
                {
                    userReset = connAsis.QueryFirstOrDefault<UserReset>("SELECT EMP_INFO.EMP_NO, PDS_PERSONAL.USER_ID, PDS_PERSONAL.LASTNAME, PDS_PERSONAL.FIRSTNAME FROM PDS_PERSONAL INNER JOIN EMP_INFO ON EMP_INFO.USER_ID = PDS_PERSONAL.USER_ID WHERE LASTNAME = :P1 AND FIRSTNAME = :P2 AND TRUNC(BIRTHDATE) = :P3 ", new { P1 = txtLastName.Text.ToUpper(), P2 = txtFirstName.Text.ToUpper(), P3 = dateDob.Date });

                    if (userReset == null)
                    {
                        txtResetMessage.Text = "No Record Found!";
                        formReset.FindItemOrGroupByName("DefaultUserPassword").Visible = false;
                        formReset.FindItemOrGroupByName("UserId").Visible = false;
                        formReset.FindItemOrGroupByName("Username").Visible = false;
                        formReset.FindItemOrGroupByName("ResetButton").Visible = false;
                        formReset.FindItemOrGroupByName("Message").Visible = true;
                        return;
                    }
                }

                UserAccounts userAccount = null;

                using (var connPortal = new OracleConnection(ConfigurationManager.ConnectionStrings["BI_PORTAL_OracleDataAccessClient"].ConnectionString))
                {
                    userAccount = connPortal.QueryFirstOrDefault<UserAccounts>("SELECT * FROM USER_ACCOUNTS WHERE USER_ID = :USER_ID", new { USER_ID = userReset.USER_ID });

                    if (userAccount is null)
                    {
                        txtResetMessage.Text = "No Record Found!";
                        formReset.FindItemOrGroupByName("DefaultUserPassword").Visible = false;
                        formReset.FindItemOrGroupByName("UserId").Visible = false;
                        formReset.FindItemOrGroupByName("Username").Visible = false;
                        formReset.FindItemOrGroupByName("ResetButton").Visible = false;
                        formReset.FindItemOrGroupByName("Message").Visible = true;
                        return;
                    }

                    txtUserId.Text = userAccount.USER_ID;
                    txtUsernameReset.Text = userAccount.USERNAME;
                    txtDefaultAccount.Text = userReset.DefaultAccount;
                    
                    if (e.Parameter == "Reset Password")
                    {
                        string defAcct = userAccount.FULLNAME.Split(',')[0] + DateTime.Now.ToString("yyMMdd");
                        var passwordHash = new PasswordHasher();
                        connPortal.Execute("UPDATE USER_ACCOUNTS SET USERNAME = :USERNAME, PASSWORD = :PASSWORD WHERE USER_ID = :USER_ID", new { USERNAME = defAcct, PASSWORD = passwordHash.HashPassword(defAcct), USER_ID = userAccount.USER_ID });
                        formReset.FindItemOrGroupByName("DefaultUserPassword").Visible = true;
                        formReset.FindItemOrGroupByName("UserId").Visible = false;
                        formReset.FindItemOrGroupByName("Username").Visible = false;
                        formReset.FindItemOrGroupByName("ResetButton").Visible = false;
                        formReset.FindItemOrGroupByName("Message").Visible = false;

                        //testing
                        txtDefaultAccount.Text = connPortal.ExecuteScalar<string>(sql: "SELECT USERNAME FROM USER_ACCOUNTS WHERE USER_ID = :USER_ID", param: new { USER_ID = userAccount.USER_ID });
                    }

                    
                }
                
            }
            catch (Exception ex)
            {
                txtResetMessage.Text = ex.Message;
                formReset.FindItemOrGroupByName("DefaultUserPassword").Visible = false;
                formReset.FindItemOrGroupByName("UserId").Visible = false;
                formReset.FindItemOrGroupByName("Username").Visible = false;
                formReset.FindItemOrGroupByName("ResetButton").Visible = false;
                formReset.FindItemOrGroupByName("Message").Visible = true;
                return;
            }

        }


        public class UserReset
        {
            public string USER_ID { get; set; }
            public string LASTNAME { get; set; }
            public string FIRSTNAME { get; set; }
            public DateTime BIRTHDATE { get; set; }

            public string EMP_NO { get; set; }

            public string DefaultAccount => LASTNAME + EMP_NO;
        }

        public class UserAccounts
        {
            public string USER_ID { get; set; }
            public string USERNAME { get; set; }
            public string PASSWORD { get; set; }
            public string STATUS { get; set; }
            public string DISPLAY_NAME { get; set; }
            public string FULLNAME { get; set; }
            public DateTime? UP_DATE { get; set; }
            public string UP_BY_USER_ID { get; set; }
            public string UP_BY_FULLNAME { get; set; }
            public DateTime? DATE_CREATED { get; set; }
        }



        public class UserAccountDetails
        {

            public string DisplayName { get; set; }
            public bool IsEnabled { get; set; }
            public string UserId { get; set; }
            public string Email { get; set; }
            public bool EmailConfirmed { get; set; }
            public string PasswordHash { get; set; }
            public string SecurityStamp { get; set; }
            public object PhoneNumber { get; set; }
            public bool PhoneNumberConfirmed { get; set; }
            public bool TwoFactorEnabled { get; set; }
            public object LockoutEndDateUtc { get; set; }
            public bool LockoutEnabled { get; set; }
            public int AccessFailedCount { get; set; }
            public string Id { get; set; }
            public string UserName { get; set; }
        }

    }



}