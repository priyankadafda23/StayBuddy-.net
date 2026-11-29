using System;
using System.Linq;
using System.Web.UI;
using StayBuddy.Models;

namespace StayBuddy
{
    public partial class Default : Page
    {
        protected string Cls(string c)
        {
            return string.Equals(Request.QueryString["category"], c, StringComparison.OrdinalIgnoreCase) ? "on" : "";
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string c = Request.QueryString["category"];
            rptStays.DataSource = Store.Stays
                .Where(s => string.IsNullOrEmpty(c) || s.Category.Equals(c, StringComparison.OrdinalIgnoreCase))
                .ToList();
            rptStays.DataBind();
        }
    }
}
