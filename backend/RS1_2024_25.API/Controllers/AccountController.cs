using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RS1_2024_25.API.Data;
using RS1_2024_25.API.Data.Models;
using RS1_2024_25.API.DTOs;
using RS1_2024_25.API.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace RS1_2024_25.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController(ApplicationDbContext dbContext, ITokenService tokenService) : ControllerBase
    {
        [AllowAnonymous]
        [HttpPost("register/volunteer")]

        public async Task<ActionResult<RegisterResponseDto>> Register(RegisterVolunteerDto registerVolunteerDto, CancellationToken cancellationToken = default)
        {
            //validation

            if(string.IsNullOrEmpty(registerVolunteerDto.Email) == true ||
               string.IsNullOrEmpty(registerVolunteerDto.Password) == true ||
               string.IsNullOrEmpty(registerVolunteerDto.PhoneNumber) == true ||
               registerVolunteerDto.RoleId == 0 ||
               string.IsNullOrEmpty(registerVolunteerDto.FirstName) == true ||
               string.IsNullOrEmpty(registerVolunteerDto.LastName) == true) 
            {
                return BadRequest("Some of required fields are not filled");
            }

            if (await EmailExists(registerVolunteerDto.Email))
                return BadRequest("The account with the entered email already exists");
            
            
            using var hmac = new HMACSHA512();

            var passwordHash=hmac.ComputeHash(Encoding.UTF8.GetBytes(registerVolunteerDto.Password));
            var passwordSalt = hmac.Key;



            var newVolunteer = new Volunteer
            {
                Email = registerVolunteerDto.Email,
                PasswordHash = Convert.ToBase64String(passwordHash),
                PasswordSalt=Convert.ToBase64String(passwordSalt),
                PhoneNumber = registerVolunteerDto.PhoneNumber,
                RoleId=registerVolunteerDto.RoleId,
                FirstName=registerVolunteerDto.FirstName,
                LastName=registerVolunteerDto.LastName,
                DateOfRegistration = DateTime.UtcNow,
                City=registerVolunteerDto.City,
                Country=registerVolunteerDto.Country,
                DateOfBirth=registerVolunteerDto.DateOfBirth,
                Gender=registerVolunteerDto.Gender
                
                
            };
            
            dbContext.AppUsers.Add(newVolunteer);
            await dbContext.SaveChangesAsync(cancellationToken);

            return  new RegisterResponseDto { Email=newVolunteer.Email, Id=newVolunteer.Id, Token=tokenService.CreateToken(newVolunteer)};
        }

        private async Task<bool> EmailExists(string email, CancellationToken cancellationToken=default)
        {
            return await dbContext.AppUsers.AnyAsync(u=>u.Email == email, cancellationToken);
        }

        [AllowAnonymous]
        [HttpPost("login")]

        public async Task<ActionResult<LoginResponseDto>> Login (LoginDto loginDto, CancellationToken cancellationToken = default)
        {
            //validation

            if (string.IsNullOrEmpty(loginDto.Email)==true   || string.IsNullOrEmpty(loginDto.Password) == true)
                return BadRequest("You need to enter both, email and password");


            var user=await dbContext.AppUsers.FirstOrDefaultAsync(x=>
            x.Email== loginDto.Email,cancellationToken);

            if (user==null)
            {
                return Unauthorized("The user with the entered data does not exist");
            }

            byte[] storedPasswordHash = Convert.FromBase64String(user.PasswordHash);
            byte[] storedPasswordSalt = Convert.FromBase64String(user.PasswordSalt);

            using var hmac = new HMACSHA512(storedPasswordSalt);

            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(loginDto.Password));

            for(int i = 0; i < computedHash.Length; i++)
            {
                if (computedHash[i] != storedPasswordHash[i])
                    return Unauthorized("Invalid password");
            }

            return new LoginResponseDto
            {
                Id = user.Id,
                Email = user.Email,
                Token = tokenService.CreateToken(user)

            };

        }

    }
}
