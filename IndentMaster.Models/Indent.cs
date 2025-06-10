using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IndentMaster.Models
{
    public class Indent
    {
        public int IndentID { get; set; }

        public string IndentNumber { get; set; }
        public string Note { get; set; }
        public string Remark { get; set; }
        public int FinancialYear { get; set; }
        public string ItemType { get; set; }


        // optional properties
        public int IndentTypeId { get; set; }

        public string IndentType { get; set; }

        [DataType(DataType.Date)]
        public DateTime IndentDate { get; set; } = DateTime.Now;

        [DataType(DataType.Time)]
        public TimeSpan Time { get; set; } = DateTime.Now.TimeOfDay;
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string Specification { get; set; }
        public string DrawingNo { get; set; }
        public string Purpose { get; set; }
        public int CurrentStock { get; set; }
        public int FinancialYearId { get; set; }

        public int RequiredQuantity { get; set; }

        [DataType(DataType.Date)]
        public DateTime RequiredDate { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentIdName { get; set; }

        public int UnitId { get; set; }
        public string UnitName { get; set; }


        // List for the checkpoint table
        public List<IndentDetail> DetailList { get; set; } = new List<IndentDetail>();

      
    }
}
