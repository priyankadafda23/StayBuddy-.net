using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using StayBuddy.Models;

namespace StayBuddy.Admin
{
    public partial class ManageUsers : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                BindUsers();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindUsers();
        }

        protected void btnNewUser_Click(object sender, EventArgs e)
        {
            hfUserId.Value = "0";
            litFormTitle.Text = "Add New User";
            litPasswordLabel.Text = "PASSWORD";
            btnSaveUser.Text = "Save User";
            txtUserName.Text = "";
            txtUserEmail.Text = "";
            txtUserMobile.Text = "";
            txtUserPassword.Text = "";
            lblUserMsg.Text = "";
            pnlUserForm.Visible = true;
        }

        protected void btnCancelUser_Click(object sender, EventArgs e)
        {
            pnlUserForm.Visible = false;
            lblUserMsg.Text = "";
        }

        protected void btnSaveUser_Click(object sender, EventArgs e)
        {
            int userId;
            int.TryParse(hfUserId.Value, out userId);

            string name = txtUserName.Text.Trim();
            string email = txtUserEmail.Text.Trim();
            string mobile = txtUserMobile.Text.Trim();
            string password = txtUserPassword.Text;

            if (name == "" || email == "")
            {
                lblUserMsg.Text = "Name and email are required.";
                return;
            }

            if (Store.UserEmailExistsForOther(email, userId))
            {
                lblUserMsg.Text = "This email is already registered.";
                return;
            }

            if (userId == 0)
            {
                if (password.Length < 6)
                {
                    lblUserMsg.Text = "Password must be at least 6 characters.";
                    return;
                }

                Store.AddUser(new AppUser
                {
                    Name = name,
                    Email = email,
                    Mobile = mobile,
                    Password = password
                });
            }
            else
            {
                var existing = Store.GetUserById(userId);
                if (existing == null)
                {
                    lblUserMsg.Text = "User not found.";
                    return;
                }

                string origEmail = existing.Email;
                existing.Name = name;
                existing.Email = email;
                existing.Mobile = mobile;

                Store.UpdateUserProfile(existing, origEmail);

                if (password != "")
                {
                    if (password.Length < 6)
                    {
                        lblUserMsg.Text = "New password must be at least 6 characters.";
                        return;
                    }
                    Store.UpdateUserPassword(existing.Id, existing.Email, password);
                }

                if (Store.CurrentAdmin != null && Store.CurrentAdmin.Id == existing.Id)
                {
                    Store.CurrentAdmin.Name = existing.Name;
                    Store.CurrentAdmin.Email = existing.Email;
                    Store.CurrentAdmin.Mobile = existing.Mobile;
                }
            }

            pnlUserForm.Visible = false;
            lblUserMsg.Text = "";
            BindUsers();
        }

        private void BindUsers()
        {
            string search = txtSearch.Text.Trim();

            var users = Store.Users.FindAll(u =>
                search == "" ||
                u.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                u.Email.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);

            rptUsers.DataSource = users;
            rptUsers.DataBind();
        }

        protected void rptUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id;
            if (!int.TryParse((string)e.CommandArgument, out id))
                return;

            if (e.CommandName == "editUser")
            {
                var u = Store.GetUserById(id);
                if (u == null) return;

                hfUserId.Value = u.Id.ToString();
                litFormTitle.Text = "Edit User";
                litPasswordLabel.Text = "NEW PASSWORD (OPTIONAL)";
                btnSaveUser.Text = "Update User";
                txtUserName.Text = u.Name;
                txtUserEmail.Text = u.Email;
                txtUserMobile.Text = u.Mobile;
                txtUserPassword.Text = "";
                lblUserMsg.Text = "";
                pnlUserForm.Visible = true;
            }
            else if (e.CommandName == "del")
            {
                if (Store.CurrentAdmin != null && Store.CurrentAdmin.Id == id)
                {
                    lblUserMsg.Text = "Cannot delete the currently logged-in admin account.";
                    return;
                }

                Store.DeleteUserById(id);
                BindUsers();
            }
        }
    }
}
