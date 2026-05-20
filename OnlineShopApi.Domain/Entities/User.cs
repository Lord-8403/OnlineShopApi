using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Domain.Entities
{
    public class User : BaseEntity
    {
        public string? Name { get; set; }
        public string? Password { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Role { get; set; }
        public string? RefreshToken { get; set; }
        public string? AssetId { get; set; }
        public Asset Asset { get; set; }
        public Cart? Cart { get; set; }
        public UserInRole? UserInRole { get; set; }
        public CommentRatings CommentRatings { get; set; }
        public Comments Comments { get; set; }
    }
}
