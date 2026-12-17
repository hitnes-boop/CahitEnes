using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using CahitEnes.Business.Concrete;
using CahitEnes.DTO.Concrete;

namespace CahitEnes.UI.Yonetim
{
    public partial class Hakkimda : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadList();
            }
        }

        private void LoadList()
        {
            using (var service = new AboutService())
            {
                gvList.DataSource = service.GetAll();
                gvList.DataBind();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            var dto = new AboutDto
            {
                Id = int.Parse(hfId.Value),
                FullName = txtFullName.Text.Trim(),
                Title = txtTitle.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                GithubUrl = txtGithubUrl.Text.Trim(),
                ImageUrl = txtImageUrl.Text.Trim()
            };

            using (var service = new AboutService())
            {
                var errors = service.Save(dto);
                ShowErrors(errors);

                if (errors.Count == 0)
                {
                    ClearForm();
                    LoadList();
                }
            }
        }

        protected void gvList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Duzenle" && e.CommandName != "Sil")
                return;

            var id = Convert.ToInt32(e.CommandArgument);

            using (var service = new AboutService())
            {
                if (e.CommandName == "Sil")
                {
                    ShowErrors(service.Delete(id));
                    ClearForm();
                    LoadList();
                    return;
                }

                var dto = service.GetById(id);
                if (dto == null)
                    return;

                hfId.Value = dto.Id.ToString();
                txtFullName.Text = dto.FullName;
                txtTitle.Text = dto.Title;
                txtDescription.Text = dto.Description;
                txtEmail.Text = dto.Email;
                txtGithubUrl.Text = dto.GithubUrl;
                txtImageUrl.Text = dto.ImageUrl;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ShowErrors(new List<string>());
            ClearForm();
        }

        private void ShowErrors(List<string> errors)
        {
            lstErrors.DataSource = errors;
            lstErrors.DataBind();
        }

        private void ClearForm()
        {
            hfId.Value = "0";
            txtFullName.Text = "";
            txtTitle.Text = "";
            txtDescription.Text = "";
            txtEmail.Text = "";
            txtGithubUrl.Text = "";
            txtImageUrl.Text = "";
        }
    }
}
