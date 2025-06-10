using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IndentMaster.Models
{
    public class IndentMasterViewModel
    {
        public List<Indent> IndentList { get; set; }
        public List<IndentDetail> IndentDetails { get; set; }
    }
}
