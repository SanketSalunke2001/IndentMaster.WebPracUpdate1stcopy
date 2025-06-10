using IndentMaster.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace IndentMaster.Dal
{
    public class AssignDal
    {
        private readonly string connectionString = @"Data Source=208.91.198.174;Initial Catalog=aaliml4n_MVC_ERP;Integrated Security=False;uid=erpmvcuser;password=Mvcerp@123";

        public List<Indent> GetAllIndents()
        {
            var list = new List<Indent>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_Oct_IndentList", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Indent
                        {
                            IndentID = Convert.ToInt32(reader["IndentId"]),
                            IndentNumber = reader["IndentNoAutoGen"]?.ToString(),
                            Note = reader["Note"]?.ToString(),
                            Remark = reader["Remark"]?.ToString(),
                            FinancialYear = reader["FinancialYearId"] as int? ?? 2025,
                            ItemType = reader["ItemType"]?.ToString(),

                        });
                    }
                }
            }

            return list;
        }

        public List<IndentDetail> GetIndentDetailsByIndentId(int indentId)
        {
            var list = new List<IndentDetail>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("GetIndetDetailsByIndentID", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IndentId", indentId);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    foreach (DataRow row in dt.Rows)
                    {
                        list.Add(new IndentDetail
                        {
                            IndentDetailId = row["IndentDetailId"] != DBNull.Value ? Convert.ToInt32(row["IndentDetailId"]) : 0,
                            ItemCode = row["ItemCode"] != DBNull.Value ? row["ItemCode"].ToString() : null,
                            Description = row["Description"] != DBNull.Value ? row["Description"].ToString() : null,
                            Specification = row["Specification"] != DBNull.Value ? row["Specification"].ToString() : null,
                            DrawingNo = row["DrawingNo"] != DBNull.Value ? row["DrawingNo"].ToString() : null,
                            Purpose = row["Purpose"] != DBNull.Value ? row["Purpose"].ToString() : null,
                            CurrentStock = row["CurrentStock"] != DBNull.Value ? Convert.ToInt32(row["CurrentStock"]) : 0,
                            RequiredDate = row["RequiredDate"] != DBNull.Value ? Convert.ToDateTime(row["RequiredDate"]) : DateTime.MinValue,
                            Quantity = row["ToOrderQuantity"] != DBNull.Value ? Convert.ToDecimal(row["ToOrderQuantity"]) : 0m,
                            Unit = row["ToOrderUnit"] != DBNull.Value ? row["ToOrderUnit"].ToString() : null,
                            Rate = row["Rate"] != DBNull.Value ? Convert.ToDecimal(row["Rate"]) : 0m,
                            Amount = row["Amount"] != DBNull.Value ? Convert.ToDecimal(row["Amount"]) : 0m,
                            DepartmentId = row["DepartmentId"] != DBNull.Value ? Convert.ToInt32(row["DepartmentId"]) : 0,
                            RequiredQuantity = row["ToOrderQuantity"] != DBNull.Value ? Convert.ToDecimal(row["ToOrderQuantity"]) : 0m,
                            QuantityUnit = row["ToOrderUnit"]?.ToString(),

                        });
                    }
                }
            }

            return list;
        }

        public List<IndentType> GetIndentTypes()
        {
            var list = new List<IndentType>();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("BindIndentType", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new IndentType
                        {
                            IndentTypeId = Convert.ToInt32(reader["IndentTypeId"]),
                            IndentTypeName = reader["IndentType"].ToString()
                        });
                    }
                }
            }

            return list;
        }

        public List<Department> GetDepartments()
        {
            var list = new List<Department>();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("BindDepartment", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Department
                        {
                            Deptid = Convert.ToInt32(reader["did"]),
                            Deptname = reader["dname"].ToString()
                        });
                    }
                }
            }

            return list;
        }
        public List<Unit> GetUnits()
        {
            var list = new List<Unit>();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("GetAllUnitMaster", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Unit
                        {
                            UnitId = Convert.ToInt32(reader["UnitId"]),
                            UnitName = reader["UnitName"].ToString()
                        });
                    }
                }
            }

            return list;
        }
        public int SaveIndentMaster(Indent model)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("Save_IndentMaster", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IndentNoAutoGen", model.IndentNumber);
                cmd.Parameters.AddWithValue("@IndentDate", model.IndentDate);
                cmd.Parameters.AddWithValue("@IndentTypeId", Convert.ToInt32(model.IndentTypeId));
                cmd.Parameters.AddWithValue("@IndentTime", model.Time.ToString(@"hh\:mm\:ss"));
                cmd.Parameters.AddWithValue("@Remark", model.Remark ?? ""); // Use value from model

                SqlParameter outputParam = new SqlParameter("@IndentId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outputParam);

                con.Open();
                cmd.ExecuteNonQuery();

                return Convert.ToInt32(outputParam.Value);
            }
        }
        public void SaveIndentDetail(IndentDetail detail, int indentId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("InsertIndentDetailMaster1", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IndentId", indentId);
                cmd.Parameters.AddWithValue("@ItemCode", detail.ItemCode ?? "");
                cmd.Parameters.AddWithValue("@Description", detail.Description ?? "");
                cmd.Parameters.AddWithValue("@Specification", detail.Specification ?? "");
                cmd.Parameters.AddWithValue("@DrawingNo", detail.DrawingNo);
                cmd.Parameters.AddWithValue("@DepartmentId", detail.DepartmentId);
                cmd.Parameters.AddWithValue("@Purpose", detail.Purpose ?? "");
                cmd.Parameters.AddWithValue("@CurrentStock", detail.CurrentStock);
                cmd.Parameters.AddWithValue("@RequiredDate", detail.RequiredDate.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@RequiredQuantity", detail.Quantity);
                cmd.Parameters.AddWithValue("@RequiredQuantityUnit", detail.QuantityUnitId);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public List<ItemMaster> GetItemCodes()
        {
            List<ItemMaster> list = new List<ItemMaster>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("BindItemMaster1", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new ItemMaster
                    {
                        ID = Convert.ToInt32(dr["ID"]),
                        ItemCode = dr["ItemCode"].ToString(),
                        ItemName = dr["ItemName"].ToString()
                    });
                }
            }
            return list;
        }
        public DataTable GetItemById(int id)
        {
            DataTable dt = new DataTable();
            string conn = @"Data Source=208.91.198.174;Initial Catalog=aaliml4n_MVC_ERP;Integrated Security=False;uid=erpmvcuser;password=Mvcerp@123";

            using (SqlConnection con = new SqlConnection(conn))
            {
                using (SqlCommand cmd = new SqlCommand("RetrieveDataById", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }



        // Edit 
        public Indent GetIndentById(int id)
        {
            Indent indent = null;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Get Indent Master using raw SQL
                    string query = @" SELECT 
                    IndentId, 
                    IndentNoAutoGen, 
                    FinancialYearId, 
                    Note, 
                    Remark, 
                    IndentTypeId, 
                    IndentDate, 
                    IndentTime 
                    FROM IndentMaster 
                     WHERE IndentId = @IndentId";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@IndentId", id);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                indent = new Indent
                                {
                                    IndentID = reader["IndentId"] != DBNull.Value ? Convert.ToInt32(reader["IndentId"]) : 0,
                                    IndentNumber = reader["IndentNoAutoGen"] != DBNull.Value ? reader["IndentNoAutoGen"].ToString() : string.Empty,
                                    FinancialYearId = reader["FinancialYearId"] != DBNull.Value ? Convert.ToInt32(reader["FinancialYearId"]) : 0,
                                    Note = reader["Note"] != DBNull.Value ? reader["Note"].ToString() : string.Empty,
                                    Remark = reader["Remark"] != DBNull.Value ? reader["Remark"].ToString() : string.Empty,
                                    IndentTypeId = reader["IndentTypeId"] != DBNull.Value ? Convert.ToInt32(reader["IndentTypeId"]) : 0,
                                    IndentDate = (DateTime)(reader["IndentDate"] != DBNull.Value ? Convert.ToDateTime(reader["IndentDate"]) : (DateTime?)null),
                                    // Time = Convert.ToDateTime(reader["IndentTime"])

                                };
                            }
                        }
                    }

                    // Load Indent Details only if master exists
                    if (indent != null)
                    {
                        indent.DetailList = GetIndentDetailsByIndentId(id);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception (optional)
                // throw; or return null based on design choice
                throw new Exception("Error retrieving indent", ex);
            }

            return indent;
        }
        public bool UpdateIndentWithDetails(Indent model)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    // Update Indent Master
                    SqlCommand cmd = new SqlCommand("UpdateIndentMaster", con, transaction);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IndentId", model.IndentID);
                    cmd.Parameters.AddWithValue("@IndentNoAutoGen", model.IndentNumber);
                    cmd.Parameters.AddWithValue("@IndentDate", model.IndentDate);
                    cmd.Parameters.AddWithValue("@IndentTime", model.Time.ToString(@"hh\:mm\:ss"));
                    cmd.Parameters.AddWithValue("@IndentTypeId", model.IndentTypeId);
                    cmd.Parameters.AddWithValue("@Remark", model.Remark ?? "marked");
                    cmd.ExecuteNonQuery();

                    // ✅ Corrected: Delete old details using inline SQL
                    cmd = new SqlCommand("DELETE FROM IndentDetailMaster WHERE IndentId = @IndentId", con, transaction);
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@IndentId", model.IndentID);
                    cmd.ExecuteNonQuery();

                    // Insert updated details
                    foreach (var detail in model.DetailList)
                    {
                        cmd = new SqlCommand("InsertIndentDetailMaster1", con, transaction);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IndentId", model.IndentID);
                        cmd.Parameters.AddWithValue("@ItemCode", detail.ItemCode ?? string.Empty);
                        cmd.Parameters.AddWithValue("@Description", detail.Description ?? string.Empty);
                        cmd.Parameters.AddWithValue("@Specification", detail.Specification ?? string.Empty);
                        cmd.Parameters.AddWithValue("@DrawingNo", detail.DrawingNo ?? string.Empty);
                        cmd.Parameters.AddWithValue("@DepartmentId", detail.DepartmentId > 0 ? detail.DepartmentId : (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Purpose", detail.Purpose ?? string.Empty);
                        cmd.Parameters.AddWithValue("@CurrentStock", detail.CurrentStock);
                        cmd.Parameters.AddWithValue("@RequiredDate",
                            (detail.RequiredDate < new DateTime(1753, 1, 1))
                            ? (object)DBNull.Value
                            : detail.RequiredDate);
                        cmd.Parameters.AddWithValue("@RequiredQuantity", detail.Quantity);
                        cmd.Parameters.AddWithValue("@RequiredQuantityUnit", detail.QuantityUnitId > 0 ? detail.QuantityUnitId : (object)DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }



        // Edit for grid 

        public IndentDetail GetIndentDetailByIndentDetailId(int id)
        {
            IndentDetail indentDetail = null;
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("GetIndentDetailsById1", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IndentDetailId", id);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count == 0)
                        return null;

                    DataRow row = dt.Rows[0];
                    indentDetail = new IndentDetail
                    {
                        IndentDetailId = row["IndentDetailId"] != DBNull.Value ? Convert.ToInt32(row["IndentDetailId"]) : 0,
                        ItemCode = row["ItemCode"] != DBNull.Value ? row["ItemCode"].ToString() : null,
                        Description = row["Description"] != DBNull.Value ? row["Description"].ToString() : null,
                        Specification = row["Specification"] != DBNull.Value ? row["Specification"].ToString() : null,
                        DrawingNo = row["DrawingNo"] != DBNull.Value ? row["DrawingNo"].ToString() : null,
                        Purpose = row["Purpose"] != DBNull.Value ? row["Purpose"].ToString() : null,
                        CurrentStock = row["CurrentStock"] != DBNull.Value ? Convert.ToInt32(row["CurrentStock"]) : 0,
                        RequiredDate = Convert.ToDateTime(row["RequiredDate"]),
                        Quantity = row["ToOrderQuantity"] != DBNull.Value ? Convert.ToDecimal(row["ToOrderQuantity"]) : 0,
                        QuantityUnitId = row["ToOrderUnit"] != DBNull.Value ? Convert.ToInt32(row["ToOrderUnit"]) : 0,
                        Rate = row["Rate"] != DBNull.Value ? Convert.ToDecimal(row["Rate"]) : 0,
                        Amount = row["Amount"] != DBNull.Value ? Convert.ToDecimal(row["Amount"]) : 0,
                        ItemName = row.Table.Columns.Contains("ItemName") && row["ItemName"] != DBNull.Value ? row["ItemName"].ToString() : null,
                        DepartmentId = row["DepartmentId"] != DBNull.Value ? Convert.ToInt32(row["DepartmentId"]) : 0,
                        Department = row.Table.Columns.Contains("Department") && row["Department"] != DBNull.Value ? row["Department"].ToString() : null,
                        Unit = row.Table.Columns.Contains("Unit") && row["Unit"] != DBNull.Value ? row["Unit"].ToString() : null
                    };
                }
            }

            return indentDetail;
        }



    }
}
