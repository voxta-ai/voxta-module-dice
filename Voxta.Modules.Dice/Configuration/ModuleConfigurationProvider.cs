using Voxta.Abstractions.Registration;
using Voxta.Abstractions.Security;
using Voxta.Abstractions.Services.Agents;
using Voxta.Abstractions.Services.ChatAugmentations;
using Voxta.Model.Shared;
using Voxta.Model.Shared.Forms;

namespace Voxta.Modules.Dice.Configuration;

public class ModuleConfigurationProvider : ModuleConfigurationProviderBase, IModuleConfigurationProvider
{
    public static string[] FieldsRequiringReload => [];

    public static readonly IReadOnlyList<ChatToolChoice> Tools =
    [
        new(DiceConstants.RollDiceToolName, "Roll Dice"),
    ];

    /// <summary>
    /// Which chats the tool is offered in without being asked for. Starts at assistants: a character can
    /// still ask for the augmentation key by name.
    /// </summary>
    public static readonly ModuleWideAugmentationAutoEnabledSetting AutoEnabledFor =
        ChatToolSettingsContributions.AutoEnabledFor(AugmentationAutoEnabledFor.Assistants);

    public Task<FormField[]> GetModuleConfigurationFieldsAsync(
        IAuthenticationContext auth,
        ISettingsSource settings,
        CancellationToken cancellationToken
    )
    {
        return Task.FromResult(FormBuilder.Build(
            FormTitleField.Create("Dice", text: $"Augmentation key: `{DiceConstants.AugmentationKey}`"),
            ChatToolSettingsContributions.GetFormFields(Tools, AutoEnabledFor)
        ));
    }
}
