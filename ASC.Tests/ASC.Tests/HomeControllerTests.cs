using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;
using ASC.Web.Controllers;
using ASC.Web.Configuration;
using ASC.Tests.TestUtilities;
using ASC.Utilities;

    public class HomeControllerTests
    {
    private readonly Mock<IOptions<ApplicationSettings>> optionsMock;
    private readonly Mock<HttpContext> mockHttpContext;

    public HomeControllerTests()
    {
        optionsMock = new Mock<IOptions<ApplicationSettings>>();
        optionsMock.Setup(ap => ap.Value).Returns(new ApplicationSettings { ApplicationTitle = "ASC" });

        mockHttpContext = new Mock<HttpContext>();
        mockHttpContext.Setup(p => p.Session).Returns(new FakeSession());
    }

    [Fact]
    public void HomeController_Index_Session_Test()
    {
        var controller = new HomeController(optionsMock.Object);
        controller.ControllerContext.HttpContext = mockHttpContext.Object;

        controller.Index();

        Assert.NotNull(controller.HttpContext.Session.GetSession<ApplicationSettings>("Test"));
    }
    [Fact]
    public void HomeController_Index_View_Test()
    {
        var controller = new HomeController(optionsMock.Object);
        controller.ControllerContext.HttpContext = mockHttpContext.Object;

        Assert.IsType<ViewResult>(controller.Index());
    }

    [Fact]
    public void HomeController_Index_NoModel_Test()
    {
        var controller = new HomeController(optionsMock.Object);
        controller.ControllerContext.HttpContext = mockHttpContext.Object;

        Assert.Null((controller.Index() as ViewResult).ViewData.Model);
    }

    [Fact]
    public void HomeController_Index_Validation_Test()
    {
        var controller = new HomeController(optionsMock.Object);
        controller.ControllerContext.HttpContext = mockHttpContext.Object;

        Assert.Equal(0, (controller.Index() as ViewResult).ViewData.ModelState.ErrorCount);
    }
}
   
