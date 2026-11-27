using Voxta.Abstractions.Registration;

namespace Voxta.Modules.Dice;

public static class DiceConstants
{
    /// <summary>What users' settings are saved under. Never change it once released.</summary>
    public const string ServiceName = "Dice";

    /// <summary>What the tool is registered and replaced under.</summary>
    public const string ContextKey = ServiceName;

    /// <summary>The name the model calls the tool by.</summary>
    public const string RollDiceToolName = "roll_dice";

    /// <summary>What a character or a chat turns on.</summary>
    public const string AugmentationKey = "dice";

    public static readonly AugmentationKeyDescriptor[] Augmentations =
    [
        new(AugmentationKey, "Dice", "Lets the character roll dice when chance should decide."),
    ];
}
