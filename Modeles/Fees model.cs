using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hostel_sistem.Modeles
{
    internal class Fees_model
    {
        public string FeeID { get; set; }
        public string StudentID { get; set; }
        public string StudentName { get; set; }
        public string RoomNO { get; set; }
        public decimal Amount { get; set; }
        public string Month { get; set; }
        public string PaymentDate { get; set; }
        public string PaymentType { get; set; } // Cash / Transfer
    }
}
