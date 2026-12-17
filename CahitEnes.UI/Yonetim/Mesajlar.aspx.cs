using System;
using System.Linq;
using System.Web.UI.WebControls;
using CahitEnes.Business.Concrete;

namespace CahitEnes.UI.Yonetim
{
    public partial class Mesajlar : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadList();
        }

        private void LoadList()
        {
            using (var service = new MessageService())
            {
                gvList.DataSource = service.GetAll().OrderByDescending(x => x.CreatedDate).ToList();
                gvList.DataBind();
            }
        }

        protected void gvList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Sil" && e.CommandName != "Oku")
                return;

            var id = Convert.ToInt32(e.CommandArgument);

            using (var service = new MessageService())
            {
                if (e.CommandName == "Sil")
                    service.Delete(id);
                else
                    service.MarkRead(id);
            }

            LoadList();
        }
    }
}
