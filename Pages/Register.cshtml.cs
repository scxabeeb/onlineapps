using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

class RegisterModel: PageModel
{

    private readonly AppDbContext  _context;
    public  RegisterModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public string Name { get; set; }
    [BindProperty]
    public string Email { get; set; }
    [BindProperty]
    public string Password { get; set; }
    public List<User> Users { get; set; }

    public void OnGet()
    {
        Users = _context.Users.ToList();
    }
    public IActionResult OnPost()
    {

        var user = new User{
        Name=Name,
        Email=Email,
        Password=Password,
        };
      _context.Users.Add(user);
      _context.SaveChanges();
        return RedirectToPage();

    }
}