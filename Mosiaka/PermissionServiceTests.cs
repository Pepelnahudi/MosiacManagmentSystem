using NUnit.Framework;
using MosaicManagementSystem.Services;
using MosaicManagementSystem.Models;

namespace Mosiaka
{
    [TestFixture]
    public class PermissionServiceTests
    {
        private PermissionService _permissionService = null!;

        [SetUp]
        public void Setup()
        {
            _permissionService = new PermissionService();
        }

        [Test]
        public void HasPermission_AdminHasFullAccess_ReturnsTrue()
        {
            // Act & Assert
            Assert.That(_permissionService.HasPermission("администратор", Permissions.ViewPartners), Is.True);
            Assert.That(_permissionService.HasPermission("администратор", Permissions.EditEmployees), Is.True);
            Assert.That(_permissionService.HasPermission("администратор", Permissions.SystemAdmin), Is.True);
        }

        [Test]
        public void HasPermission_PartnerLimitedAccess_ReturnsCorrectValues()
        {
            // Act & Assert
            Assert.That(_permissionService.HasPermission("партнер", Permissions.ViewProducts), Is.True);
            Assert.That(_permissionService.HasPermission("партнер", Permissions.CreateOrders), Is.True);
            Assert.That(_permissionService.HasPermission("партнер", Permissions.EditEmployees), Is.False);
        }

        [Test]
        public void CanAccessModule_ManagerCannotAccessEmployees_ReturnsFalse()
        {
            // Act & Assert
            Assert.That(_permissionService.CanAccessModule("менеджер", "Сотрудники"), Is.False);
        }

        [TearDown]
        public void Teardown()
        {
            _permissionService = null!;
        }
    }
}