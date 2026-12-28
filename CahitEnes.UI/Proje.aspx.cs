using System;
using System.Linq;
using CahitEnes.Business.Concrete;

namespace CahitEnes.UI
{
    // Seçilen projenin bilgilerini ve bütün ekran görüntülerini gösterir
    public partial class Proje : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int id;
            int.TryParse(Request.QueryString["id"], out id);

            using (var service = new ProjectService())
            {
                var projects = service.GetAll();
                var project = projects.FirstOrDefault(x => x.Id == id);

                // Adresteki numara geçersizse ana sayfaya dönülür
                if (project == null)
                {
                    Response.Redirect("Default.aspx");
                    return;
                }

                rptProjects.DataSource = projects;
                rptProjects.DataBind();

                litTitle.Text = project.Title;
                litDescription.Text = project.Description;
                lnkGithub.NavigateUrl = project.GithubUrl;
                lnkGithub.Visible = !string.IsNullOrEmpty(project.GithubUrl);

                var images = service.GetImages(project, Server.MapPath("~/"));
                rptImages.DataSource = images;
                rptImages.DataBind();
                lblEmpty.Visible = images.Count == 0;
            }
        }
    }
}
