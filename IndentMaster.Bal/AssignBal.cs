using IndentMaster.Dal;
using IndentMaster.Models;
using System;
using System.Collections.Generic;
using System.Data;
using static IndentMaster.Bal.AssignBal;

namespace IndentMaster.Bal
{
    public class AssignBal
    {
        private readonly AssignDal dal = new AssignDal();

        public List<Indent> GetAllIndents() => dal.GetAllIndents();

        public List<IndentDetail> GetIndentDetailsByIndentId(int id) => dal.GetIndentDetailsByIndentId(id);

        public List<IndentType> GetIndentTypes() => dal.GetIndentTypes();

        public List<Department> GetDepartments() => dal.GetDepartments();

        public List<Unit> GetUnits() => dal.GetUnits();

        public int SaveIndentWithDetails(Indent model)
        {
            try
            {
                int indentId = dal.SaveIndentMaster(model);

                if (indentId > 0 && model.DetailList != null)
                {
                    foreach (var detail in model.DetailList)
                    {
                        dal.SaveIndentDetail(detail, indentId);
                    }
                }

                return indentId;
            }
            catch (Exception ex)
            {
                throw new Exception("Error while saving indent and details: " + ex.Message, ex);
            }
        }


        public List<ItemMaster> GetItemCodes()
        {
            return dal.GetItemCodes();
        }



        public DataTable GetItemById(int id)
        {
            return dal.GetItemById(id);
        }






        // Edit 


        public Indent GetIndentById(int id)
        {
            return dal.GetIndentById(id);
        }

        public bool UpdateIndentWithDetails(Indent model)
        {
            return dal.UpdateIndentWithDetails(model);
        }


        // Edit for grid by indentdetailid

       

            public IndentDetail GetIndentDetailByIndentDetailId(int id)
            {
                return dal.GetIndentDetailByIndentDetailId(id);
            }
        


    }
}
