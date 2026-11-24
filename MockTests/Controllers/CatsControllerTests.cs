//using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using mock.depart.Controllers;
using mock.depart.Models;
using mock.depart.Services;
using mock.Exceptions;
using Moq;

namespace MockTests.Controllers
{
    [TestClass()]
    public class CatsControllerTests
    {
        [TestMethod]
        public void Delete_CatNotFound()
        {
            // Arrange
            // Mocks
            Mock<CatsService> serviceMock = new Mock<CatsService>();
            Mock<CatsController> controller = new Mock<CatsController>(serviceMock.Object) { CallBase = true };

            // Service Mock Set up
            serviceMock.Setup(x => x.Get(It.IsAny<int>())).Returns(value: null);

            // Controller Mock Set up
            controller.Setup(c => c.UserId).Returns("1");

            // Act
            var actionResult = controller.Object.DeleteCat(0);
            var result = actionResult.Result as NotFoundResult;

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void Delete_WrongOwner()
        {
            // Arrange
            // Mocks
            Mock<CatsService> serviceMock = new Mock<CatsService>();
            Mock<CatsController> controller = new Mock<CatsController>() { CallBase = true };

            // Service
            CatOwner bob = new CatOwner
            {
                Id = "1"
            };

            Cat chat = new Cat
            {
                Id = 1,
                Name = "catTest",
                CuteLevel = 0,
                CatOwner = bob
            };

            serviceMock.Setup(x => x.Get(It.IsAny<int>())).Returns(chat);

            // Controller
            controller.Setup(x => x.UserId).Returns("2");

            //Act
            var actionResult = controller.Object.DeleteCat(chat.Id);
            var result = actionResult.Result as BadRequestObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Cat is not yours", result.Value);
        }

        [TestMethod]
        public void Delete_TooCute()
        {

        }

        [TestMethod]
        public void Delete_Ok()
        {

        }

        [TestMethod]
        public void Delete_Code18()
        {

        }

        [TestMethod]
        public void ChiffreChanceux_Ok()
        {

        }
    }
}
