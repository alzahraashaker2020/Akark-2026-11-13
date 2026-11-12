using System;
using System.ComponentModel.DataAnnotations;
namespace AswaqnaDAL.Models
{
    public class ClientUsers
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int UserId { get; set; }
        public int ClientUserRoleId { get; set; }
        public string NormalizedUserName { get; set; }
        public bool State { get; set; } = true;
        public int SessionVersion { get; set; } = 1;
        public int CreatedByUserId { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? UpdatedByUserId { get; set; }
        public DateTime? UpdatedOn { get; set; }
        [Timestamp]
        public byte[] RowVersion { get; set; }
        public virtual Clients Client { get; set; }
        public virtual AppUsers User { get; set; }
        public virtual ClientUserRole ClientUserRole { get; set; }
    }
}
