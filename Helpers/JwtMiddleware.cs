using Country.DataAccess.Base;
using Country.Entity.Common;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace Country.Helpers
{
    public class JwtMiddleware
    {


        public static int GetUserIdFromToken(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(CommonRepositoryConstants.SecretKey);
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    // set clockskew to zero so tokens expire exactly at token expiration time (instead of 5 minutes later)
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                var jwtToken = (JwtSecurityToken)validatedToken;

                //Guid.TryParse(jwtToken.Claims.First(x => x.Type == "userId").Value, out Guid userId);
                int userId = Convert.ToInt32(jwtToken.Claims.First(x => x.Type == "userId").Value);

                return userId;
            }
            catch (Exception ex)
            {
                return 0;
            }

        }
        
        public static int GetUserIdFromRefreshToken(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(CommonRepositoryConstants.SecretKey);
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    // set clockskew to zero so tokens expire exactly at token expiration time (instead of 5 minutes later)
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                var jwtToken = (JwtSecurityToken)validatedToken;

                //Guid.TryParse(jwtToken.Claims.First(x => x.Type == "userId").Value, out Guid userId);
                int userId = Convert.ToInt32(jwtToken.Claims.First(x => x.Type == "userId").Value);

                return userId;
            }
            catch (Exception ex)
            {
                return 0;
            }

        }

        public static int GetIsUserFromToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(CommonRepositoryConstants.SecretKey);
            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                // set clockskew to zero so tokens expire exactly at token expiration time (instead of 5 minutes later)
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            var jwtToken = (JwtSecurityToken)validatedToken;

            //Guid.TryParse(jwtToken.Claims.First(x => x.Type == "userId").Value, out Guid userId);
            int isUser = Convert.ToInt32(jwtToken.Claims.First(x => x.Type == "isUser").Value);

            return isUser;
        }
        private readonly RequestDelegate _next;
        public JwtMiddleware(RequestDelegate next)
        {
            _next = next;

        }
        
        public async Task Invoke(HttpContext context, IUserLookupRepositoryInterface usersService)
        {
            var token = context.Request.Headers["Authorization"]
                .FirstOrDefault()?.Split(" ").Last();

            //if (string.IsNullOrWhiteSpace(token))
            //{
            //    context.Response.StatusCode = 419; 
            //    return;
            //}
            await attachUserToContext(context, usersService, token);

            await _next(context);
        }

        private async Task attachUserToContext(HttpContext context, IUserLookupRepositoryInterface usersService, string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(CommonRepositoryConstants.SecretKey);
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,

                    // set clockskew to zero so tokens expire exactly at token expiration time (instead of 5 minutes later)
                    ClockSkew = TimeSpan.FromDays(30),
                }, out SecurityToken validatedToken);

                var jwtToken = (JwtSecurityToken)validatedToken;
                var userId = jwtToken.Claims.First(x => x.Type == "userId").Value;


                // attach user to context on successful jwt validation
                context.Items["userId"] = userId;

                //var userModel = await usersService.Get(userId);
                //context.Items["User"] = userModel;
                ////context.Items["CompanyId"] = companyId;
            }
            catch
            {
                // do nothing if jwt validation fails
                // user is not attached to context so request won't have access to secure routes
            }
        }
    }
}
