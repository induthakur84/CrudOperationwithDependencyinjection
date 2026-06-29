using CrudOperationwithDependencyinjection.Entities;
using CrudOperationwithDependencyinjection.Services.IServices;
using Microsoft.EntityFrameworkCore;

namespace CrudOperationwithDependencyinjection.Services
{

    //Encapsulation 
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;
        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }
        public void Add(Usersabc user)
        {

            // here we can write all the query like update, delete, add, get data from the database.

            _context.Usersabcs.Add(user);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
           var user= _context.Usersabcs.Find(id);
            if (user != null)
            {
                _context.Usersabcs.Remove(user);
                _context.SaveChanges();
            }
        }

        //ef tracks the changes

        public IEnumerable<Usersabc> GetAll()
        {
            return _context.Usersabcs.AsNoTracking()
                .ToList();
        }

        public Usersabc GetbyId(int id)
        {
          var user = _context.Usersabcs.Find(id);
            if (user == null)
            {
                throw new Exception("User not found");
            }
            return user;
                
        }

        public void Update(Usersabc user)
        {
           var existingUser= _context.Usersabcs.Find(user.Id);
            if (existingUser == null)
            {
                throw new Exception("User not found");

            }
            existingUser.Name= user.Name;
            existingUser.Email= user.Email;
            _context.SaveChanges();
        }
    }
}
