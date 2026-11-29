using System;
using System.Web.UI;
using StayBuddy.Models;

namespace StayBuddy.Admin
{
    public partial class AdminEditProfile : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            var admin = Store.CurrentAdmin;
            if (admin == null)
            {
                Response.Redirect("~/Admin/AdminLogin.aspx");
                return;
            }

            txtName.Text = admin.Name;
            txtEmail.Text = admin.Email;
            txtMobile.Text = admin.Mobile;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            var admin = Store.CurrentAdmin;
            if (admin == null)
            {
                Response.Redirect("~/Admin/AdminLogin.aspx");
                return;
            }

            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string mobile = txtMobile.Text.Trim();

            if (name == "" || email == "")
            {
                lblMsg.Text = "Name and email are required.";
                return;
            }

            string originalEmail = admin.Email;
            admin.Name = name;
            admin.Email = email;
            admin.Mobile = mobile;

            Store.UpdateUserProfile(admin, originalEmail);
            Session["Admin"] = admin;

            lblMsg.Text = "Profile updated successfully.";
        }
    }
}
