using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace AbpPathReferenceExamples.Data;

/* This is used if database provider does't define
 * IAbpPathReferenceExamplesDbSchemaMigrator implementation.
 */
public class NullAbpPathReferenceExamplesDbSchemaMigrator : IAbpPathReferenceExamplesDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
