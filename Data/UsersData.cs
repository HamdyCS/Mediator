using Mediator.Properties.Dtos;

namespace Mediator.Data
{
    public static class UsersData
    {
        public static List<UserDto> Users = new()
        {
            new UserDto
            {
                Id = 1,
                Name = "Hamdy Khaled"
            },
            new UserDto
            {
                Id= 2,
                Name = "Mohamed Ahmed"
            },
             new UserDto {
                 Id= 3,
                 Name = "Ali Hussan"
            }

        };
    }
}
