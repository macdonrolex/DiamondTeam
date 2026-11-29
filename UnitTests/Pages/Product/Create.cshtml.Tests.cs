using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ContosoCrafts.WebSite.Models;
using ContosoCrafts.WebSite.Pages.Product;
using ContosoCrafts.WebSite.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Moq;
using NUnit.Framework;
using NUnit.Framework.Internal;

namespace UnitTests.Pages.Product;

/// <summary>
/// Tests the Create page's image upload validation and save behavior.
/// </summary>
[TestFixture]
public class CreateTests
{
    #region OnGet

    /// <summary>
    /// Confirms that opening the Create page has a product ready for form binding.
    /// </summary>
    [Test]
    public void OnGet_Valid_Product_Should_Not_Be_Null()
    {

        // Arrange
        var pageModel = new CreateModel(TestHelper.ProductService);

        // Act
        pageModel.OnGet();
        
        // Reset

        // Assert
        
        // The new create page has a product ready to be modified
        Assert.That(pageModel.Product, Is.Not.Null);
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
        var pageModel = new CreateModel(TestHelper.ProductService);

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
    /// Successful creation should create a new post in database
    /// </summary>
    [Test]
    public void OnPost_Valid_Should_Create_A_New_Post()
    {
        // Arrange
        var pageModel = new CreateModel(TestHelper.ProductService);
        
        // Give the page model the shared TempData, because a page model created with new has no request to create one
        pageModel.TempData = TestHelper.TempData;

        // Use the first entry as a new post
        pageModel.Product = TestHelper.ProductService.GetAllData().First();
        
        // Give the new post a unique id.
        pageModel.Product.Id = "test_id";
        
        // The number of posts before creation
        var preCreateCount = TestHelper.ProductService.GetAllData().Count();

        // Act
        pageModel.OnPost();
        
        // The number of posts after creation
        var result = TestHelper.ProductService.GetAllData().Count();

        // Reset
        
        // Removed the post we just created
        TestHelper.ProductService.DeleteData(pageModel.Product.Id);
        
        // Remove the success message, so the shared TempData is empty for the next test
        TestHelper.TempData.Remove("SuccessMessage");

        // Assert
        
        // Post number increase 1 after creation
        Assert.That(result, Is.EqualTo(preCreateCount + 1));
    }
    
    /// <summary>
    /// Successful creation should set the success message for notification in index page.
    /// </summary>
    [Test]
    public void OnPost_Valid_Should_Set_Success_Message()
    {
        // Arrange
        var pageModel = new CreateModel(TestHelper.ProductService);
        
        // Give the page model the shared TempData, because a page model created with new has no request to create one
        pageModel.TempData = TestHelper.TempData;

        // Use the first entry as a new post
        pageModel.Product = TestHelper.ProductService.GetAllData().First();
        
        // Give the new post a unique id.
        pageModel.Product.Id = "test_id";

        // Act
        pageModel.OnPost();
        
        // Get the success message
        var result =  pageModel.TempData["SuccessMessage"];

        // Reset
        
        // Removed the post we just created
        TestHelper.ProductService.DeleteData(pageModel.Product.Id);
        
        // Remove the success message, so the shared TempData is empty for the next test
        TestHelper.TempData.Remove("SuccessMessage");

        // Assert
        
        // Post number increase 1 after creation
        Assert.That(result, Is.EqualTo("Your post was created."));
    }
    
    /// <summary>
    /// Successful creation should return to the index page.
    /// </summary>
    [Test]
    public void OnPost_Valid_Should_Return_Index_Page()
    {
        // Arrange
        var pageModel = new CreateModel(TestHelper.ProductService);
        
        // Give the page model the shared TempData, because a page model created with new has no request to create one
        pageModel.TempData = TestHelper.TempData;

        // Use the first entry as a new post
        pageModel.Product = TestHelper.ProductService.GetAllData().First();
        
        // Give the new post a unique id.
        pageModel.Product.Id = "test_id";

        // Act
        var result = pageModel.OnPost() as RedirectToPageResult;

        // Reset
        
        // Removed the post we just created
        TestHelper.ProductService.DeleteData(pageModel.Product.Id);
        
        // Remove the success message, so the shared TempData is empty for the next test
        TestHelper.TempData.Remove("SuccessMessage");

        // Assert
        
        // If not RedirectToPageResult type, it will be null
        Assert.That(result, Is.Not.Null);
        
        // The redirected page is what we want
        Assert.That(result.PageName, Is.EqualTo("/Product/Index"));
    }
    
    #endregion OnPost
}