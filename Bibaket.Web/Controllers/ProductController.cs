using Bibaket.Application.EnCoders;
using Bibaket.Application.Services.Interfaces;
using Bibaket.Domain.Models.Products;
using Bibaket.Domain.ViewModels.Products;
using Bibaket.Ifra.Data.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Bibaket.Web.Controllers
{
    public class ProductController : Controller
    {
        IProductService _productService;
        private readonly EshopDbContext _context;

        public ProductController(IProductService productService, EshopDbContext context)
        {
            _productService = productService;
            this._context = context;
        }
        public async Task<PartialViewResult> ShortDescProduct(int id)
        {
            var product = await _productService.GetProductForShortDescbyIdAsync(id);
            return PartialView(product);
        }

        [Route("Product/{slug}")]
        public async Task<IActionResult> ShowProduct(string slug)
        {
            var product = await _productService.GetProductBySlug(slug);
            return View(product);
        }

        [Route("p/{id}")]

        public async Task<IActionResult> ShortLinkRedirect(int id)
        {
            var slug = await _productService.GetSlugProduct(id);
            var encodedSlug = UrlEncoder.Encoded(slug);
            return RedirectPermanent($"/Product/{slug}");
        }
        [Authorize]
        [Route("AddComment/{id}")]
        public async Task<IActionResult> AddComment(int id)
        {
            var product = await _productService.GetProductForProductPage(id);
            if (product == null)
            {
                return NotFound();
            }
            ViewBag.Product = product;
            ViewBag.Criteria = _context.Comment_Criterias
                .Where(c => c.IsActive == true)
                .OrderBy(c => c.DisplayOrder)
                .ToList();
                
            return View(new CreateCommentViewModel()
            {
                ProductId = product.Id,
            });
        }
        [Authorize]
        [HttpPost]
        [Route("AddComment/{id}")]
        public async Task<IActionResult> AddComment(CreateCommentViewModel createComment,
            int Quality, int Innovation, int EaseOfUse, int Design, int Features, int BuyValue)
        {
            var data = Request.Body;
            if (!ModelState.IsValid)
            {
                var product = await _productService.GetProductForProductPage(createComment.ProductId);
                ViewBag.Product = product;
                return View();
            }
            int currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString());
            ProductComment productComment = new ProductComment()
            {
                CreatDate = DateTime.Now,
                IsDelete = false,
                ProductId = createComment.ProductId,
                Title = createComment.Title,
                Text = createComment.Text,
                UserId = currentUserId


            };
            _context.Add(productComment);
            _context.SaveChanges();

            string advantages = Request.Form["comment[advantages][]"];
            string disadvantages = Request.Form["comment[disadvantages][]"];
            if (!string.IsNullOrEmpty(advantages))
            {
                foreach (var item in advantages.Split(','))
                {
                    _context.Comment_Evaluations.Add(new Comment_Evaluation()
                    {
                        CommentId = productComment.Id,
                        Value = item,
                        Weakness = false,
                    });
                }
            }
            if (!string.IsNullOrEmpty(disadvantages))
            {
                foreach (var item in disadvantages.Split(','))
                {
                    _context.Comment_Evaluations.Add(new Comment_Evaluation()
                    {
                        CommentId = productComment.Id,
                        Value = item,
                        Weakness = true,
                    });
                }
            }

            #region Save Critrrias
            _context.Comment_Criteria_Ratings.Add(new Comment_Criteria_Rating()
            {
                CommentId = productComment.Id,
                CriteriaId = 1,
                Score = Quality,
            });
            _context.Comment_Criteria_Ratings.Add(new Comment_Criteria_Rating()
            {
                CommentId = productComment.Id,
                CriteriaId = 2,
                Score = Innovation,
            });
            _context.Comment_Criteria_Ratings.Add(new Comment_Criteria_Rating()
            {
                CommentId = productComment.Id,
                CriteriaId = 3,
                Score = EaseOfUse,
            });
            _context.Comment_Criteria_Ratings.Add(new Comment_Criteria_Rating()
            {
                CommentId = productComment.Id,
                CriteriaId = 4,
                Score = Design,
            });
            _context.Comment_Criteria_Ratings.Add(new Comment_Criteria_Rating()
            {
                CommentId = productComment.Id,
                CriteriaId = 5,
                Score = Features,
            });
            _context.Comment_Criteria_Ratings.Add(new Comment_Criteria_Rating()
            {
                CommentId = productComment.Id,
                CriteriaId = 6,
                Score = BuyValue,
            });
            #endregion

            _context.SaveChanges();
            return RedirectToAction("ShortLinkRedirect", new { id = createComment.ProductId });

        }
        [Authorize]
        public IActionResult VoteComment(int id, bool vote)
        {
            int currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString());
            var commentVote = _context.CommentVotes.FirstOrDefault(c => c.CommentId == id && c.UserId == currentUserId);
            if (commentVote == null)
            {
                _context.CommentVotes.Add(new CommentVote()
                {
                    CommentId = id,
                    UserId = currentUserId,
                    Vote = vote,
                    CreateDate = DateTime.Now
                });
            }
            else
            {
                commentVote.Vote = vote;

            }
            ViewBag.Vote = vote;

            _context.SaveChanges();
            var data = _context.CommentVotes.Where(c => c.CommentId == id).ToList();
            return PartialView("_AddVoteComment", data);
        }
    }
}
