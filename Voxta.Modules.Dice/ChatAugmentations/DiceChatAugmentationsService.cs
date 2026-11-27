using Microsoft.Extensions.Logging;
using Voxta.Abstractions.Registration;
using Voxta.Abstractions.Services;
using Voxta.Abstractions.Services.Agents;
using Voxta.Abstractions.Services.ChatAugmentations;
using Voxta.Model.Shared;
using Voxta.Modules.Dice.Configuration;

namespace Voxta.Modules.Dice.ChatAugmentations;

/// <summary>
/// Serves tools and nothing else, so it says so (<see cref="IToolsChatAugmentationsService"/>).
/// <see cref="PlanAsync"/> runs for a chat the user is only looking at: keep it cheap, the work waits in
/// <c>ActivateAsync</c>.
/// </summary>
public class DiceChatAugmentationsService(
    ILogger<DiceChatAugmentationsService> logger,
    ILoggerFactory loggerFactory
) : ServiceBase(logger), IToolsChatAugmentationsService
{
    public Task<AugmentationPlanItem[]> PlanAsync(IChatAugmentationPlanContext context, CancellationToken cancellationToken)
    {
        var chatStyles = ChatToolSettingsContributions.GetChatStyles(ModuleConfigurationProvider.AutoEnabledFor.Get(ModuleConfiguration));
        var augmentation = DiceConstants.Augmentations.Get(DiceConstants.AugmentationKey);
        var enabled = ChatToolSettingsContributions.IsToolSelected(ModuleConfiguration,
            ModuleConfigurationProvider.Tools, DiceConstants.RollDiceToolName);

        return Task.FromResult<AugmentationPlanItem[]>([
            new AugmentationPlanItem
            {
                Key = augmentation.Key,
                Label = augmentation.Label,
                Description = augmentation.Description,
                // Named up front so Voxta can warn before the chat starts when another module also offers roll_dice.
                Tools = [new AugmentationToolDeclaration(DiceConstants.RollDiceToolName, DiceConstants.ContextKey)],
                // Runs where somebody asked for the key, or where the settings offer it.
                Activation = AugmentationActivation.OptIn,
                Suggested = context.ChatStyle == ChatStyles.Assistant,
                ActivateAsync = (_, _) => Task.FromResult<IChatAugmentationServiceInstanceBase?>(
                    new DiceChatAugmentationInstance(chatStyles, enabled,
                        loggerFactory.CreateLogger<DiceChatAugmentationInstance>())),
            },
        ]);
    }
}
