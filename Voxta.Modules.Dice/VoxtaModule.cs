using Voxta.Abstractions.Modules;
using Voxta.Abstractions.Registration;
using Voxta.Modules.Dice.ChatAugmentations;
using Voxta.Modules.Dice.Configuration;

namespace Voxta.Modules.Dice;

public class VoxtaModule : IVoxtaModule
{
    public void Configure(IVoxtaModuleBuilder builder)
    {
        builder.Register(new()
        {
            ServiceName = DiceConstants.ServiceName,
            Label = "Dice",
            Version = ModuleInfo.Version,
            Flags = [ModuleFlag.SupportsExplicitContent, ModuleFlag.InstallsWithoutSettings],
            InstallableBy = ModuleInstallableBy.Anyone,
            Supports = new()
            {
                ChatAugmentations = new(ServiceDefinitionCategoryScore.Medium),
            },
            Pricing = ServiceDefinitionPricing.Free,
            Hosting = ServiceDefinitionHosting.Builtin,
            Notes = "A roll_dice tool the character calls when chance should decide.",
            Pros = "Free, no API key, works with any model that can call tools",
            Cons = "Requires a model that supports tool calling",
            Augmentations = DiceConstants.Augmentations,
            // How to roll well, loaded by the model when it needs it: the markdown in Skills/, which the SDK embeds.
            Skills = ModuleSkills.EmbeddedResources(typeof(VoxtaModule)),
            Logo = ModuleLogo.EmbeddedResource(typeof(VoxtaModule), "Assets.logo.svg"),
            ModuleConfigurationProviderType = typeof(ModuleConfigurationProvider),
            ModuleConfigurationFieldsRequiringReload = ModuleConfigurationProvider.FieldsRequiringReload,
        });

        builder.AddChatAugmentationsService<DiceChatAugmentationsService>(DiceConstants.ServiceName);
    }
}
