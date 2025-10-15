using Volo.Abp.Settings;

namespace AbpPathReferenceExamples.Settings;

public class AbpPathReferenceExamplesSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(AbpPathReferenceExamplesSettings.MySetting1));
    }
}
