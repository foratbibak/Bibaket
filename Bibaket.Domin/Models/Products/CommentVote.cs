using Bibaket.Domin.Models.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Bibaket.Domain.Models.Products
{
    public class CommentVote
    {
        [Key]
        public  int Id { get; set; }
        public int CommentId { get; set; }
        public int UserId { get; set; }
        public bool Vote { get; set; }
        public DateTime CreateDate { get; set; }

        [ForeignKey(nameof(CommentId))]
        public ProductComment? ProductComment { get; set; }

        public User? User { get; set; }
    }
}
