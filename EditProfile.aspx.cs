using System;
using System.Web.UI;
using StayBuddy.Models;

namespace StayBuddy
{
    public partial class EditProfile : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            var u = Store.CurrentUser;
            if (u == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            txtName.Text = u.Name;
            txtEmail.Text = u.Email;
            txtMobile.Text = u.Mobile;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            var u = Store.CurrentUser;
            if (u == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string mobile = txtMobile.Text.Trim();

            if (name == "" || email == "")
            {
                lblMsg.CssClass = "msg";
                lblMsg.Text = "Name and email are required.";
                return;
            }

            if (Store.UserEmailExistsForOther(email, u.Id))
            {
                lblMsg.CssClass = "msg";
                lblMsg.Text = "Another account already uses this email.";
                return;
            }

            string originalEmail = u.Email;
            u.Name = name;
            u.Email = email;
            u.Mobile = mobile;

            Store.UpdateUserProfile(u, originalEmail);
            Session["User"] = u;

            lblMsg.CssClass = "msg ok";
            lblMsg.Text = "Profile updated.";
        }
    }
}
