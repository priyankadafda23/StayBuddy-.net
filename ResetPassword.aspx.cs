using System;
using System.Web.UI;
using StayBuddy.Models;

namespace StayBuddy
{
    public partial class ResetPassword : Page
    {
        bool IsAdmin { get { return Request.QueryString["admin"] == "1"; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsAdmin)
                lnkBack.NavigateUrl = "~/Admin/AdminLogin.aspx";
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            if (email == "")
            {
                lblMsg.CssClass = "msg";
                lblMsg.Text = "Please enter your registered email.";
                return;
            }

            if (txtNew.Text.Length < 6)
            {
                lblMsg.CssClass = "msg";
                lblMsg.Text = "New password must be at least 6 characters.";
                return;
            }

            AppUser u = IsAdmin
                ? (email.Equals(Store.Admin.Email, StringComparison.OrdinalIgnoreCase) ? Store.Admin : null)
                : Store.GetUserByEmail(email);

            if (u == null)
            {
                lblMsg.CssClass = "msg";
                lblMsg.Text = "No account found with that email.";
                return;
            }

            Store.UpdateUserPassword(u.Id, u.Email, txtNew.Text);
            if (Store.CurrentUser != null && Store.CurrentUser.Id == u.Id)
                Store.CurrentUser.Password = txtNew.Text;

            lblMsg.CssClass = "msg ok";
            lblMsg.Text = "Password updated. You can log in now.";
            txtEmail.Text = "";
            txtNew.Text = "";
        }
    }
}
