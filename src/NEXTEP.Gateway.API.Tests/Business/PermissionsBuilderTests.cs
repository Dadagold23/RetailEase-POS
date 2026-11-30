using Moq;
using NEXTEP.Gateway.API.Business;
using NEXTEP.Gateway.API.Interfaces;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace NEXTEP.Gateway.API.Tests
{
    public class PermissionsBuilderTests
    {
        [Fact]
        public void Get_FullPermissions_PopulatesPermissionValuesWithFullRights()
        {
            Mock<IPermission> permissionsMock = new Mock<IPermission>();
            permissionsMock.Setup(x => x.Get(It.IsAny<Users>(), It.IsAny<Permissions>())).Returns(PermissionRights.Full);
            PermissionsBuilder permissionsBuilder = new PermissionsBuilder(permissionsMock.Object);
            Users users = new Users();
            List<PermissionsValue> permissionsValues = permissionsBuilder.Get(users);
            Assert.True(permissionsValues.Where(x => x.PermissionType == (int)Permissions.CustomerMaintenance_Access).Count() == 1);
            Assert.True(permissionsValues.Where(x => x.PermissionType == (int)Permissions.OrderManagement_Access).Count() == 1);
            Assert.True(permissionsValues.Where(x => x.PermissionType == (int)Permissions.Dashboard_Access).Count() == 1);
            Assert.True(permissionsValues.Where(x => x.PermissionType == (int)Permissions.MenuManagement_EditPrice).Count() == 1);
            Assert.True(permissionsValues.Where(x => x.PermissionType == (int)Permissions.MenuManagement_EnableDisableItems).Count() == 1);
            Assert.True(permissionsValues.Where(x => x.PermissionType == (int)Permissions.MenuManagement_Access).Count() == 1);
            Assert.True(permissionsValues.Where(x => x.PermissionType == (int)Permissions.VoidOrder_Access).Count() == 1);
            //All of our results should be full because we mocked.
            Assert.True(permissionsValues.Where(x => x.PermissionRight == (int)PermissionRights.Full).Count() == 7);
            //We are only looking up these permissions, there should not be other results.
            Assert.True(permissionsValues.Count == 7);
        }

        [Fact]
        public void Get_ReadOnlyPermissions_PopulatesPermissionValuesWithReadOnlyRights()
        {
            Mock<IPermission> permissionsMock = new Mock<IPermission>();
            permissionsMock.Setup(x => x.Get(It.IsAny<Users>(), It.IsAny<Permissions>())).Returns(PermissionRights.ReadOnly);
            PermissionsBuilder permissionsBuilder = new PermissionsBuilder(permissionsMock.Object);
            Users users = new Users();
            List<PermissionsValue> permissionsValues = permissionsBuilder.Get(users);
            //All of our results should be full because we mocked the return. Ensuring we are using the return value.
            Assert.True(permissionsValues.Where(x => x.PermissionRight == (int)PermissionRights.ReadOnly).Count() == 7);
        }
    }
}
