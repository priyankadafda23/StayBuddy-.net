using System;
using System.Web.UI;
using StayBuddy.Models;

namespace StayBuddy.Admin
{
    public partial class ResetPassword : Page
    {
        protected void btnReset_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string newPassword = txtNewPassword.Text;

            if (email == "" || newPassword == "")
            {
                lblMsg.CssClass = "msg";
                lblMsg.Text = "Please enter email and new password.";
                return;
            }

            var admin = Store.Admin;
            if (!email.Equals(admin.Email, StringComparison.OrdinalIgnoreCase))
            {
                lblMsg.CssClass = "msg";
                lblMsg.Text = "No admin account found with that email.";
                return;
            }

            if (newPassword.Length < 6)
            {
                lblMsg.CssClass = "msg";
                lblMsg.Text = "New password must contain at least 6 characters.";
                return;
            }

            Store.UpdateUserPassword(admin.Id, admin.Email, newPassword);
            if (Store.CurrentAdmin != null)
                Store.CurrentAdmin.Password = newPassword;

            lblMsg.CssClass = "msg ok";
            lblMsg.Text = "Password reset successfully. You can now login.";

            txtEmail.Text = "";
            txtNewPassword.Text = "";
        }
    }
}
