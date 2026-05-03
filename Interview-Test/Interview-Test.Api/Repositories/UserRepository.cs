using Interview_Test.Infrastructure;
using Interview_Test.Models;
using Interview_Test.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Interview_Test.Repositories;

public class UserRepository : IUserRepository
{
    private readonly InterviewTestDbContext _context;
    public UserRepository(InterviewTestDbContext context)
    {
        _context = context;
    }
    public dynamic GetUserById(string userId)
    {
        var userEntity = _context.UserTb
        .Include(u => u.UserProfile)
        .Include(u => u.UserRoleMappings)
            .ThenInclude(m => m.Role)
            .ThenInclude(r => r.Permissions)
        .FirstOrDefault(u => u.UserId == userId);

        if (userEntity == null) return null;

        var result = new
        {
            id = userEntity.Id.ToString().ToUpper(),
            userId = userEntity.UserId,
            username = userEntity.Username,
            firstName = userEntity.UserProfile?.FirstName,
            lastName = userEntity.UserProfile?.LastName,
            age = userEntity.UserProfile?.Age,
            roles = userEntity.UserRoleMappings.Select(m => new
            {
                roleId = m.Role.RoleId,
                roleName = m.Role.RoleName
            }).ToList(),
            permissions = userEntity.UserRoleMappings
                .SelectMany(m => m.Role.Permissions)
                .Select(p => p.Permission)
                .Distinct()
                .OrderBy(a => a)
                .ToList()
        };

        return result;
    }

    public int CreateUser(UserModel user)
    {
        int result = 0;
        var strategy = _context.Database.CreateExecutionStrategy();

        if (_context.UserTb.Any(u => u.Id == user.Id)) return 0;

        strategy.Execute(() =>
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var roles = user.UserRoleMappings.Select(m => m.Role).DistinctBy(r => r.RoleId).ToList();

                _context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT RoleTb ON");

                foreach (var role in roles)
                {
                    if (!_context.RoleTb.Any(r => r.RoleId == role.RoleId))
                    {
                        _context.RoleTb.Add(role);
                        _context.SaveChanges();
                    }
                    else
                    {
                        var existingRole = _context.RoleTb.First(r => r.RoleId == role.RoleId);
                        foreach (var mapping in user.UserRoleMappings.Where(m => m.Role.RoleId == role.RoleId))
                        {
                            mapping.Role = existingRole;
                        }
                    }
                }

                _context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT RoleTb OFF");

                _context.UserTb.Add(user);
                result = _context.SaveChanges();

                transaction.Commit();
            }
            catch (Exception)
            {
                transaction.Rollback();
                throw;
            }
        });

        return result;
    }

    public dynamic GetAll()
    {
        var userEntities = _context.UserTb
        .Include(u => u.UserProfile)
        .Include(u => u.UserRoleMappings)
            .ThenInclude(m => m.Role)
            .ThenInclude(r => r.Permissions)
        .ToList();

        if (userEntities == null || !userEntities.Any()) return new List<dynamic>();

        var result = userEntities.Select(user => new
        {
            id = user.Id.ToString().ToUpper(),
            userId = user.UserId,
            username = user.Username,
            firstName = user.UserProfile?.FirstName,
            lastName = user.UserProfile?.LastName,
            age = user.UserProfile?.Age,

            rolesCount = user.UserRoleMappings.Count(),

            permissionsCount = user.UserRoleMappings
                .SelectMany(m => m.Role.Permissions)
                .Select(p => p.Permission)
                .Distinct()
                .Count()
        })
        .Cast<dynamic>()
        .ToList();

        return result;
    }
}