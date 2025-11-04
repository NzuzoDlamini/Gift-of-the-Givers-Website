using givers.Controllers;
using givers.Data;
using givers.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.Extensions.Logging;

namespace Integration_Testing
{
    [TestClass]
    public class HomeControllerTests
    {
        private HomeController _controller;

        [TestInitialize]
        public void Setup()
        {
            // Arrange: create a fresh controller before each test
            _controller = new HomeController();
        }

        [TestMethod]
        public void About_ReturnsViewResult()
        {
            // Act
            var result = _controller.About();

            // Assert
            Assert.IsInstanceOfType(result, typeof(ViewResult),
                "Expected About action to return a ViewResult.");
        }

        [TestMethod]
        public void About_ReturnsDefaultView()
        {
            // Act
            var result = _controller.About() as ViewResult;

            // Assert
            Assert.IsNull(result.ViewName,
                "Expected About action to return the default view (no view name specified).");
        }

        [TestMethod]
        public void Contact_ReturnsViewResult()
        {
            // Act
            var result = _controller.Contact();

            // Assert
            Assert.IsInstanceOfType(result, typeof(ViewResult),
                "Expected Contact action to return a ViewResult.");
        }

        [TestMethod]
        public void Contact_ReturnsDefaultView()
        {
            // Act
            var result = _controller.Contact() as ViewResult;

            // Assert
            Assert.IsNull(result.ViewName,
                "Expected Contact action to return the default view (no view name specified).");
        }

        [TestMethod]
        public void Privacy_ReturnsViewResult()
        {
            // Act
            var result = _controller.Privacy();

            // Assert
            Assert.IsInstanceOfType(result, typeof(ViewResult),
                "Expected Privacy action to return a ViewResult.");
        }

        [TestMethod]
        public void Privacy_ReturnsDefaultView()
        {
            // Act
            var result = _controller.Privacy() as ViewResult;

            // Assert
            Assert.IsNull(result.ViewName,
                "Expected Privacy action to return the default view (no view name specified).");
        }
    }
}
