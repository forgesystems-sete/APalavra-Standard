using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace APalavra.Web.Pages.Admin.Comentarios;
[Authorize(Roles = "Admin")]
public class IndexModel : PageModel {}
