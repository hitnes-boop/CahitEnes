using System;
using System.Linq;
using CahitEnes.Business.Concrete;
using CahitEnes.DTO.Concrete;

namespace CahitEnes.UI
{
    // UI katmanı veriyi sadece iş (Business) katmanından ister
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblSuccess.Visible = false;

            if (!IsPostBack)
                LoadData();
        }

        private void LoadData()
        {
            using (var aboutService = new AboutService())
            {
                var about = aboutService.GetAll().FirstOrDefault();
                if (about != null)
                {
                    litName.Text = about.FullName;
                    litTitle.Text = about.Title;
                    litDescription.Text = about.Description;
                    imgPhoto.ImageUrl = about.ImageUrl;
                    imgPhoto.AlternateText = about.FullName;
                    imgPhoto.Visible = !string.IsNullOrEmpty(about.ImageUrl);
                    lnkEmail.Text = Server.HtmlEncode(about.Email);
                    lnkEmail.NavigateUrl = "mailto:" + about.Email;

                    // GitHub profil adresi yönetim panelinden girilir; boşsa bağlantı görünmez
                    if (!string.IsNullOrEmpty(about.GithubUrl))
                    {
                        lnkGithub.NavigateUrl = about.GithubUrl;
                        lnkGithub.Visible = true;
                        lnkGithubContact.NavigateUrl = about.GithubUrl;
                        lnkGithubContact.Text = "GitHub: " + Server.HtmlEncode(about.GithubUrl);
                        lnkGithubContact.Visible = true;
                    }
                }
            }

            using (var skillService = new SkillService())
            {
                var skills = skillService.GetAll();
                rptSkills.DataSource = skills;
                rptSkills.DataBind();
            }

            using (var projectService = new ProjectService())
            {
                var projects = projectService.GetAll();
                rptProjects.DataSource = projects;
                rptProjects.DataBind();
            }

            using (var experienceService = new ExperienceService())
            {
                rptExperiences.DataSource = experienceService.GetAll().OrderByDescending(x => x.StartDate).ToList();
                rptExperiences.DataBind();
            }
        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            var dto = new MessageDto
            {
                Name = txtName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Subject = txtSubject.Text.Trim(),
                Content = txtContent.Text.Trim(),
                CreatedDate = DateTime.Now
            };

            using (var messageService = new MessageService())
            {
                var errors = messageService.Save(dto);
                lstErrors.DataSource = errors;
                lstErrors.DataBind();

                if (errors.Count == 0)
                {
                    lblSuccess.Visible = true;
                    txtName.Text = txtEmail.Text = txtSubject.Text = txtContent.Text = "";
                }
            }
        }
    }
}
