using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using StayBuddy.Models;

namespace StayBuddy.Admin
{
    public partial class ManageStays : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                BindStays();
        }

        protected void Filter_Changed(object sender, EventArgs e)
        {
            BindStays();
        }

        private void BindStays()
        {
            var stays = Store.Stays.AsEnumerable();
            string search = txtFilter.Text.Trim();

            if (search != "")
            {
                stays = stays.Where(s =>
                    s.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    s.Address.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            if (ddlCategory.SelectedValue != "")
            {
                string cat = ddlCategory.SelectedValue;
                stays = stays.Where(s => s.Category.Equals(cat, StringComparison.OrdinalIgnoreCase));
            }

            rptStays.DataSource = stays.ToList();
            rptStays.DataBind();
        }

        protected void rptStays_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "del")
            {
                int id;
                if (int.TryParse((string)e.CommandArgument, out id))
                    Store.DeleteStay(id);

                BindStays();
            }
        }
    }
}
