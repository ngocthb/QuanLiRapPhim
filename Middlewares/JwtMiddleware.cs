using System.IdentityModel.Tokens.Jwt;

namespace quanlirapphim.Middlewares
{
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;

        public JwtMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            string authorization = context.Request.Headers["Authorization"];

            if (!string.IsNullOrEmpty(authorization) &&
                authorization.StartsWith("Bearer "))
            {
                string token = authorization.Substring(7);

                JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();

                var jwtToken = handler.ReadJwtToken(token);

                var userIdClaim = jwtToken.Claims
                    .FirstOrDefault(x => x.Type == "UserId");

                if (userIdClaim != null)
                {
                    context.Items["UserId"] = userIdClaim.Value;
                }
            }

            await _next(context);
        }

    }
}
