using Mediator.Contracks;
using Mediator.Data;
using Mediator.Properties.Dtos;

namespace Mediator.Repositories
{
    public class UserRepository : IUserRepository
    {

        public UserDto? GetById(long Id)
        {
            var user = UsersData.Users.FirstOrDefault(x => x.Id == Id);
            return user;
        }

        public UserDto AddNew(UserDto user)
        {
            user.Id = UsersData.Users.Count + 1;

            UsersData.Users.Add(user);
            return user;
        }

        public IEnumerable<UserDto> GetAll(int pageNumber, int pageSize)
        {
            if (pageNumber == 0 || pageSize == 0)
                return UsersData.Users;

            return UsersData.Users.Skip((pageNumber - 1) * pageSize).Take(pageSize).OrderBy(x => x.Id);
        }
    }
}
