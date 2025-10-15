using AbpPathReferenceExamples.Localization;
using Volo.Abp.Application.Services;

namespace AbpPathReferenceExamples;

/* Inherit your application services from this class.
 */
public abstract class AbpPathReferenceExamplesAppService : ApplicationService
{
    protected AbpPathReferenceExamplesAppService()
    {
        LocalizationResource = typeof(AbpPathReferenceExamplesResource);
    }
}
