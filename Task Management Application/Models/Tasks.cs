using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task_Management_Application.Data;

namespace Task_Management_Application.Models
{
    class Tasks
    {
        [Key]
        public int TaskID { get; set; }
        public string Employee { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
    }
}
