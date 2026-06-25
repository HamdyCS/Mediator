using Mediator.Properties.Dtos;

namespace Mediator.Contracks
{
    public interface IUserRepository
    {
        UserDto AddNew(UserDto user);

        UserDto? GetById(long Id);

        IEnumerable<UserDto> GetAll(int pageNumber,int pageSize);
    }
}