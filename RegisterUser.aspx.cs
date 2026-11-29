using System;
using System.Web.UI;
using StayBuddy.Models;

namespace StayBuddy
{
    public partial class Register : Page
    {
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string mobile = txtMobile.Text.Trim();
            string password = txtPassword.Text;

            if (name == "" || email == "" || password == "")
            {
                lblMsg.Text = "Please fill all fields.";
                return;
            }

            if (password != txtConfirm.Text)
            {
                lblMsg.Text = "Passwords do not match.";
                return;
            }

            if (Store.UserEmailExists(email))
            {
                lblMsg.Text = "Email already registered.";
                return;
            }

            Store.AddUser(new AppUser
            {
                Name = name,
                Email = email,
                Mobile = mobile,
                Password = password
            });

            Response.Redirect("~/Login.aspx");
        }
    }
}
