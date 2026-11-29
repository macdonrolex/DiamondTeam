using System.Linq;
using NUnit.Framework;
using ContosoCrafts.WebSite.Pages.Product;
using ContosoCrafts.WebSite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace UnitTests.Pages.Product;

/// <summary>
///  Unit tests for Update.cshtml.cs and Update.cshtml
/// </summary>
[TestFixture]
public class UpdateTests
{
    #region OnGet

    /// <summary>
    /// Test whether OnGet actually redirect to the Index page while the given Id is null
    /// </summary>
    [Test]
    public void OnGet_InValid_Id_Null_Should_Return_RedirectToPage_Product_Index()
    {
        // Arrange
        var webHostEnvironment = TestHelper.MockWebHostEnvironment.Object;
        var productService = new JsonFileProductService(webHostEnvironment);
        var pageModel = new UpdateModel(productService);

        // Act
        var result = pageModel.OnGet(null) as RedirectToPageResult;

        // Reset
        
        // Not needed

        // Assert
        
        // If not RedirectToPageResult type, it will be null
        Assert.That(result, Is.Not.Null);
        
        // The redirected page is what we want
        Assert.That(result.PageName, Is.EqualTo("/Product/Index"));
    }

    /// <summary>
    /// Test whether OnGet actually redirect to the Index page while the given Id is empty.
    /// </summary>
    [Test]
    public void OnGet_InValid_Id_Empty_Should_Return_RedirectToPage_Product_Index()
    {
        // Arrange
        var webHostEnvironment = TestHelper.MockWebHostEnvironment.Object;
        var productService = new JsonFileProductService(webHostEnvironment);
        var pageModel = new UpdateModel(productService);

        // Act
        var result = pageModel.OnGet("") as RedirectToPageResult;

        // Reset
        
        // Not needed

        // Assert
        
        // If not RedirectToPageResult type, it will be null
        Assert.That(result, Is.Not.Null);
        
        // The redirected page is what we want
        Assert.That(result.PageName, Is.EqualTo("/Product/Index"));
    }

    /// <summary>
    /// Test whether OnGet returns Not Found while the given Id doesn't belong to any product(post).
    /// </summary>
    [Test]
    public void OnGet_InValid_Product_Id_Not_Exist_Should_Return_NotFound()
    {
        // Arrange
        var webHostEnvironment = TestHelper.MockWebHostEnvironment.Object;
        var productService = new JsonFileProductService(webHostEnvironment);
        var pageModel = new UpdateModel(productService);

        // Act
        var result = pageModel.OnGet("Non_Exist_Id") as NotFoundResult;

        // Reset
        
        // Not needed

        // Assert
        
        // If not NotFoundResult type, it will be null
        Assert.That(result, Is.Not.Null);

        // Not Found sends the visitor to the "page not found" card
        Assert.That(result.StatusCode, Is.EqualTo(404));
    }

    /// <summary>
    /// Test whether OnGet actually retrieves the product(post) with given Id.
    /// </summary>
    [Test]
    public void OnGet_Valid_Id_Exist_Should_Load_Product()
    {
        // Arrange
        var webHostEnvironment = TestHelper.MockWebHostEnvironment.Object;
        var productService = new JsonFileProductService(webHostEnvironment);
        var pageModel = new UpdateModel(productService);

        // Act
        pageModel.OnGet("jenlooper-light");

        // Reset
        
        // Not needed

        // Assert
        
        // The post was actually loaded into the page
        Assert.That(pageModel.Product, Is.Not.Null);
        Assert.That(pageModel.Product.Id, Is.EqualTo("jenlooper-light"));
    }

    /// <summary>
    /// Test whether OnGet returns the page when the product(post) with the given id exists.
    /// </summary>
    [Test]
    public void OnGet_Valid_Id_Exist_Should_Return_Page()
    {
        // Arrange
        var webHostEnvironment = TestHelper.MockWebHostEnvironment.Object;
        var productService = new JsonFileProductService(webHostEnvironment);
        var pageModel = new UpdateModel(productService);

        // Act
        var result = pageModel.OnGet("jenlooper-light");

        // Reset
        
        // No needed

        // Assert
        
        // The result is the page itself, not a redirect
        Assert.That(result, Is.TypeOf<PageResult>());
    }

    #endregion OnGet

    #region OnPost

    /// <summary>
    /// Invalid model should return the page.
    /// </summary>
    [Test]
    public void OnPost_InValid_Model_Invalid_Should_Return_Page()
    {
        // Arrange
        var webHostEnvironment = TestHelper.MockWebHostEnvironment.Object;
        var productService = new JsonFileProductService(webHostEnvironment);
        var pageModel = new UpdateModel(productService);

        // Force an invalid error state
        pageModel.ModelState.AddModelError("bogus", "bogus error");

        // Act
        var result = pageModel.OnPost();

        // Reset
        
        // Not needed

        // Assert
        
        // The result is the page itself, not a redirect
        Assert.That(result, Is.TypeOf<PageResult>());
    }
    
    /// <summary>
    /// After updating, the success message is set for notification in index page.
    /// </summary>
    [Test]
    public void OnPost_Valid_Should_Set_Success_Message()
    {
        // Arrange
        var webHostEnvironment = TestHelper.MockWebHostEnvironment.Object;
        var productService = new JsonFileProductService(webHostEnvironment);
        var pageModel = new UpdateModel(productService);

        // Give the page model the shared TempData, because a page model created with new has no request to create one
        pageModel.TempData = TestHelper.TempData;
        
        // Backup original database for resetting.
        var backupData = productService.GetAllData().First();

        // Get the first data, and modify it to a new data
        pageModel.Product = productService.GetAllData().First();
        pageModel.Product.Title = "test_title";

        // Act
        pageModel.OnPost();
        var result =  pageModel.TempData["SuccessMessage"];

        // Reset
        
        // Update with the original first data in database
        productService.UpdateData(backupData);
        
        // Remove the success message, so the shared TempData is empty for the next test
        TestHelper.TempData.Remove("SuccessMessage");

        // Assert
        
        // The success message is set
        Assert.That(result, Is.EqualTo("Your post was updated."));
    }

    /// <summary>
    /// After updating, return to Index page
    /// </summary>
    [Test]
    public void OnPost_Valid_Should_Return_Index_Page()
    {
        // Arrange
        var webHostEnvironment = TestHelper.MockWebHostEnvironment.Object;
        var productService = new JsonFileProductService(webHostEnvironment);
        var pageModel = new UpdateModel(productService);

        // Give the page model the shared TempData, because a page model created with new has no request to create one
        pageModel.TempData = TestHelper.TempData;
        
        // Backup original database for resetting.
        var backupData = productService.GetAllData().First();

        // Get the first data, and modify it to a new data
        pageModel.Product = productService.GetAllData().First();
        pageModel.Product.Title = "test_title";

        // Act
        var result = pageModel.OnPost() as RedirectToPageResult;

        // Reset
        
        // Update with the original first data in database
        productService.UpdateData(backupData);
        
        // Remove the success message, so the shared TempData is empty for the next test
        TestHelper.TempData.Remove("SuccessMessage");

        // Assert
        
        // If not RedirectToPageResult type, it will be null
        Assert.That(result, Is.Not.Null);
        
        // The redirected page is what we want
        Assert.That(result.PageName, Is.EqualTo("/Product/Index"));
    }

    /// <summary>
    /// Saving a post that was deleted while the page was open returns Not Found
    /// and does not add the post back
    /// </summary>
    [Test]
    public void OnPost_InValid_Product_Deleted_Should_Return_NotFound()
    {
        // Arrange
        var webHostEnvironment = TestHelper.MockWebHostEnvironment.Object;
        var productService = new JsonFileProductService(webHostEnvironment);
        var pageModel = new UpdateModel(productService);

        // A post with valid fields whose id is not in the database
        pageModel.Product = productService.GetAllData().First();
        pageModel.Product.Id = "post-that-was-deleted";
        var countBefore = productService.GetAllData().Count();

        // Act
        var result = pageModel.OnPost();

        // Reset

        // Not needed, nothing was saved

        // Assert
        Assert.That(result, Is.TypeOf<NotFoundResult>());
        Assert.That(productService.GetAllData().Count(), Is.EqualTo(countBefore));
        Assert.That(productService.GetAllData().Any(x => x.Id == "post-that-was-deleted"), Is.False);
    }

    #endregion OnPost
    
}