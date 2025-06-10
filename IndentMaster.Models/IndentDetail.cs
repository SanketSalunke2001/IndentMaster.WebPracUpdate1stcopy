using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IndentMaster.Models
{
    public class IndentDetail
    {
        public int SerialNo { get; set; }

        public string ItemCode { get; set; }
        public string Description { get; set; }
        public string Specification { get; set; }
        public string DrawingNo { get; set; }
        public string Purpose { get; set; }
        public int CurrentStock { get; set; }
        public DateTime RequiredDate { get; set; }
        public decimal Quantity { get; set; }
        public string Unit { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount { get; set; }



        // optional properties
        public int IndentDetailId { get; set; }
        public string IndentNumber { get; set; }
        public string ItemName { get; set; }
        public int DepartmentId { get; set; }
        public string Department { get; set; }
        public decimal RequiredQuantity { get; set; }
        public int QuantityUnitId { get; set; }
        public string QuantityUnit { get; set; }

    }
}
