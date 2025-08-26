using System;
using Microsoft.Azure.Cosmos;

namespace Blazor.AzureCosmosDb.Demo.Data
{
    public class EngineerService: IEngineerService
    {
        private readonly string CosmosDbName = "Contractors";
        private readonly string CosmosDbContainerName = "Engineers";

        private Container GetContainerClient()
        {
            var cosmosClient = new CosmosClient(Environment.GetEnvironmentVariable("CosmosDbConnectionString"));
            var container = cosmosClient.GetContainer(CosmosDbName, CosmosDbContainerName);
            return container;
        }

        public async Task UpsertEngineer(Engineer engineer)
        {
            try
            {
                if (engineer.id == null)
                {
                    engineer.id = Guid.NewGuid();
                }
                var container = GetContainerClient();
                var response = await container.CreateItemAsync(engineer, new PartitionKey(engineer.id.ToString()));
                Console.Write(response.StatusCode);
            }
            catch (System.Exception ex)
            {
                Console.WriteLine($"Error upserting engineer: {ex.Message}");
                throw;
            }
        }

        public async Task DeleteEngineer(string? id, string? partitionKey)
        {
            try
            {
                var container = GetContainerClient();
                var response = await container.DeleteItemAsync<Engineer>(id.ToString(), new PartitionKey(partitionKey));
                Console.Write(response.StatusCode);
            }
            catch (System.Exception ex)
            {
                Console.WriteLine($"Error deleting engineer: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Engineer>> GetEngineersDetails()
        {
            var engineers = new List<Engineer>();
            try
            {
                var container = GetContainerClient();
                var sqlQuery = "SELECT * FROM c";
                QueryDefinition queryDefinition = new QueryDefinition(sqlQuery);
                FeedIterator<Engineer> queryResultSetiterator = container.GetItemQueryIterator<Engineer>(queryDefinition);

                while (queryResultSetiterator.HasMoreResults)
                {
                    FeedResponse<Engineer> currentResultSet = await queryResultSetiterator.ReadNextAsync();
                    engineers.AddRange(currentResultSet);
                }
            }
            catch (System.Exception ex)
            {
                Console.WriteLine($"Error retrieving engineers: {ex.Message}");
                throw;
            }
            return engineers;
        }
        public async Task<Engineer?> GetEngineerDetailsById(string? id, string? partitionKey)
        {
            try
            {
                var container = GetContainerClient();
                ItemResponse<Engineer> response = await container.ReadItemAsync<Engineer>(id, new PartitionKey(partitionKey));
                return response.Resource;
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null; // Engineer not found
            }
            catch (System.Exception ex)
            {
                Console.WriteLine($"Error retrieving engineer: {ex.Message}");
                throw;
            }
        }
    }
}