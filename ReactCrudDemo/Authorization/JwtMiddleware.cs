using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using ReactCrudDemo.Authorization;
using ReactCrudDemo.Services;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MicroServices.Authorization
{
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;

        public JwtMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, IUserService userService, IJwtUtils jwtUtils)
        {
            try
            {
                var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var userId = jwtUtils.ValidateToken(token);
                if (userId != null)
                {
                    // attach user to context on successful jwt validation
                    context.Items["User"] = userService.GetById(userId.Value);
                }

                await _next(context);
            }
            catch (Exception ex) {
                throw ex;
            }
        }
    }
}