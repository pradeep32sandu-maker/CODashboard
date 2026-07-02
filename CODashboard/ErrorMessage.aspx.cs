using System;
using System.Web.UI;

namespace CODashboard
{
    public partial class ErrorMessage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GagError"] == null) return;
            lblMessage.Text =
                "Due to some <a href='javascript:DisplayTecError();' title='View error details'>technical</a> issues, the action could not be completed. Please try again";
            tdMSG.InnerHtml = Session["GagError"].ToString();
            Session.Remove("GagError");
        }
    }
}