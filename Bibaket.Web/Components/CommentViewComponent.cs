using Bibaket.Ifra.Data.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bibaket.Web.Components
{
    public class CommentViewComponent : ViewComponent
    {
        private readonly EshopDbContext _context;

        public CommentViewComponent(EshopDbContext context)
        {
            this._context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync(int productId)
        {
           var data = _context.ProductComments
                .Include(u=>u.User)
                .Include(e=>e.Comment_Evaluations)
                .Include(x=>x.CommentVotes)
                .ThenInclude(x=>x.User)
                .Where(c=>c.ProductId == productId).ToList();
            return View(data);
        }
    }
}
