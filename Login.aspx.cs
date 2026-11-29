using System;
using System.Web.UI;
using StayBuddy.Models;

namespace StayBuddy
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            var u = Store.AuthenticateUser(txtEmail.Text.Trim(), txtPassword.Text);
            if (u == null)
            {
                lblMsg.Text = "Invalid email or password.";
                return;
            }

            Session["User"] = u;
            Response.Redirect("~/Default.aspx");
        }
    }
}
