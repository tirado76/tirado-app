namespace TiradoApp.WebApi.Entities
{
    public class RolesEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Navigation property
        public ICollection<UsersEntity> UsersEntity { get; set; } = new List<UsersEntity>();
    }
}
