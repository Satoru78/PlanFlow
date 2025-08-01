using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanFlow.Model
{
    public class DetailOperationViewModel
    {
        public string OperationTitle { get; set; }
        public string WorkerFullName { get; set; }
        public string Status { get; set; }
        public int DoneQuantity { get; set; }
        public int RemainingQuantity => Math.Max(0, TotalQuantity - DoneQuantity);
        public int TotalQuantity { get; set; }

        public static List<string> Statuses => new List<string> { "Ожидает", "В работе", "Выполнено" };
    }
}
