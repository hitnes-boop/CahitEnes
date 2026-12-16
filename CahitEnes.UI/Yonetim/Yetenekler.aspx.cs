using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using CahitEnes.Business.Concrete;
using CahitEnes.DTO.Concrete;

namespace CahitEnes.UI.Yonetim
{
    public partial class Yetenekler : System.Web.UI.Page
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
            using (var service = new SkillService())
            {
                gvList.DataSource = service.GetAll();
                gvList.DataBind();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int number;
            if (!int.TryParse(txtLevel.Text, out number))
                number = -1;    // geçersiz sayı doğrulamaya takılır

            var dto = new SkillDto
            {
                Id = int.Parse(hfId.Value),
                Name = txtName.Text.Trim(),
                Level = number
            };

            using (var service = new SkillService())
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

            using (var service = new SkillService())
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
                txtLevel.Text = dto.Level.ToString();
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
            txtLevel.Text = "";
        }
    }
}
