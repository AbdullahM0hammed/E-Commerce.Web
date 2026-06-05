using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.OrderModule;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Persistence.Data.Dbcontexts;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace E_Commerce.Persistence.Data.DataSeed
{
    public class DataSeeding : IDataInitiatizer  
    {
        private readonly StoreDbContext _dbContext;

        public DataSeeding(StoreDbContext dbContext)  
        {
            _dbContext = dbContext;
        }

        public async Task InitializeAsync()
        {
            try
            {
                var HasProducts =await _dbContext.Products.AnyAsync();
                var HasBrands = await _dbContext.ProductBrands.AnyAsync();
                var HasTypes = await _dbContext.ProductTypes.AnyAsync();
                var HasDeliveryMethods = await _dbContext.Set<DeliveryMethod>().AnyAsync();
                if (HasProducts && HasBrands && HasTypes && HasDeliveryMethods) return;

                if (!HasBrands)
                   await SeedDataFromJsonAsync<ProductBrand, int>( "brands.json",  _dbContext.ProductBrands);

                if (!HasTypes)
                    await SeedDataFromJsonAsync<ProductType, int>( "types.json",  _dbContext.ProductTypes);

                await _dbContext.SaveChangesAsync();

                if (!HasProducts)
                    await SeedDataFromJsonAsync<Product, int>( "products.json",  _dbContext.Products);
                if (!HasDeliveryMethods)
                    await SeedDataFromJsonAsync<DeliveryMethod, int>( "delivery.json",  _dbContext.Set<DeliveryMethod>());

                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(value: $"Data Seeding Failed : {ex}");
            }
        }  

        private async Task SeedDataFromJsonAsync<T, TKey>(string fileName, DbSet<T> dbset)
            where T : BaseEntity<TKey>
        {
            var filePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "..",
                "E Commerce.Persistence",
                "Data", "DataSeed", "JSONFiles", fileName);

            if (!File.Exists(path: filePath)) return;  

            try
            {
                using var dataStream = File.OpenRead(path: filePath);

                var data =await JsonSerializer.DeserializeAsync<List<T>>(utf8Json: dataStream,options: new JsonSerializerOptions()
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (data is not null)
                   await dbset.AddRangeAsync(entities: data);
            }
            catch (Exception ex)
            {
                Console.WriteLine(value: $"Error While Reading JSON File {ex}");
            }
        }
    }
}