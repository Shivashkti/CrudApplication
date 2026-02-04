using CrudApplication.DAL;
using CrudApplication.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CrudApplication.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.TotalUsers = GetTotalUsers();
            ViewBag.LastUsers = GetLastUsers();
            return View();
        }

        int GetTotalUsers()
        {
            using (SqlConnection con = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_GetTotalUsers", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        List<User> GetLastUsers()
        {
            List<User> list = new List<User>();
            using (SqlConnection con = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_GetLastFiveUsers", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new User
                    {
                        Username = dr["Username"].ToString(),
                        Email = dr["Email"].ToString(),
                        Mobile = dr["Mobile"].ToString(),
                        Country = dr["Country"].ToString(),
                        ProfileImage = dr["ProfileImage"].ToString()
                    });
                }
            }
            return list;
        }
    }
}