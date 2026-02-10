using Elastic.Clients.Elasticsearch;
using NetStarter.Product.Domain.Entities;

namespace NetStarter.Product.Infrastructure.Elasticsearch;

public interface IProductSearchService
{
    Task IndexProductAsync(ProductEntity product);
    Task<IEnumerable<ProductEntity>> SearchAsync(string query, int page = 1, int pageSize = 10);
    Task DeleteProductFromIndexAsync(Guid productId);
}

public class ElasticsearchProductService : IProductSearchService
{
    private readonly ElasticsearchClient _client;
    private const string IndexName = "netstarter-products";

    public ElasticsearchProductService(ElasticsearchClient client)
    {
        _client = client;
    }

    public async Task IndexProductAsync(ProductEntity product)
    {
        await _client.IndexAsync(product, idx => idx.Index(IndexName).Id(product.Id.ToString()));
    }

    public async Task<IEnumerable<ProductEntity>> SearchAsync(string query, int page = 1, int pageSize = 10)
    {
        var response = await _client.SearchAsync<ProductEntity>(s => s
            .Index(IndexName)
            .From((page - 1) * pageSize)
            .Size(pageSize)
            .Query(q => q
                .MultiMatch(mm => mm
                    .Query(query)
                    .Fields(new[] { "name", "description", "category" })
                    .Fuzziness(new Fuzziness("AUTO"))
                )
            )
        );

        return response.IsValidResponse ? response.Documents : [];
    }

    public async Task DeleteProductFromIndexAsync(Guid productId)
    {
        await _client.DeleteAsync(IndexName, productId.ToString());
    }
}
