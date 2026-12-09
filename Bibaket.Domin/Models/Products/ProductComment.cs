using Bibaket.Domin.Models.Common;
using Bibaket.Domin.Models.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Bibaket.Domain.Models.Products
{
    public class ProductComment:BaseEntity
    {
        public int UserId { get; set; }
        public int ProductId { get; set; }

        [Display(Name="عنوان نظر")]
        [Required(ErrorMessage ="لطفا {0} را وارد کنید")]
        [MaxLength(200)]
        public string Title{ get; set; }

        [Display(Name="نظر شما")]
        [Required(ErrorMessage ="لطفا {0} را وارد کنید")]
        [MaxLength(700,ErrorMessage ="{0} نمیتواند بیشتر از {1} باشد")]
        public string Text{ get; set; }




        [ForeignKey("ProductId")]
        public Product? Product { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }

        public List<Comment_Evaluation>? Comment_Evaluations { get; set; }
        public List<Comment_Criteria_Rating>? Comment_Criteria_Ratings { get; set; }
        public List<CommentVote>? CommentVotes { get; set; }
    }
}
