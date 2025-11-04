using AutoMapper;
using WebApiFoad2025.Entities;
using WebApiFoad2025.Helpers;
using WebApiFoad2025.Models.UserColis;

namespace WebApiFoad2025.Services
{
    public interface IUserColisService
    {
        IEnumerable<UserColis> GetAll();
        UserColis GetById(int id);
        void Create(CreateRequest model);
        void Update(int id, UpdateRequest model);
        void Delete(int id);
    }
    public class UserColisService : IUserColisService
    {
        private BdTracking01Context _context;
        private readonly IMapper _mapper;

        public UserColisService(
            BdTracking01Context context,
            IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IEnumerable<UserColis> GetAll()
        {
            return _context.UserColis ;
        }

        public UserColis GetById(int id)
        {
            return getUserColis(id);
        }

        public void Create(CreateRequest model)
        {
            // validate 
            if (_context.UserColis.Any(x => x.EmailUserColis == model.EmailUserColis))
                throw new AppException("User with the email '" + model.EmailUserColis + "'already exists");

            // map model to new user object 
            var user = _mapper.Map<UserColis>(model);

            // hash password 
          //  user.PasswordHash = BCrypt.HashPassword(model.Password);

            // save user 
            _context.UserColis.Add(user);
            _context.SaveChanges();
        }

        public void Update(int id, UpdateRequest model)
        {
            var user = getUserColis(id);

            // validate 
            if (model.EmailUserColis != user.EmailUserColis && _context.UserColis.Any(x => x.EmailUserColis ==
    model.EmailUserColis))
                throw new AppException("User with the email '" + model.EmailUserColis + "' already exists"); 
    
       

            // copy model to user and save 
            _mapper.Map(model, user);
            _context.UserColis.Update(user);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var user = getUserColis(id);
            _context.UserColis.Remove(user);
            _context.SaveChanges();
        }

        // helper methods 

        private UserColis getUserColis(int id)
        {
            var user = _context.UserColis.Find(id);
            if (user == null) throw new KeyNotFoundException("Ce user n existe pas");
            return user;
        }
    }
}
