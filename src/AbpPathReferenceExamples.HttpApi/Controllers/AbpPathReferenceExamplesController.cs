using AbpPathReferenceExamples.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace AbpPathReferenceExamples.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class AbpPathReferenceExamplesController : AbpControllerBase
{
    protected AbpPathReferenceExamplesController()
    {
        LocalizationResource = typeof(AbpPathReferenceExamplesResource);
    }
}
