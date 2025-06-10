using IndentMaster.Bal;
using IndentMaster.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace IndentMaster.Web.Controllers
{
    public class PurchaseController : Controller
    {
        string connectionString = @"Data Source=208.91.198.174;Initial Catalog=aaliml4n_MVC_ERP;Integrated Security=False;uid=erpmvcuser;password=Mvcerp@123";
        AssignBal bal = new AssignBal();
        public ActionResult Index()
        {
            var list = bal.GetAllIndents();
            return View(list);
        }

        [HttpGet]
        public JsonResult GetIndentDetails(int indentId)
        {
            var list = bal.GetIndentDetailsByIndentId(indentId);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult Create()
        {
            var model = new Indent
            {
                IndentNumber = GenerateIndentNumber(),
                IndentDate = DateTime.Now
            };

            return PartialView("Create", model);
        }


        [HttpGet]
        public JsonResult GetDropdownData()
        {
            var result = new
            {
                IndentTypes = bal.GetIndentTypes(),
                Departments = bal.GetDepartments(),
                Units = bal.GetUnits(),
                ItemCodes = bal.GetItemCodes()
            };

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Create(Indent model)
        {
            if (ModelState.IsValid)
            {
                int indentId = bal.SaveIndentWithDetails(model);

                if (indentId > 0)
                {

                    return RedirectToAction("Index");
                }
                else
                {
                    throw new InvalidOperationException();
                }
            }

            return View(model);
        }



        private string GenerateIndentNumber()
        {
            string prefix = "PMRSAN";
            int nextNumber = 1;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = @"
                SELECT MAX(CAST(SUBSTRING(IndentNoAutoGen, LEN(@Prefix) + 1, LEN(IndentNoAutoGen)) AS INT))
                FROM IndentMaster
                WHERE IndentNoAutoGen LIKE @Prefix + '%'";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Prefix", prefix);
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value && result != null)
                    {
                        nextNumber = Convert.ToInt32(result) + 1;
                    }
                }

                string indentNumber = prefix + nextNumber.ToString("D4");
                return indentNumber;
            }
        }






        // For Edit

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var indent = bal.GetIndentById(id);
            if (indent == null)
            {
                return HttpNotFound();
            }

            return PartialView("Edit", indent);
        }



        [HttpPost]
        public ActionResult Edit(Indent model)
        {
            bool updated = bal.UpdateIndentWithDetails(model);
            if (updated)
            {
                return RedirectToAction("Index");
            }
            else
            {
                return View(model);
            }
        }


        // Edit for grid 
        [HttpGet]
        public JsonResult GetIndentDetailByIndentDetailId(int indentid)
        {
            try
            {
                var detail = bal.GetIndentDetailByIndentDetailId(indentid);

                if (detail == null)
                {
                    return Json(new { success = false, message = "Indent detail not found." }, JsonRequestBehavior.AllowGet);
                }

                return Json(detail, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

    }
}