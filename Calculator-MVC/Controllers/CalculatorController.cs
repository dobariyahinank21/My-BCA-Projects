using System.Web.Mvc;

public class CalculatorController : Controller
{
    // GET: Display the Calculator Page
    public ActionResult Index()
    {
        return View();
    }

    // POST: Perform Calculation logic
    [HttpPost]
    public ActionResult Index(double num1, double num2, string operation)
    {
        double result = 0;

        // Logical operations based on button click
        if (operation == "Add")
            result = num1 + num2;
        else if (operation == "Sub")
            result = num1 - num2;
        else if (operation == "Mul")
            result = num1 * num2;
        else if (operation == "Div")
            result = num1 / num2;

        // Sending result back to the View
        ViewBag.Result = result;
        return View();
    }
}