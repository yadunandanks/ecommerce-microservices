using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OrderService.API.Execeptions
{
    public class AppExceptions
    {
         public class NotFoundException    : Exception { public NotFoundException(string msg) : base(msg) {} }
public class ConflictException    : Exception { public ConflictException(string msg) : base(msg) {} }
public class UnauthorizedException: Exception { public UnauthorizedException(string msg) : base(msg) {} }
public class ForbiddenException   : Exception { public ForbiddenException(string msg) : base(msg) {} }


    }
}