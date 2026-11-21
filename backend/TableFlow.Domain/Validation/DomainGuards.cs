using System;
using System.Collections.Generic;
using System.Text;

namespace TableFlow.Domain.Validation
{
    internal static class DomainGuards
    {
        internal static void RequirePositiveId(int id, string parameterName)
        {
            if(id <= 0)
            {
                throw new ArgumentOutOfRangeException(parameterName, "Identifier must be positive integer.");
            }
        }
    }
}
