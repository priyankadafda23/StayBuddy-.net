using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;

namespace StayBuddy.Models
{
    public class Stay
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Category { get; set; }
        public string Gender { get; set; }
        public string Occupancy { get; set; }
        public string Rooms { get; set; }
        public string Meals { get; set; }
        public int Price { get; set; }
        public string Contact { get; set; }
        public string Image { get; set; }
    }

    public class AppUser
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Password { get; set; }
    }

    public static class Store
    {
        private const string AdminEmail = "admin@staybuddy.com";

        private static string ConnStr
        {
            get { return ConfigurationManager.ConnectionStrings["StayBuddyDb"].ConnectionString; }
        }

        private static string ResolveImagePath(object imgVal)
        {
            if (imgVal == null || imgVal == DBNull.Value)
                return "~/Content/images/rooms/rr.png";

            byte[] bytes = imgVal as byte[];
            if (bytes == null || bytes.Length == 0)
                return "~/Content/images/rooms/rr.png";

            // Support raw image binaries if uploaded directly to the image column
            if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xD8)
                return "data:image/jpeg;base64," + Convert.ToBase64String(bytes);
            if (bytes.Length >= 4 && bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47)
                return "data:image/png;base64," + Convert.ToBase64String(bytes);

            string rel = Encoding.UTF8.GetString(bytes).Trim().Replace('\\', '/').TrimStart('/');
            if (string.IsNullOrEmpty(rel))
                return "~/Content/images/rooms/rr.png";
            if (rel.StartsWith("~/", StringComparison.Ordinal))
                return rel;
            if (rel.StartsWith("Content/", StringComparison.OrdinalIgnoreCase))
                return "~/" + rel;
            return "~/Content/images/" + rel;
        }

        public static string ResolveImageUrl(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath))
                return VirtualPathUtility.ToAbsolute("~/Content/images/rooms/rr.png");
            if (imagePath.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
                return imagePath;
            return VirtualPathUtility.ToAbsolute(imagePath);
        }

        private static Stay ReadStay(SqlDataReader r)
        {
            return new Stay
            {
                Id = Convert.ToInt32(r["id"]),
                Name = r["name"].ToString().Trim(),
                Address = r["address"].ToString().Trim(),
                Category = r["category"].ToString().Trim(),
                Gender = r["gender"].ToString().Trim(),
                Occupancy = r["occupancy"].ToString().Trim(),
                Meals = r["meals"].ToString().Trim(),
                Rooms = r["rooms"].ToString().Trim(),
                Price = Convert.ToInt32(r["price"]),
                Contact = r["contact"].ToString().Trim(),
                Image = ResolveImagePath(r["img"])
            };
        }

        private static AppUser ReadUser(SqlDataReader r)
        {
            return new AppUser
            {
                Id = Convert.ToInt32(r["Id"]),
                Name = r["name"].ToString().Trim(),
                Email = r["email"].ToString().Trim(),
                Mobile = r["mobile"] == DBNull.Value ? "" : r["mobile"].ToString().Trim(),
                Password = r["password"].ToString()
            };
        }

        public static List<Stay> Stays
        {
            get
            {
                var list = new List<Stay>();
                using (var conn = new SqlConnection(ConnStr))
                using (var cmd = new SqlCommand(
                    "SELECT id, name, address, category, gender, occupancy, meals, rooms, price, contact, img FROM Stays ORDER BY id", conn))
                {
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            list.Add(ReadStay(r));
                    }
                }
                return list;
            }
        }

        public static List<AppUser> Users
        {
            get
            {
                var list = new List<AppUser>();
                using (var conn = new SqlConnection(ConnStr))
                using (var cmd = new SqlCommand(
                    "SELECT Id, name, email, mobile, password FROM Users ORDER BY Id", conn))
                {
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            list.Add(ReadUser(r));
                    }
                }
                return list;
            }
        }

        public static AppUser Admin
        {
            get
            {
                using (var conn = new SqlConnection(ConnStr))
                using (var cmd = new SqlCommand(
                    "SELECT TOP 1 Id, name, email, mobile, password FROM Users WHERE LOWER(email) = LOWER(@email)", conn))
                {
                    cmd.Parameters.AddWithValue("@email", AdminEmail);
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                            return ReadUser(r);
                    }
                }
                return new AppUser
                {
                    Name = "Darshan Parmar",
                    Email = AdminEmail,
                    Mobile = "+91 93127 46912",
                    Password = "Admin@123"
                };
            }
        }

        private static void BindStayParams(SqlCommand cmd, Stay s)
        {
            cmd.Parameters.AddWithValue("@name", s.Name ?? "");
            cmd.Parameters.AddWithValue("@address", s.Address ?? "");
            cmd.Parameters.AddWithValue("@category", string.IsNullOrEmpty(s.Category) ? "PG" : s.Category);
            cmd.Parameters.AddWithValue("@gender", s.Gender ?? "");
            cmd.Parameters.AddWithValue("@occupancy", s.Occupancy ?? "");
            cmd.Parameters.AddWithValue("@meals", s.Meals ?? "");
            cmd.Parameters.AddWithValue("@rooms", s.Rooms ?? "");
            cmd.Parameters.AddWithValue("@price", s.Price);
            cmd.Parameters.AddWithValue("@contact", s.Contact ?? "");
        }

        public static Stay GetStayById(int id)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "SELECT TOP 1 id, name, address, category, gender, occupancy, meals, rooms, price, contact, img FROM Stays WHERE id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                        return ReadStay(r);
                }
            }
            return null;
        }

        public static void AddStay(Stay s)
        {
            byte[] imgBytes = Encoding.UTF8.GetBytes(string.IsNullOrEmpty(s.Image) ? "rooms/rr.png" : s.Image);
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "INSERT INTO Stays (name, address, category, gender, occupancy, meals, rooms, price, contact, img) " +
                "VALUES (@name, @address, @category, @gender, @occupancy, @meals, @rooms, @price, @contact, @img)", conn))
            {
                BindStayParams(cmd, s);
                cmd.Parameters.Add("@img", SqlDbType.Image, imgBytes.Length).Value = imgBytes;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void UpdateStay(Stay s, bool updateImage)
        {
            string sql = updateImage
                ? "UPDATE Stays SET name = @name, address = @address, category = @category, gender = @gender, occupancy = @occupancy, meals = @meals, rooms = @rooms, price = @price, contact = @contact, img = @img WHERE id = @id"
                : "UPDATE Stays SET name = @name, address = @address, category = @category, gender = @gender, occupancy = @occupancy, meals = @meals, rooms = @rooms, price = @price, contact = @contact WHERE id = @id";

            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                BindStayParams(cmd, s);
                cmd.Parameters.AddWithValue("@id", s.Id);
                if (updateImage)
                {
                    byte[] imgBytes = Encoding.UTF8.GetBytes(string.IsNullOrEmpty(s.Image) ? "rooms/rr.png" : s.Image);
                    cmd.Parameters.Add("@img", SqlDbType.Image, imgBytes.Length).Value = imgBytes;
                }
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteStay(int id)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand("DELETE FROM Stays WHERE id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static AppUser GetUserById(int id)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "SELECT TOP 1 Id, name, email, mobile, password FROM Users WHERE Id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                        return ReadUser(r);
                }
            }
            return null;
        }

        public static AppUser GetUserByEmail(string email)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "SELECT TOP 1 Id, name, email, mobile, password FROM Users WHERE LOWER(email) = LOWER(@email)", conn))
            {
                cmd.Parameters.AddWithValue("@email", email ?? "");
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                        return ReadUser(r);
                }
            }
            return null;
        }

        public static bool UserEmailExists(string email)
        {
            return UserEmailExistsForOther(email, 0);
        }

        public static bool UserEmailExistsForOther(string email, int excludeId)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                excludeId > 0
                    ? "SELECT COUNT(1) FROM Users WHERE LOWER(email) = LOWER(@email) AND Id <> @id"
                    : "SELECT COUNT(1) FROM Users WHERE LOWER(email) = LOWER(@email)", conn))
            {
                cmd.Parameters.AddWithValue("@email", email ?? "");
                if (excludeId > 0)
                    cmd.Parameters.AddWithValue("@id", excludeId);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public static AppUser AuthenticateUser(string email, string password)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "SELECT TOP 1 Id, name, email, mobile, password FROM Users WHERE LOWER(email) = LOWER(@email) AND password = @password", conn))
            {
                cmd.Parameters.AddWithValue("@email", email ?? "");
                cmd.Parameters.AddWithValue("@password", password ?? "");
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                        return ReadUser(r);
                }
            }
            return null;
        }

        public static AppUser FindUserByPassword(string password)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "SELECT TOP 1 Id, name, email, mobile, password FROM Users WHERE password = @password", conn))
            {
                cmd.Parameters.AddWithValue("@password", password ?? "");
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                        return ReadUser(r);
                }
            }
            return null;
        }

        public static void AddUser(AppUser u)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "INSERT INTO Users (name, email, mobile, password) VALUES (@name, @email, @mobile, @password)", conn))
            {
                cmd.Parameters.AddWithValue("@name", u.Name ?? "");
                cmd.Parameters.AddWithValue("@email", u.Email ?? "");
                cmd.Parameters.AddWithValue("@mobile", string.IsNullOrEmpty(u.Mobile) ? (object)DBNull.Value : u.Mobile);
                cmd.Parameters.AddWithValue("@password", u.Password ?? "");
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteUserByEmail(string email)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand("DELETE FROM Users WHERE LOWER(email) = LOWER(@email)", conn))
            {
                cmd.Parameters.AddWithValue("@email", email ?? "");
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteUserById(int id)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand("DELETE FROM Users WHERE Id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void UpdateUserProfile(AppUser u, string originalEmail)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                u.Id > 0
                    ? "UPDATE Users SET name = @name, email = @email, mobile = @mobile WHERE Id = @id"
                    : "UPDATE Users SET name = @name, email = @email, mobile = @mobile WHERE LOWER(email) = LOWER(@origEmail)", conn))
            {
                cmd.Parameters.AddWithValue("@name", u.Name ?? "");
                cmd.Parameters.AddWithValue("@email", u.Email ?? "");
                cmd.Parameters.AddWithValue("@mobile", string.IsNullOrEmpty(u.Mobile) ? (object)DBNull.Value : u.Mobile);
                if (u.Id > 0)
                    cmd.Parameters.AddWithValue("@id", u.Id);
                else
                    cmd.Parameters.AddWithValue("@origEmail", originalEmail ?? "");
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void UpdateUserPassword(int id, string email, string newPassword)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                id > 0
                    ? "UPDATE Users SET password = @password WHERE Id = @id"
                    : "UPDATE Users SET password = @password WHERE LOWER(email) = LOWER(@email)", conn))
            {
                cmd.Parameters.AddWithValue("@password", newPassword ?? "");
                if (id > 0)
                    cmd.Parameters.AddWithValue("@id", id);
                else
                    cmd.Parameters.AddWithValue("@email", email ?? "");
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static AppUser CurrentUser
        {
            get { return HttpContext.Current.Session["User"] as AppUser; }
        }

        public static AppUser CurrentAdmin
        {
            get { return HttpContext.Current.Session["Admin"] as AppUser; }
        }

        public static HashSet<int> Saved
        {
            get
            {
                var s = HttpContext.Current.Session;
                var h = s["Saved"] as HashSet<int>;
                if (h == null)
                {
                    h = new HashSet<int> { 2, 5 };
                    s["Saved"] = h;
                }
                return h;
            }
        }

        static string E(string x)
        {
            return HttpUtility.HtmlEncode(x);
        }

        public static string Card(Stay s)
        {
            var url = HttpContext.Current.Request.Url;
            var q = HttpUtility.ParseQueryString(url.Query);
            q.Remove("toggle");
            q["toggle"] = s.Id.ToString();
            bool on = Saved.Contains(s.Id);
            string imgSrc = ResolveImageUrl(s.Image);

            return "<div class=\"card\"><div class=\"img\" style=\"background-image:url('" + imgSrc + "')\"><span class=\"tag\">" + E(s.Category) + "</span><span class=\"tag g\">" + E(s.Gender) + "</span>"
                 + "<a class=\"heart" + (on ? " on" : "") + "\" href=\"" + url.AbsolutePath + "?" + q + "\" style=\"text-align:center;line-height:26px\">" + (on ? "&#9829;" : "&#9825;") + "</a></div>"
                 + "<div class=\"cb\"><h4>" + E(s.Name) + "</h4><small class=\"muted\">" + E(s.Address) + "</small><ul><li>&#128100; " + E(s.Occupancy) + "</li><li>&#127869; " + E(s.Meals) + "</li><li>&#9679; " + E(s.Rooms) + "</li></ul>"
                 + "<div style=\"display:flex;justify-content:space-between;align-items:flex-end;gap:8px\"><div><small class=\"muted\">Contact Owner</small><br/><b>" + E(s.Contact) + "</b></div><b>&#8377;" + s.Price.ToString("N0") + "/mo</b></div></div></div>";
        }
    }
}
