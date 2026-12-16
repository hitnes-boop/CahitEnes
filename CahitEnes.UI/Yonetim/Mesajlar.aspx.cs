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
            if (e.CommandName != "Sil")
                return;

            using (var service = new MessageService())
            {
                service.Delete(Convert.ToInt32(e.CommandArgument));
            }

            LoadList();
        }
    }
}
