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

namespace UnitTests.Pages.Product;

/// <summary>
/// Tests the Create page's image upload validation and save behavior.
/// </summary>
[TestFixture]
public class CreateTests
{
    // Test data root keeps each upload away from the project's shared JSON data.
    public string webRootPath;

    // Page model under test for the current test case.
    public CreateModel pageModel;

    // Product service used by the page model.
    public JsonFileProductService productService;

    // Content stream assigned to the uploaded form file.
    public MemoryStream imageStream;

    #region TestSetup

    /// <summary>
    /// Creates an isolated data folder and page model before each test.
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        // Create a unique web root so tests cannot modify project data.
        webRootPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));

        // Create the data folder used by the JSON product service.
        string dataFolder = Path.Combine(webRootPath, "data");

        Directory.CreateDirectory(dataFolder);

        // Start each test with an empty product collection.
        File.WriteAllText(Path.Combine(dataFolder, "products.json"), "[]");

        // Point the service at the isolated test web root.
        var environment = new Mock<IWebHostEnvironment>();

        environment.Setup(item => item.WebRootPath).Returns(webRootPath);
        productService = new JsonFileProductService(environment.Object);

        // Create the page model with a fresh valid product.
        pageModel = new CreateModel(productService)
        {
            Product = new ProductModel
            {
                Maker = "Example author",
                Title = "Example Game",
                Description = "A sample description for an upload test.",
                Post = "A sample post body for testing image uploads.",
                Genre = GenreEnum.Action,
                ReleaseYear = 2024,
                ShopLink = "https://example.com/shop",
                RatingLink = "https://example.com/reviews"
            }
        };

        // Supply page context so Page() and TempData work in handler tests.
        var httpContext = new DefaultHttpContext();

        var modelState = new ModelStateDictionary();

        var actionContext = new ActionContext(httpContext, new RouteData(), new PageActionDescriptor(), modelState);

        var metadataProvider = new EmptyModelMetadataProvider();

        var viewData = new ViewDataDictionary(metadataProvider, modelState);

        var pageContext = new PageContext(actionContext)
        {
            HttpContext = httpContext,
            ViewData = viewData
        };

        pageModel.PageContext = pageContext;
        pageModel.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());
    }

    /// <summary>
    /// Releases the temporary image stream and isolated test data folder.
    /// </summary>
    [TearDown]
    public void TearDown()
    {

        // Reset

        // Release temporary test data so the next test starts clean.
        // Close the image stream when a test created one.
        imageStream?.Dispose();

        // Remove the isolated data after the test completes.
        if (Directory.Exists(webRootPath))
        {
            Directory.Delete(webRootPath, true);
        }
    }

    #endregion TestSetup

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

}
