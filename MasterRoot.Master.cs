using DevExpress.Web;
using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Linq;
using BIIS_PORTAL.Helper;

namespace BIIS_PORTAL
{
    public partial class MasterRoot : System.Web.UI.MasterPage
    {
        public String _AssemblyBuildVersion { get; set; }
        public String _AssemblyFileVersion { get; set; }
        public String _AssemblyCopyright { get; set; }
        public String _AssemblyTrademark { get; set; }
        public String _AssemblyTitle { get; set; }
        public String _EmpImage { get; set; }
        public String _SystemPageTitle { get; set; }
        public String _SystemAppName { get; set; }
        protected void Page_Init(object sender, EventArgs e)
        {
            createAssemblyDefinition();
            if (Session["USER_ID"] != null)
            {
                navTop.Visible = true;
                panelLeftNav.Visible = true;

                createNavigation();
                createUserImage();
            }

            string currentPage = "~" + Page.Request.Url.AbsolutePath;
            if (currentPage == "~/login.aspx")
            {
                _SystemPageTitle = "Login | " + _AssemblyTitle;
            }
            else if (currentPage == "~/default.aspx")
            {
                _SystemPageTitle = "Home | " + _AssemblyTitle;
                _SystemAppName = _AssemblyTitle;
            }
            else if (currentPage == "~/user/account-settings.aspx")
            {
                _SystemPageTitle = "Account Settings | " + _AssemblyTitle;
                _SystemAppName = _AssemblyTitle;
            }
            else if (currentPage == "~/user/employee-records.aspx")
            {
                _SystemPageTitle = "Employee Records | " + _AssemblyTitle;
                _SystemAppName = _AssemblyTitle;
            }


            /////////////////////////////////////////////// comment out to disable logiun
            //if (currentPage != "~/login.aspx")
           // {
            //    if (Session["USER_ID"] == null)
           //    {
            //       if (IsPostBack && Page.IsCallback)
        //           {
          //             ASPxWebControl.RedirectOnCallback("~/login.aspx?returnUrl=" + Request.Url.AbsolutePath);
          //              return;
          //         }
         //           else
         //              Response.Redirect("~/login.aspx?returnUrl=" + Request.Url.AbsolutePath, true);

          //     }
        //        var listUnResPage = Session["UNRES_PAGE"] as List<string>;
               //UnRestricted Page
         //      if (listUnResPage != null && listUnResPage.Contains(currentPage.ToLower()))
      //          {
          //         return;
        //        }

                //Restricted Page
            //    if (!isUserHaveAccess(currentPage))
          //     {
          //          Response.Redirect("~/default.aspx", true);
            //    }

           // }
            ///////////////////////////////////////////////>
        }
        bool isUserHaveAccess(string currentPage)
        {
            try
            {
                var list = Session["USER_WEB_CONTENT"] as List<BISystemCentralHelper.Webcontent>;
                if (list == null)
                    return false;

                //var page = list.Where(w => w.PageAddress == currentPage).FirstOrDefault();

                string additionalQueryString = !string.IsNullOrWhiteSpace(Page.Request.Url.Query) && Page.Request.QueryString.Keys[0] == "module_name" ? $"?{Page.Request.QueryString.Keys[0]}={Page.Request.QueryString[0]}" : string.Empty;

                BISystemCentralHelper.Webcontent page;
                if (string.IsNullOrWhiteSpace(additionalQueryString))
                {
                    //page = list.Where(w => w.PageAddress == currentPage).FirstOrDefault();
                    //07012025
                    //Ignore Case Sensitive URL
                    //Julius John Bola
                    page = list.Where(w => string.Equals(w.PageAddress, currentPage, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();
                }
                else
                {
                    page = list.Where(w => w.PageAddress == $"{currentPage}{additionalQueryString}").FirstOrDefault();
                }

                if (page == null)
                    return false;

                _SystemAppName = page.AppName;
                _SystemPageTitle = page.PageTitle + " | " + page.AppName;

                return true;
            }
            catch (Exception exception)
            {
                ErrorHelper.WriteLogs(nameof(MasterRoot), nameof(isUserHaveAccess), exception.ToString(), exception.Message);
            }

            return false;

        }

        void createNavigation()
        {
            if (Session["USER_WEB_CONTENT"] != null)
            {

                var list = Session["USER_WEB_CONTENT"] as List<BISystemCentralHelper.Webcontent>;

                foreach (var page in list.Where(w => string.IsNullOrEmpty(w.ParentId)).OrderBy(o => o.Position))
                {
                    MenuItem menu = new MenuItem(page.PageName, page.PageName);
                    if (!string.IsNullOrEmpty(page.PageAddress))
                    {
                        menu.NavigateUrl = page.PageAddress;
                        menu.ToolTip = "Go to " + page.PageAddress;
                    }
                    menuNav.Items.Add(menu);
                    navigationChildNode(page, menu, ref list);
                }

                //using (DataTable tab = (DataTable)Session["USER_WEB_CONTENT"])
                //{
                //    DataRow[] datarow = tab.Select("PARENT_ID IS NULL", "POSITION ASC");
                //    foreach (DataRow row in datarow)
                //    {
                //        MenuItem menu = new MenuItem();
                //        menu.Text = row["PAGE_NAME"].ToString();
                //        if (row["PAGE_ADDRESS"] != null)
                //        {
                //            menu.NavigateUrl = row["PAGE_ADDRESS"].ToString();
                //            menu.ToolTip = "Navigate to " + row["PAGE_ADDRESS"].ToString();
                //        }
                //        menuNav.Items.Add(menu);
                //        navigationChildNode(row["ID"].ToString(), menu, tab);
                //    }
                //}
            }
        }
        void navigationChildNode(BISystemCentralHelper.Webcontent parent, MenuItem parentNode, ref List<BISystemCentralHelper.Webcontent> list)
        {

            var orderedList = list.Where(w => w.ParentId == parent.Id);
            if (parent.Id.Contains("BF0E94091DEC406BA40E71249A515BAD"))
            {
                orderedList = orderedList.OrderBy(o => o.PageName);
            }
            else
            {
                orderedList = orderedList.OrderBy(o => o.Position);
            }

            //foreach (var page in list.Where(w => w.ParentId == parent.Id).OrderBy(o => o.Position))
            foreach (var page in orderedList)
            {
                MenuItem menu = new MenuItem(page.PageName, page.PageName);
                if (!string.IsNullOrEmpty(page.PageAddress))
                {
                    menu.NavigateUrl = page.PageAddress;
                    menu.ToolTip = "Go to " + page.PageAddress;
                }
                parentNode.Items.Add(menu);
                navigationChildNode(page, menu, ref list);
            }
            //DataRow[] datarow = tab.Select(String.Format("PARENT_ID = '{0}'", parentId), "POSITION ASC");
            //foreach (DataRow row in datarow)
            //{
            //    MenuItem menu = new MenuItem();
            //    menu.Text = row["PAGE_NAME"].ToString();
            //    if (row["PAGE_ADDRESS"] != null)
            //    {
            //        menu.NavigateUrl = row["PAGE_ADDRESS"].ToString();
            //        menu.ToolTip = "Navigate to " + row["PAGE_ADDRESS"].ToString();
            //    }
            //    parentNode.Items.Add(menu);
            //    navigationChildNode(row["ID"].ToString(), menu, tab);
            //}
        }
        void createAssemblyDefinition()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            AssemblyCopyrightAttribute assemblyCopyright = (AssemblyCopyrightAttribute)AssemblyCopyrightAttribute.GetCustomAttribute(assembly, typeof(AssemblyCopyrightAttribute));
            AssemblyFileVersionAttribute assemblyFileVersion = (AssemblyFileVersionAttribute)Attribute.GetCustomAttribute(assembly, typeof(AssemblyFileVersionAttribute));
            AssemblyTrademarkAttribute assemblyTrademark = (AssemblyTrademarkAttribute)Attribute.GetCustomAttribute(assembly, typeof(AssemblyTrademarkAttribute));
            AssemblyTitleAttribute assemblyTitle = (AssemblyTitleAttribute)Attribute.GetCustomAttribute(assembly, typeof(AssemblyTitleAttribute));

            _AssemblyBuildVersion = "Build " + assembly.GetName().Version.ToString();
            _AssemblyCopyright = assemblyCopyright.Copyright;
            _AssemblyTitle = assemblyTitle.Title;

        }
        void createUserImage()
        {
            if (Session["EMP_IMG"] != null)
            {
                if (System.DBNull.Value != Session["EMP_IMG"])
                {
                    Byte[] img = (Byte[])Session["EMP_IMG"];
                    string a = Convert.ToBase64String(img);
                    _EmpImage = "data:image/jpeg;base64," + a;
                }
            }
        }
    }
}