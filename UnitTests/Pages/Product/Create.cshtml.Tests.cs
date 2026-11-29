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
    
    #endregion OnPost
}