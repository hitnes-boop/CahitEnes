using System;
using System.Web.Security;

namespace CahitEnes.UI.Yonetim
{
    public partial class YonetimMaster : System.Web.UI.MasterPage
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            // Başka siteden gönderilen sahte formlara karşı
            Page.ViewStateUserKey = Context.User.Identity.Name;
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Response.Redirect("~/Default.aspx");
        }
    }
}
