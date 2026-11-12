using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AkarkAPI.Model
{
    public class UpadateUserAPIModel
    {
        public int UserID { get; set; }
        public int ResponsibleID { get; set; } //SupervisorOrAdmin
        public string Password { get; set; }

        [Compare("Password",ErrorMessage ="Password Not Match")]
        public string ConfirmPassword { get; set; }
        public bool? state { get; set; }

    }
}
