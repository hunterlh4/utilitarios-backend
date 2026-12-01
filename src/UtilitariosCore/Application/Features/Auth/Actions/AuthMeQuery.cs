using UtilitariosCore.Application.Features.Auth.Dtos;
using UtilitariosCore.Domain.Interfaces;
using UtilitariosCore.Shared.Requests;
using UtilitariosCore.Shared.Responses;
using MediatR;

namespace UtilitariosCore.Application.Features.Auth.Actions;

public class AuthMeQuery : IRequest<Result<AuthMeDto>>
{
    internal sealed class Handler(
        IUserRepository userRepository,
        // IPermissionRepository permissionRepository, // TODO: Implementar permisos más adelante
        IAuthContext authContext) : IRequestHandler<AuthMeQuery, Result<AuthMeDto>>
    {
        public async Task<Result<AuthMeDto>> Handle(AuthMeQuery request, CancellationToken cancellationToken)
        {
            var userId = authContext.UserId;

            var user = await userRepository.GetUserById(userId);

            if (user == null)
            {
                return Errors.NotFound();
            }

            // var permissions = await permissionRepository.GetPermissionsByUserId(userId);
            // List<string> permissionsList = permissions.Select(x => x.ActionName).ToList();

            var displayName = user.Detail != null 
                ? $"{user.Detail.FirstName} {user.Detail.LastName}".Trim()
                : null;

            var response = new AuthMeDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Detail?.Email,
                DisplayName = !string.IsNullOrEmpty(displayName) ? displayName : user.Username,
                Permissions = [] // Permisos vacíos por ahora
            };

            return response;
        }
    }
}