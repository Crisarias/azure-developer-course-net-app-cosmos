using System;
using Microsoft.Azure.Cosmos;

namespace Blazor.AzureCosmosDb.Demo.Data
{
    public interface IEngineerService
    {
        Task UpsertEngineer(Engineer engineer);
        Task DeleteEngineer(string? id, string? partitionKey);
        Task<List<Engineer>> GetEngineersDetails();
        Task<Engineer?> GetEngineerDetailsById(string? id, string? partitionKey);
    }

}