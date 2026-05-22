using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace OnlineShopApi.Domain.Entities
{
    public class Comment
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public string Id { get; set; }

        [BsonElement("ProductId")]
        public string ProductId { get; set; }

        [BsonElement("ProductName")]
        public string ProductName { get; set; }

        [BsonElement("UserId")]
        public string UserId { get; set; }

        [BsonElement("UserName")]
        public string UserName { get; set; }

        [BsonElement("CommentText")]
        public string CommentText { get; set; }

        [BsonElement("Rate")]
        public double Rate { get; set; }

        [BsonElement("Like")]
        public int Like { get; set; }

        [BsonElement("DisLike")]
        public int DisLike { get; set; }

        [BsonElement("CreationTime")]
        public DateTime CreationTime { get; set; } = DateTime.Now;

        [BsonElement("Updatetime")]
        public DateTime Updatetime { get; set; }

        [BsonElement("IsDeleted")]
        public bool IsDeleted { get; set; }

        // 🆕 لایک‌های کاربران (برای جلوگیری از رای تکراری)
        [BsonElement("UserLikes")]
        public List<string> UserLikes { get; set; } = new();  // لیست UserIdهایی که لایک کردند

        [BsonElement("UserDisLikes")]
        public List<string> UserDisLikes { get; set; } = new();  // لیست UserIdهایی که دیسلایک کردند

        // 🆕 پاسخ‌ها به صورت تو در تو (Nested)
        [BsonElement("Replies")]
        public List<CommentReply> Replies { get; set; } = new();
    }

    public class CommentReply
    {
        [BsonElement("ReplyId")]
        public string ReplyId { get; set; } = ObjectId.GenerateNewId().ToString();

        [BsonElement("UserId")]
        public string UserId { get; set; }

        [BsonElement("UserName")]
        public string UserName { get; set; }

        [BsonElement("ParentCommentId")]
        public string ParentCommentId { get; set; }

        [BsonElement("CommentText")]
        public string CommentText { get; set; }

        [BsonElement("Like")]
        public int Like { get; set; }

        [BsonElement("DisLike")]
        public int DisLike { get; set; }

        [BsonElement("CreationTime")]
        public DateTime CreationTime { get; set; } = DateTime.Now;

        [BsonElement("UserLikes")]
        public List<string> UserLikes { get; set; } = new();

        [BsonElement("UserDisLikes")]
        public List<string> UserDisLikes { get; set; } = new();
    }
}