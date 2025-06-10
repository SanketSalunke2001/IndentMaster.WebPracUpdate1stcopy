using IndentMaster.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace IndentMaster.Web.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    [RoutePrefix("api/ItemMaster")]
    public class ItemMasterController : ApiController
    {
        string connectionString = @"Data Source=208.91.198.174;Initial Catalog=aaliml4n_MVC_ERP;Integrated Security=False;uid=erpmvcuser;password=Mvcerp@123";

        [HttpGet]
        [Route("GetItemById/{id}")]

        public ItemMaster GetItemById(int id)
        {
            // Replace with actual ADO.NET logic or EF query
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT ItemName,ItemCode, Specification, DrawingNo FROM ItemMaster WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new ItemMaster
                    {
                        ItemName = reader["ItemName"].ToString(),
                        ItemCode = reader["ItemCode"].ToString(),
                        Specification = reader["Specification"].ToString(),
                        DrawingNo = reader["DrawingNo"].ToString()
                    };
                }
            }
            return null;
        }
    }
}
