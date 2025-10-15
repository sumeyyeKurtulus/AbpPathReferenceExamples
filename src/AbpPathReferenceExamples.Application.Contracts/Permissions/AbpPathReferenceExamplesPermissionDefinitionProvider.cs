using AbpPathReferenceExamples.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace AbpPathReferenceExamples.Permissions;

public class AbpPathReferenceExamplesPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(AbpPathReferenceExamplesPermissions.GroupName);

        //Define your own permissions here. Example:
        //myGroup.AddPermission(AbpPathReferenceExamplesPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<AbpPathReferenceExamplesResource>(name);
    }
}
