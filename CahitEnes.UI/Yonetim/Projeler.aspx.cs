using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using CahitEnes.Business.Concrete;
using CahitEnes.DTO.Concrete;

namespace CahitEnes.UI.Yonetim
{
    public partial class Projeler : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCategories();
                LoadList();
            }
        }

        private void LoadCategories()
        {
            using (var service = new CategoryService())
            {
                ddlCategoryId.DataSource = service.GetAll();
                ddlCategoryId.DataTextField = "Name";
                ddlCategoryId.DataValueField = "Id";
                ddlCategoryId.DataBind();
                ddlCategoryId.Items.Insert(0, new ListItem("Kategori seçin", "0"));
            }
        }

        private void LoadList()
        {
            using (var service = new ProjectService())
            {
                gvList.DataSource = service.GetAll();
                gvList.DataBind();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            var dto = new ProjectDto
            {
                Id = int.Parse(hfId.Value),
                Title = txtTitle.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                GithubUrl = txtGithubUrl.Text.Trim(),
                ImageUrl = txtImageUrl.Text.Trim(),
                CategoryId = int.Parse(ddlCategoryId.SelectedValue)
            };

            using (var service = new ProjectService())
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

            using (var service = new ProjectService())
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
                txtTitle.Text = dto.Title;
                txtDescription.Text = dto.Description;
                txtGithubUrl.Text = dto.GithubUrl;
                txtImageUrl.Text = dto.ImageUrl;
                ddlCategoryId.SelectedValue = dto.CategoryId.ToString();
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
            txtTitle.Text = "";
            txtDescription.Text = "";
            txtGithubUrl.Text = "";
            txtImageUrl.Text = "";
            ddlCategoryId.SelectedIndex = 0;
        }
    }
}
