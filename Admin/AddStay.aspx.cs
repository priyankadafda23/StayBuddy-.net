using System;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using StayBuddy.Models;

namespace StayBuddy.Admin
{
    public partial class AddStay : Page
    {
        private int EditStayId
        {
            get
            {
                int id;
                return int.TryParse(Request.QueryString["id"], out id) && id > 0 ? id : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack || EditStayId == 0)
                return;

            var stay = Store.GetStayById(EditStayId);
            if (stay == null)
            {
                Response.Redirect("~/Admin/ManageStays.aspx");
                return;
            }

            Page.Title = "Edit Stay Details";
            litHeading.Text = "Edit Stay Information";
            btnPublish.Text = "Update Stay";

            txtName.Text = stay.Name;
            txtContact.Text = stay.Contact;
            txtAddress.Text = stay.Address;
            txtOccupancy.Text = stay.Occupancy;
            txtPrice.Text = stay.Price.ToString();

            SelectValue(ddlCategory, stay.Category);
            SelectValue(ddlRooms, stay.Rooms);
            SelectValue(rblGender, stay.Gender);
            SelectValue(rblMeals, stay.Meals);
        }

        protected void btnPublish_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string contact = txtContact.Text.Trim();
            string address = txtAddress.Text.Trim();
            string occupancy = txtOccupancy.Text.Trim();

            int price;
            if (name == "" || address == "" || contact == "" || !int.TryParse(txtPrice.Text, out price) || price <= 0)
            {
                lblMsg.Text = "Stay name, address, contact, and a valid price are required.";
                return;
            }

            string uploadedImage = null;
            if (fileThumb.HasFile)
            {
                string ext = Path.GetExtension(fileThumb.FileName).ToLowerInvariant();
                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
                {
                    lblMsg.Text = "Only JPG and PNG images are allowed.";
                    return;
                }
                if (fileThumb.PostedFile.ContentLength > 5 * 1024 * 1024)
                {
                    lblMsg.Text = "Image size must be 5 MB or less.";
                    return;
                }

                Directory.CreateDirectory(Server.MapPath("~/Content/images/uploads"));
                string fn = Guid.NewGuid().ToString("N") + ext;
                fileThumb.SaveAs(Server.MapPath("~/Content/images/uploads/" + fn));
                uploadedImage = "uploads/" + fn;
            }

            var stay = new Stay
            {
                Id = EditStayId,
                Name = name,
                Contact = contact,
                Address = address,
                Category = ddlCategory.SelectedValue,
                Rooms = ddlRooms.SelectedValue,
                Occupancy = occupancy == "" ? "Standard sharing" : occupancy,
                Price = price,
                Gender = rblGender.SelectedValue,
                Meals = rblMeals.SelectedValue,
                Image = uploadedImage ?? "rooms/rr.png"
            };

            if (EditStayId > 0)
                Store.UpdateStay(stay, uploadedImage != null);
            else
                Store.AddStay(stay);

            Response.Redirect("~/Admin/ManageStays.aspx");
        }

        private static void SelectValue(ListControl control, string value)
        {
            if (string.IsNullOrEmpty(value))
                return;

            var item = control.Items.FindByValue(value) ?? control.Items.FindByText(value);
            if (item == null)
            {
                item = new ListItem(value, value);
                control.Items.Add(item);
            }
            control.ClearSelection();
            item.Selected = true;
        }
    }
}
