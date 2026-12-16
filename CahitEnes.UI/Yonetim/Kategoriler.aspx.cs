using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using CahitEnes.Business.Concrete;
using CahitEnes.DTO.Concrete;

namespace CahitEnes.UI.Yonetim
{
    public partial class Kategoriler : System.Web.UI.Page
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
            using (var service = new CategoryService())
            {
                gvList.DataSource = service.GetAll();
                gvList.DataBind();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            var dto = new CategoryDto
            {
                Id = int.Parse(hfId.Value),
                Name = txtName.Text.Trim()
            };

            using (var service = new CategoryService())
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

            using (var service = new CategoryService())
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
                txtName.Text = dto.Name;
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
            txtName.Text = "";
        }
    }
}
