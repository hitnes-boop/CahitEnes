using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using CahitEnes.Business.Concrete;
using CahitEnes.DTO.Concrete;

namespace CahitEnes.UI.Yonetim
{
    public partial class Deneyimler : System.Web.UI.Page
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
            using (var service = new ExperienceService())
            {
                gvList.DataSource = service.GetAll();
                gvList.DataBind();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            DateTime start;
            DateTime.TryParse(txtStartDate.Text, out start);

            DateTime value;
            DateTime? end = DateTime.TryParse(txtEndDate.Text, out value) ? value : (DateTime?)null;

            var dto = new ExperienceDto
            {
                Id = int.Parse(hfId.Value),
                Company = txtCompany.Text.Trim(),
                Position = txtPosition.Text.Trim(),
                StartDate = start,
                EndDate = end
            };

            using (var service = new ExperienceService())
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

            using (var service = new ExperienceService())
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
                txtCompany.Text = dto.Company;
                txtPosition.Text = dto.Position;
                txtStartDate.Text = dto.StartDate.ToString("yyyy-MM-dd");
                txtEndDate.Text = dto.EndDate.HasValue ? dto.EndDate.Value.ToString("yyyy-MM-dd") : "";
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
            txtCompany.Text = "";
            txtPosition.Text = "";
            txtStartDate.Text = "";
            txtEndDate.Text = "";
        }
    }
}
