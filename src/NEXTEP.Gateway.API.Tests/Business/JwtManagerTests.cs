using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using NEXTEP.Gateway.API.Business;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using Xunit;

namespace NEXTEP.Gateway.API.Tests
{
    public class JwtManagerTests
    {
        readonly JwtManager manager = new JwtManager();
        private readonly string secretKey = "This is the secret jwt manager key.";
        
        [Fact]
        public void ValidateToken_ValidJwtToken_Validates()
        {
            string token = manager.GenerateToken("john.smith@nextepsystems.com", secretKey, true);
            KeyValuePair<ClaimsPrincipal, bool> result = manager.ValidateToken(token, secretKey);
            Assert.True(result.Value);
        }

        [Fact]
        public void GenerateToken_AuthorizedPermissionsPassed_PermissionsPopulated()
        {
            List<PermissionsValue> permissionsValues = new List<PermissionsValue>();
            permissionsValues.Add(new PermissionsValue { PermissionRight = 0, PermissionType = 100 });

            string token = manager.GenerateToken("john.smith@nextepsystems.com", secretKey, true, permissionsValues);
            KeyValuePair<ClaimsPrincipal, bool> result = manager.ValidateToken(token, secretKey);
            List<Claim> permissionClaims = result.Key.Claims.Where(x => x.Type == "Permissions").ToList();
            Assert.True(permissionClaims.Count == 1);
            PermissionsValue value = JsonConvert.DeserializeObject<PermissionsValue>(permissionClaims[0].Value);
            Assert.True(value.PermissionRight == 0);
            Assert.True(value.PermissionType == 100);
        }

        [Fact]
        public void GenerateToken_AuthorizedPermissionsNotPassed_PermissionsNotPopulated()
        {
            string token = manager.GenerateToken("john.smith@nextepsystems.com", secretKey, true);
            KeyValuePair<ClaimsPrincipal, bool> result = manager.ValidateToken(token, secretKey);
            List<Claim> permissionClaims = result.Key.Claims.Where(x => x.Type == "Permissions").ToList();
            Assert.True(permissionClaims.Count == 0);
        }

        [Fact]
        public void ValidateToken_ModifiedHeader_DoesNotValidate()
        {
            string token = manager.GenerateToken("john.smith@nextepsystems.com", secretKey, true);
            var parts = token.Split('.');
            var headerDecoded = Base64UrlEncoder.Decode(parts[0]);
            //Replace the existing algo setting
            var headerEncoded = Base64UrlEncoder.Encode(headerDecoded.Replace("HS256", "None"));
            KeyValuePair<ClaimsPrincipal, bool> result = manager.ValidateToken(headerEncoded + "." + parts[1] + "." + parts[2], secretKey);
            Assert.False(result.Value);
        }

        [Fact]
        public void ValidateToken_ModifiedClaims_DoesNotValidate()
        {
            string token = manager.GenerateToken("john.smith@nextepsystems.com", secretKey, true);
            var parts = token.Split('.');
            var bodyDecoded = Base64UrlEncoder.Decode(parts[1]);
            //Replace the existing user name claim setting
            var bodyEncoded = Base64UrlEncoder.Encode(bodyDecoded.Replace("john.smith@nextepsystems.com", "james.roberts@nextepsystems.com"));
            KeyValuePair<ClaimsPrincipal, bool> result = manager.ValidateToken(parts[0] + "." + bodyEncoded + "." + parts[2], secretKey);
            Assert.False(result.Value);
        }
        
        [Fact]
        public void GetUserClaimFromExpiredToken_UnchangedToken_ReturnsValue()
        {
            string expiredToken =
            "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy5taWNyb3NvZnQuY29tL3dzLzIwMDgvMDYvaWRlbnR" +
            "pdHkvY2xhaW1zL3VzZXJkYXRhIjoiam9obi5zbWl0aEBuZXh0ZXBzeXN0ZW1zLmNvbSIsIkF1dGhvcml6ZWQiOiJUcnVlIiwibmJmI" +
            "joxNjU2NDMzNTQ4LCJleHAiOjE2NTY0MzM2MDgsImlhdCI6MTY1NjQzMzU0OCwiaXNzIjoiTkVYVEVQIEdhdGV3YXkgQVBJIn0.n6x" +
            "KVxE5IyGtZp1sKRcrnR_X-87MY5C7JsN2UWHwOnc";

            Claim claim = manager.GetUserClaimFromExpiredToken(expiredToken, secretKey);
            Assert.Equal("john.smith@nextepsystems.com", claim.Value);
        }
    }
}
