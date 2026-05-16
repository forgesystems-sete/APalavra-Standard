using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace APalavra.Web.Pages.Admin.Newsletter;
[Authorize(Roles = "Admin")]
public class IndexModel : PageModel {}
