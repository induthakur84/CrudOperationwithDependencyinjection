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

        /// <summary>
        /// Retrieves a paginated, sorted, and searched list of users from the database.
        /// </summary>
        /// <param name="search">The search term to filter users by Name or Email (case-insensitive).</param>
        /// <param name="sortBy">The name of the column to sort by (e.g., "Name", "Email", "Id").</param>
        /// <param name="isDescending">True to sort in descending order; otherwise, false.</param>
        /// <param name="pageNumber">The 1-based index of the page of data to retrieve.</param>
        /// <param name="pageSize">The number of records per page.</param>
        /// <param name="totalCount">Outputs the total number of records matching the search query before pagination is applied.</param>
        /// <returns>A paginated list of Usersabc matching the search criteria.</returns>
        public IEnumerable<Usersabc> GetAll(string? search, string? sortBy, bool isDescending, int pageNumber, int pageSize, out int totalCount)
        {
            // ------------------------------------------------------------------------------------------
            // 🎓 DEFERRED EXECUTION & IQueryable:
            // We start by creating an IQueryable query expression. At this point, NO SQL query is run
            // on the database. Entity Framework Core builds the query structure, which allows us to
            // dynamically append WHERE, ORDER BY, and SKIP/TAKE clauses. The SQL query will only execute
            // when we call a terminating method like .ToList() or .Count().
            // ------------------------------------------------------------------------------------------
            var query = _context.Usersabcs.AsNoTracking().AsQueryable();

            // ------------------------------------------------------------------------------------------
            // 🚀 PERFORMANCE TIP: AsNoTracking()
            // Since this operation only reads data for displaying, we use .AsNoTracking().
            // This disables EF Core's change tracker, which significantly reduces memory consumption and
            // speeds up execution, because EF Core does not need to keep copies of these objects in memory.
            // ------------------------------------------------------------------------------------------

            // 1. SEARCHING
            // Filter records if a search term is provided.
            // The generated SQL will translate this to a SQL 'LIKE' statement (e.g., WHERE Name LIKE '%search%' OR Email LIKE '%search%').
            if (!string.IsNullOrWhiteSpace(search))
            {
                // Trim search term to avoid issues with trailing whitespaces
                string trimmedSearch = search.Trim();
                query = query.Where(u => u.Name.Contains(trimmedSearch) || u.Email.Contains(trimmedSearch));
            }

            // ------------------------------------------------------------------------------------------
            // 🔢 TOTAL COUNT CALCULATION:
            // We execute a Count() query on the database. It is vital to perform this BEFORE applying
            // pagination (Skip & Take), so that the client knows the total number of matches in the database
            // and can calculate pages accordingly.
            // ------------------------------------------------------------------------------------------
            totalCount = query.Count();

            // 2. SORTING
            // In EF Core, you must specify a sorting column. Dynamic sorting is safest and most performant 
            // when implemented with conditional routing (like a switch-case) rather than executing raw SQL strings,
            // which prevents SQL injection risks.
            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                switch (sortBy.Trim().ToLower())
                {
                    case "name":
                        query = isDescending ? query.OrderByDescending(u => u.Name) : query.OrderBy(u => u.Name);
                        break;
                    case "email":
                        query = isDescending ? query.OrderByDescending(u => u.Email) : query.OrderBy(u => u.Email);
                        break;
                    case "id":
                    default:
                        query = isDescending ? query.OrderByDescending(u => u.Id) : query.OrderBy(u => u.Id);
                        break;
                }
            }
            else
            {
                // EF Core requires a deterministic sort before applying Skip/Take (Offset pagination).
                // Defaulting to sort by Id ascending.
                query = query.OrderBy(u => u.Id);
            }

            // 3. PAGINATION
            // Skip: Skips the records from previous pages. E.g., for page 2 and page size 10, skip (2-1)*10 = 10 records.
            // Take: Restricts the result set to the current page size (e.g. 10 records).
            // This translates to SQL 'OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY' in SQL Server.
            query = query.Skip((pageNumber - 1) * pageSize).Take(pageSize);

            // ------------------------------------------------------------------------------------------
            // 🏁 EXECUTION:
            // Calling ToList() triggers the final compiled SQL query execution in SQL Server.
            // Only the requested pageSize records are loaded into web server memory.
            // ------------------------------------------------------------------------------------------
            return query.ToList();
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
