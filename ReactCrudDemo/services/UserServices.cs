
using System.Collections.Generic;
using System.Linq;
using MicroServices.Models.Users;
using DAL.ViewModel;

using System;
using System.Security.Cryptography;
using System.Text;
using ReactCrudDemo.Models;
using ReactCrudDemo.Authorization;
using ReactCrudDemo.ViewModel;
using ReactCrudDemo.Models.Users;

namespace ReactCrudDemo.Services
{
    public interface IUserService
    {
        AuthenticateResponse Authenticate(LoginViewModel model);
        IEnumerable<ApplicationUser> GetAll();
        ApplicationUser GetById(int id);
        void Register(RegisterRequest model);
        void Update(int id, UpdateRequest model);
        void Delete(int id);
    }

    public class UserService : IUserService
    {
        private myTestDBContext _context;
        private IJwtUtils _jwtUtils;
        //private readonly IMapper _mapper;

        public UserService(
            myTestDBContext context,
            IJwtUtils jwtUtils)
        {
            _context = context;
            _jwtUtils = jwtUtils;
        }

        public AuthenticateResponse Authenticate(LoginViewModel model)
        {
            var user = _context.Users.Where(x => x.Email == model.Email).FirstOrDefault();
            //var user11 = _context.Heroes.ToList();

            // validate

            var bytes = new UTF8Encoding().GetBytes(model.Password);
            var hashBytes = System.Security.Cryptography.MD5.Create().ComputeHash(bytes);
            if (user == null || (user.PasswordHash == Convert.ToBase64String(hashBytes)))
                throw new Exception("Username or password is incorrect");

            // authentication successful
            ApplicationUser userr = new ApplicationUser() {  FullName = user.FullName,UserId=user.UserId,Email=user.Email, PasswordHash = user.PasswordHash };
            var response = new AuthenticateResponse() { 
              email=userr.Email,
               Id=userr.UserId
            };

            response.JwtToken = _jwtUtils.GenerateToken(userr);
            return response;
        }

        public IEnumerable<ApplicationUser> GetAll()
        {
            //return _context.Users;
            throw new Exception("gdfgdfgd");
        }

        public ApplicationUser GetById(int id)
        {
            return getUser(id);
        }

        public void Register(RegisterRequest model)
        {
        }

        public void Update(int id, UpdateRequest model)
        {
            throw new Exception("Username or password is incorrect");
        }

        public void Delete(int id)
        {
            throw new Exception("Username or password is incorrect");
        }

        // helper methods

        private ApplicationUser getUser(int id)
        {
            var user = _context.Users.Find(id);
            return user;
        }
    }
}
