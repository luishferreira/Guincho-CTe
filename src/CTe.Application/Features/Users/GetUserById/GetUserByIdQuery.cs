using CTe.Application.Common.Interfaces;

namespace CTe.Application.Features.Users.GetUserById
{
    public sealed record GetUserByIdQuery(int Id) : IQuery<UserResponse>;
}
