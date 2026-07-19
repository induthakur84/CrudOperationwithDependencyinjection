using CrudOperationwithDependencyinjection.Entities;
using System.Net.Http.Headers;

namespace CrudOperationwithDependencyinjection.Services.IServices
{

    //we are acheive dependency injection with the help of interface, abstraction

    // we are able to acheive multiple inheritance with the interface.
    public interface IUserService
    {
        IEnumerable<Usersabc> GetAll(string? search, string? sortBy, bool isDescending, int pageNumber, int pageSize, out int totalCount);
        Usersabc GetbyId(int id);
        void Add(Usersabc user);    
        void Update(Usersabc user);
        void Delete(int id);

      //  Usersabc GetbyName(string name);

    }

    //abstraction
}


//O- open closed principle




//I - interface segrategation principle
