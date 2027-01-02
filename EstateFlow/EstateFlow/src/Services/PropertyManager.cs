using EstateFlow.src.Data;
using EstateFlow.src.Models;
using EstateFlow.src.Models.Enums;
using EstateFlow.src.Models.Properties;
using EstateFlow.src.Models.Users;
using EstateFlow.src.Shared;
using Microsoft.EntityFrameworkCore;

namespace EstateFlow.src.Services
{
    public class PropertyManager
    {
        public void ValidateFinancials(decimal totalCost, decimal amountSpent)
        {
            Property.ValidateFinancials(totalCost, amountSpent);
        }

        public async Task AddAsync(Property property, User actor)
        {
            ArgumentNullException.ThrowIfNull(actor);
            ArgumentNullException.ThrowIfNull(property);

            if (!actor.HasPermission(UserPermission.ManageOwnProperties) &&
                !actor.HasPermission(UserPermission.ManageAllProperties))
            {
                throw new UnauthorizedAccessException("This account cannot add properties.");
            }

            if (!Enum.IsDefined(property.Status))
                throw new ArgumentOutOfRangeException(nameof(property), "Property status is invalid.");

            await using AppDbContext context = new();

            bool idExists = await context.Properties
                .IgnoreQueryFilters()
                .AnyAsync(p => p.Id == property.Id);
            if (idExists)
                throw new InvalidOperationException("A property with this ID already exists.");

            string developerName = property.Developer.Name.Trim();
            Developer? existingDeveloper = await context.Developers
                .FirstOrDefaultAsync(d => d.Name == developerName);

            if (existingDeveloper != null)
            {
                property.SetDeveloper(existingDeveloper);
            }

            await context.Properties.AddAsync(property);
            await context.SaveChangesAsync();
        }

        public async Task RemoveAsync(string id, User actor)
        {
            ArgumentNullException.ThrowIfNull(actor);
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Property ID is required.", nameof(id));

            bool canManageAll = actor.HasPermission(UserPermission.ManageAllProperties);
            bool canManageOwn = actor.HasPermission(UserPermission.ManageOwnProperties);

            if (!canManageAll && !canManageOwn)
                throw new UnauthorizedAccessException("This account cannot remove properties.");

            string normalizedId = id.Trim();
            await using AppDbContext context = new();

            Property? property = await context.Properties
                .FirstOrDefaultAsync(p => p.Id == normalizedId);
            if (property == null)
                throw new InvalidOperationException("Property was not found.");

            if (!canManageAll && !string.Equals(property.OwnerId, actor.UserId, StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("You can only remove properties that you own.");

            property.MarkDeleted();
            await context.SaveChangesAsync();
        }

        public async Task<Property?> FindByIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Property ID is required.", nameof(id));

            string normalizedId = id.Trim();
            await using AppDbContext context = new();

            return await context.Properties
                .AsNoTracking()
                .Include(p => p.Developer)
                .FirstOrDefaultAsync(p => p.Id == normalizedId);
        }

        public async Task<IReadOnlyList<Property>> FindByExactNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Property name is required.", nameof(name));

            string normalizedName = name.Trim();
            await using AppDbContext context = new();

            return await context.Properties
                .AsNoTracking()
                .Include(p => p.Developer)
                .Where(p => p.Name == normalizedName)
                .OrderBy(p => p.Id)
                .ToListAsync();
        }

        public async Task<PagedResult<Property>> GetAllPagedAsync(int pageNumber, int pageSize = 5)
        {
            await using AppDbContext context = new();

            IQueryable<Property> query = context.Properties
                .AsNoTracking()
                .Include(p => p.Developer);

            return await BuildPagedResultAsync(query, pageNumber, pageSize);
        }

        public async Task<PagedResult<Property>> GetAvailablePagedAsync(int pageNumber, int pageSize = 5)
        {
            await using AppDbContext context = new();

            IQueryable<Property> query = context.Properties
                .AsNoTracking()
                .Include(p => p.Developer)
                .Where(p => p.Status == PropertyStatus.Available);

            return await BuildPagedResultAsync(query, pageNumber, pageSize);
        }

        public async Task<PagedResult<Property>> GetSoldPagedAsync(int pageNumber, int pageSize = 5)
        {
            await using AppDbContext context = new();

            IQueryable<Property> query = context.Properties
                .AsNoTracking()
                .Include(p => p.Developer)
                .Where(p => p.Status == PropertyStatus.Sold);

            return await BuildPagedResultAsync(query, pageNumber, pageSize);
        }

        public async Task<PagedResult<Property>> FindByTypePagedAsync(string propertyType, int pageNumber, int pageSize = 5)
        {
            if (string.IsNullOrWhiteSpace(propertyType))
                throw new ArgumentException("Enter a property type.", nameof(propertyType));

            string normalizedType = propertyType.Trim().Replace(" ", "");
            await using AppDbContext context = new();

            IQueryable<Property> query = context.Properties
                .AsNoTracking()
                .Include(p => p.Developer)
                .Where(p => EF.Property<string>(p, "PropertyType").Contains(normalizedType));

            return await BuildPagedResultAsync(query, pageNumber, pageSize);
        }

        public async Task RestoreSoldPropertyAsync(string id, User actor)
        {
            ArgumentNullException.ThrowIfNull(actor);
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Property ID is required.", nameof(id));
            if (!actor.HasPermission(UserPermission.ManageAllProperties))
                throw new UnauthorizedAccessException("Only a System Admin can restore a sold property.");

            string normalizedId = id.Trim();
            await using AppDbContext context = new();

            Property? property = await context.Properties
                .FirstOrDefaultAsync(p => p.Id == normalizedId);
            if (property == null)
                throw new InvalidOperationException("Property was not found.");

            if (property.Status == PropertyStatus.Available)
                throw new InvalidOperationException("This property is already available.");

            property.SetStatus(PropertyStatus.Available);
            await context.SaveChangesAsync();
        }

        public async Task<Purchase> BuyByIdAsync(string id, User buyer)
        {
            EnsureCanBuy(buyer);
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Property ID is required.", nameof(id));

            string normalizedId = id.Trim();
            await using AppDbContext context = new();

            Buyer? trackedBuyer = await context.Users
                .OfType<Buyer>()
                .FirstOrDefaultAsync(b => b.UserId == buyer.UserId);
            if (trackedBuyer == null)
                throw new InvalidOperationException("Buyer account was not found.");

            Property? property = await context.Properties
                .Include(p => p.Developer)
                .FirstOrDefaultAsync(p => p.Id == normalizedId);
            if (property == null)
                throw new InvalidOperationException("Property was not found.");

            await using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                MarkSold(property);

                Purchase purchase = new(property, trackedBuyer, DateTime.UtcNow);
                trackedBuyer.AddPurchase(purchase);
                await context.Purchases.AddAsync(purchase);

                await context.SaveChangesAsync();
                await transaction.CommitAsync();
                return purchase;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private static async Task<PagedResult<Property>> BuildPagedResultAsync(
            IQueryable<Property> query,
            int pageNumber,
            int pageSize)
        {
            int safePage = pageNumber < 1 ? 1 : pageNumber;
            int safeSize = pageSize < 1 ? 5 : pageSize;

            int totalCount = await query.CountAsync();
            List<Property> items = await query
                .OrderBy(p => p.Id)
                .Paginate(safePage, safeSize)
                .ToListAsync();

            return new PagedResult<Property>(items.AsReadOnly(), totalCount, safePage, safeSize);
        }

        private static void EnsureCanBuy(User buyer)
        {
            ArgumentNullException.ThrowIfNull(buyer);
            if (buyer is not Buyer || !buyer.HasPermission(UserPermission.PurchaseProperties))
                throw new UnauthorizedAccessException("Only a Buyer account can purchase a property.");
        }

        private static void MarkSold(Property property)
        {
            if (property.Status != PropertyStatus.Available)
                throw new InvalidOperationException("That property has already been sold.");

            property.SetStatus(PropertyStatus.Sold);
        }
    }
}