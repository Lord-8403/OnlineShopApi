using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Domain.Entities
{
    public class CommentInReply : BaseEntity
    {
        public string ReplyId { get; set; }
        public string ParentCommentId { get; set; }
    }
}
