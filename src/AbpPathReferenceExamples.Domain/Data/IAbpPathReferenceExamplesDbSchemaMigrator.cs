using System.Threading.Tasks;

namespace AbpPathReferenceExamples.Data;

public interface IAbpPathReferenceExamplesDbSchemaMigrator
{
    Task MigrateAsync();
}
