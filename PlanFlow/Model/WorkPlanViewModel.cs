using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanFlow.Model
{
    public class WorkPlanViewModel
    {
        public int DetailId { get; set; } // ← добавь это свойство
        public string DetailTitle { get; set; }
        public string DetailCode { get; set; }
        public string WorkerName { get; set; }
        public int Quantity { get; set; }
        public DateTime? PlanDate { get; set; }
    }
}
