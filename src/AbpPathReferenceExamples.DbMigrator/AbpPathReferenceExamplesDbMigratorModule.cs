using AbpPathReferenceExamples.MongoDB;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace AbpPathReferenceExamples.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(AbpPathReferenceExamplesMongoDbModule),
    typeof(AbpPathReferenceExamplesApplicationContractsModule)
)]
public class AbpPathReferenceExamplesDbMigratorModule : AbpModule
{
}
