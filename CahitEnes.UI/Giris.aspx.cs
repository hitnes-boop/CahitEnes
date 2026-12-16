using System;
using System.Configuration;
using System.Web.Security;

namespace CahitEnes.UI
{
    public partial class Giris : System.Web.UI.Page
    {
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            // Kullanıcı adı ve şifre Web.config içinde
            if (txtUser.Text == ConfigurationManager.AppSettings["AdminUser"] &&
                txtPassword.Text == ConfigurationManager.AppSettings["AdminPassword"])
            {
                FormsAuthentication.RedirectFromLoginPage(txtUser.Text, false);
                return;
            }

            lblError.Text = "Kullanıcı adı veya şifre yanlış";
        }
    }
}
