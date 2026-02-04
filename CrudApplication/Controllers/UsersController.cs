using CrudApplication.DAL;
using CrudApplication.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CrudApplication.Controllers
{
    [Authorize]
    public class UsersController : Controller
    {
        public ActionResult Index()
        {
            List<User> users = new List<User>();

            using (SqlConnection con = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllUsers", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    users.Add(new User
                    {
                        Id = (int)dr["Id"],
                        Username = dr["Username"].ToString(),
                        Email = dr["Email"].ToString(),
                        Mobile = dr["Mobile"].ToString(),
                        Country = dr["Country"].ToString(),
                        ProfileImage = dr["ProfileImage"].ToString()
                    });
                }
            }
            return View(users);
        }

        public ActionResult Create() => View();

        [HttpPost]
        public ActionResult Create(User user, HttpPostedFileBase image)
        {
            if (!ModelState.IsValid)
                return View(user);

            string imgPath = "";

            if (image != null && image.ContentLength > 0)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(image.FileName);
                string uploadPath = Server.MapPath("~/Uploads");

                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                string fullPath = Path.Combine(uploadPath, fileName);
                image.SaveAs(fullPath);

                imgPath = "/Uploads/" + fileName;
            }

            using (SqlConnection con = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_InsertUser", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Username", user.Username);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@Mobile", user.Mobile);
                cmd.Parameters.AddWithValue("@Country", user.Country);
                cmd.Parameters.AddWithValue("@ProfileImage", imgPath);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            using (SqlConnection con = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_DeleteUser", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            User user = null;

            using (SqlConnection con = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_GetUserById", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    user = new User
                    {
                        Id = (int)dr["Id"],
                        Username = dr["Username"].ToString(),
                        Email = dr["Email"].ToString(),
                        Mobile = dr["Mobile"].ToString(),
                        Country = dr["Country"].ToString(),
                        ProfileImage = dr["ProfileImage"].ToString()
                    };
                }
            }

            return View(user);
        }

        [HttpPost]
        public ActionResult Edit(User user, HttpPostedFileBase image)
        {
            if (!ModelState.IsValid)
                return View(user);

            string imgPath = user.ProfileImage; // keep old image

            if (image != null && image.ContentLength > 0)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(image.FileName);
                string uploadPath = Server.MapPath("~/Uploads");

                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                string fullPath = Path.Combine(uploadPath, fileName);
                image.SaveAs(fullPath);

                imgPath = "/Uploads/" + fileName;
            }

            using (SqlConnection con = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateUser", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", user.Id);
                cmd.Parameters.AddWithValue("@Username", user.Username);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@Mobile", user.Mobile);
                cmd.Parameters.AddWithValue("@Country", user.Country);
                cmd.Parameters.AddWithValue("@ProfileImage", imgPath);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
    }
}