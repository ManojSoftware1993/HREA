using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRApplocation.Util
{
    public class Permisions
    {
        public bool checkIsAdmin(System.Security.Claims.ClaimsIdentity identity)
        {
            bool result = false;
            IEnumerable<System.Security.Claims.Claim> claims = identity.Claims;
            foreach (var claim in claims)
            {
                if (claim.Type == "Role" && claim.Value == "Admin")
                {
                    result = true;

                }
            }
            return result;
        }
    }
}