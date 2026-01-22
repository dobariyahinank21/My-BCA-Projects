using System.Web.Mvc;

public class LoginController : Controller
{
    // GET: Display Login Form
    public ActionResult Index()
    {
        return View();
    }

    // POST: Check User Credentials
    [HttpPost]
    public ActionResult Index(string username, string password)
    {
        // Simple validation logic
        if (username == "student123" && password == "pass123")
        {
            ViewBag.Message = "Login Successful!";
        }
        else
        {
            ViewBag.Message = "Invalid Username or Password.";
        }
        return View();
    }
}