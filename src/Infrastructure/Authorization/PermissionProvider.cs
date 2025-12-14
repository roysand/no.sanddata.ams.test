namespace Infrastructure.Authorization;

internal static class PermissionProvider
{
    // private PermissionProvider()
    // {
    //     
    // }
    public static Task<HashSet<string>> GetForUserIdAsync(Guid userId)
    {
        HashSet<string> permissionsSet = [];

        return Task.FromResult(permissionsSet);
    }
}
