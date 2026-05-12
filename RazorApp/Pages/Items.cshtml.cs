using Microsoft.AspNetCore.Mvc.RazorPages;

public class ItemsModel : PageModel
{
    public static List<string> ItemList = new List<string>()
    {
        "Laptop",
        "Mobile",
        "Keyboard"
    };

    public List<string> Items { get; set; }

    public void OnGet()
    {
        Items = ItemList;
    }
}