using ECommerce.Application.DTOs.UserDto;

namespace ECommerce.Infrastructure.Entity;

public interface IUserMapper
{
     UserResponceDto FromModel(AppUser? user);
     IEnumerable<UserResponceDto> FromModels(IEnumerable<AppUser> users);
}

public  class UserMapper : IUserMapper
{
    public  UserResponceDto FromModel(AppUser? user)
    {
        if (user is null)
            throw new ArgumentNullException(nameof(user), "Cannot create Response from NULL User");

        var responce = new UserResponceDto
        {
            Email = user.Email,
            ID = user.Id,
            FullName = user.FullName

        };



        return responce;
    }


    public  IEnumerable<UserResponceDto> FromModels(IEnumerable<AppUser> users)
    {

        if (users == null)
            throw new ArgumentNullException(nameof(users));


        return users.Select(FromModel);

    }

}
