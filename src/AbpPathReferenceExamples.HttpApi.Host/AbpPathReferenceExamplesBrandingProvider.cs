using Microsoft.Extensions.Localization;
using AbpPathReferenceExamples.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace AbpPathReferenceExamples;

[Dependency(ReplaceServices = true)]
public class AbpPathReferenceExamplesBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<AbpPathReferenceExamplesResource> _localizer;

    public AbpPathReferenceExamplesBrandingProvider(IStringLocalizer<AbpPathReferenceExamplesResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
