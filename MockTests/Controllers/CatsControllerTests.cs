//using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR.Protocol;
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
            Mock<CatsController> controller = new Mock<CatsController>(serviceMock.Object) { CallBase = true };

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
            // Arrange
            // Mocks
            Mock<CatsService> serviceMock = new Mock<CatsService>();
            Mock<CatsController> controller = new Mock<CatsController>(serviceMock.Object) { CallBase = true };

            CatOwner bob = new CatOwner
            {
                Id = "1"
            };

            Cat chat = new Cat
            {
                Id = 1,
                Name = "catTest",
                CuteLevel = Cuteness.Amazing,
                CatOwner = bob
            };

            // Service Mock Set up
            serviceMock.Setup(x => x.Get(It.IsAny<int>())).Returns(chat);

            // Controller Mock Set up
            controller.Setup(c => c.UserId).Returns("1");

            // Act
            var actionResult = controller.Object.DeleteCat(1);
            var result = actionResult.Result as BadRequestObjectResult;

            // Assert
            Assert.IsNotNull(result);

            Assert.AreEqual("Cat is too cute", result.Value);
        }

        [TestMethod]
        public void Delete_Ok()
        {
            // Arrange
            // Mocks
            Mock<CatsService> serviceMock = new Mock<CatsService>();
            Mock<CatsController> controller = new Mock<CatsController>(serviceMock.Object) { CallBase = true };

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

            // Service Mock Set up
            serviceMock.Setup(x => x.Get(It.IsAny<int>())).Returns(chat);
            serviceMock.Setup(x => x.Delete(It.IsAny<int>())).Returns(chat);

            // Controller Mock Set up
            controller.Setup(c => c.UserId).Returns("1");

            // Act
            var actionResult = controller.Object.DeleteCat(1);
            var result = actionResult.Result as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);

            Cat? catresult = (Cat?)result!.Value;
            Assert.AreEqual(chat.Id, catresult!.Id);
        }

        [TestMethod]
        public void Delete_Code18()
        {
            // Arrange
            // Mocks
            Mock<CatsService> serviceMock = new Mock<CatsService>();
            Mock<CatsController> controller = new Mock<CatsController>(serviceMock.Object) { CallBase = true };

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

            // Service Mock Set up
            serviceMock.Setup(x => x.Get(It.IsAny<int>())).Throws(new Code18Exception());

            // Controller Mock Set up
            controller.Setup(c => c.UserId).Returns("1");

            // Act
            var actionResult = controller.Object.DeleteCat(1);
            var result = actionResult.Result as UnauthorizedResult;

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void ChiffreChanceux_Ok()
        {
            // Arrange
            // Mocks
            Mock<CatsService> serviceMock = new Mock<CatsService>();
            Mock<CatsController> controller = new Mock<CatsController>(serviceMock.Object) { CallBase = true };

            // Service Mock Set up
            serviceMock.SetupSequence(s => s.ChiffreChanceux()).Returns(33).Returns(42).Returns(67);

            // Act
            var actionResult1 = controller.Object.ChiffreChanceux();
            var result1 = actionResult1.Result as OkObjectResult;

            var actionResult2 = controller.Object.ChiffreChanceux();
            var result2 = actionResult2.Result as OkObjectResult;

            var actionResult3 = controller.Object.ChiffreChanceux();
            var result3 = actionResult3.Result as OkObjectResult;

            // Assert
            Assert.IsNotNull(result1);
            Assert.IsNotNull(result2);
            Assert.IsNotNull(result3);
            Assert.AreEqual(33, result1.Value);
            Assert.AreEqual(42, result2.Value);
            Assert.AreEqual(67, result3.Value);
        }
    }
}
