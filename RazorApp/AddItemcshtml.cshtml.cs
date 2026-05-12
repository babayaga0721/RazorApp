using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class AddItemModel : PageModel
{
    [BindProperty]
    public string NewItem { get; set; }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (!string.IsNullOrWhiteSpace(NewItem))
        {
            ItemsModel.ItemList.Add(NewItem);
        }

        return RedirectToPage("/Items");
    }
}