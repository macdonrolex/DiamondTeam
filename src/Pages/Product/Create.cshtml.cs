using System;
using System.IO;
using System.Threading.Tasks;
using ContosoCrafts.WebSite.Models;
using ContosoCrafts.WebSite.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ContosoCrafts.WebSite.Pages.Product;

/// <summary>
/// Handles the form for creating a new product and saving its fields into database.
/// </summary>
///
public class CreateModel : PageModel
{

    // Provides the operation that stores a submitted product.
    public readonly JsonFileProductService ProductService;

    /// <summary>
    /// Creates the product creation page model with its data service.
    /// </summary>
    /// <param name="productService">Service used to add the new product.</param>
    public CreateModel(JsonFileProductService productService)
    {
        ProductService = productService;
    }

    /// <summary>
    /// Gets or sets the product fields bound from the creation form.
    /// </summary>
    [BindProperty]
    public ProductModel Product { get; set; } = new ProductModel();

    /// <summary>
    /// Handles a request to display the product creation form.
    /// </summary>
    public void OnGet()
    {
    }

    /// <summary>
    /// Validates the submitted product, saves its changes, and returns to the listing.
    /// </summary>
    /// <returns> The Create page when validation fails; otherwise, a redirect to the listing.</returns>
    public IActionResult OnPost()
    {
        // If the normal form fields have problems, show them right away.
        if (ModelState.IsValid == false)
        {
            return Page();
        }
        
        // Save the post to database
        ProductService.AddProduct(Product);
        
        // Everything worked.
        TempData["SuccessMessage"] = "Your post and image were uploaded.";
        return RedirectToPage("/Product/Index");
    }

}