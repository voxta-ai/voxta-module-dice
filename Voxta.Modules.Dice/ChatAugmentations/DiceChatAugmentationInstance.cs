using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Voxta.Abstractions.Services.Agents;
using Voxta.Abstractions.Services.ChatAugmentations;
using Voxta.Model.Shared;

namespace Voxta.Modules.Dice.ChatAugmentations;

/// <summary>The dice, for one chat.</summary>
public sealed class DiceChatAugmentationInstance(
    ChatStyles[] chatStyles,
    bool enabled,
    ILogger<DiceChatAugmentationInstance> logger
) : IToolsChatAugmentation
{
    private const string SidesArg = "sides";
    private const string CountArg = "count";
    private const int MaxCount = 100;

    public ServiceTypes[] GetRequiredServiceTypes() => [];

    public ValueTask<IReadOnlyList<ChatTool>> GetToolsAsync(CancellationToken cancellationToken) =>
        ValueTask.FromResult<IReadOnlyList<ChatTool>>(
        [
            new ChatTool(
                DiceConstants.RollDiceToolName,
                "Roll one or more dice and report the results. Use it whenever chance should decide something.",
                ChatToolSchema.FromArguments([
                    new FunctionArgumentDefinition
                    {
                        Name = SidesArg,
                        Description = "How many sides each die has.",
                        Type = FunctionArgumentType.Integer,
                        Required = true,
                        // A closed set belongs in the schema, not in the description.
                        Choices = ["4", "6", "8", "10", "12", "20", "100"],
                    },
                    new FunctionArgumentDefinition
                    {
                        Name = CountArg,
                        Description = "How many dice to roll. Defaults to one.",
                        Type = FunctionArgumentType.Integer,
                        Required = false,
                    },
                ]),
                DiceConstants.ContextKey
            )
            {
                AugmentationKey = DiceConstants.AugmentationKey,
                ChatStyles = chatStyles,
                Enabled = enabled,
                // Looks at nothing outside the chat and changes nothing: never asked about.
                Permission = ToolPermissionClass.Read,
                Display = ToolDisplayMode.Card,
            },
        ]);

    /// <summary>Never throws for a bad call: the model reads the error and tries again.</summary>
    public ValueTask<ChatToolCallResult> CallToolAsync(string name, JsonElement? arguments, CancellationToken cancellationToken) =>
        ValueTask.FromResult(name == DiceConstants.RollDiceToolName
            ? Roll(arguments)
            : new ChatToolCallResult($"There is no tool named '{name}' here.", IsError: true));

    private ChatToolCallResult Roll(JsonElement? arguments)
    {
        if (GetInt(arguments, SidesArg) is not { } sides)
            return new ChatToolCallResult($"Missing or non-numeric argument '{SidesArg}'.", IsError: true);
        if (sides < 2)
            return new ChatToolCallResult($"A die needs at least 2 sides, not {sides}.", IsError: true);

        var count = GetInt(arguments, CountArg) ?? 1;
        if (count is < 1 or > MaxCount)
            return new ChatToolCallResult($"Roll between 1 and {MaxCount} dice, not {count}.", IsError: true);

        var rolls = new int[count];
        for (var i = 0; i < count; i++) rolls[i] = Random.Shared.Next(1, sides + 1);
        logger.LogInformation("Rolled {Count}d{Sides}", count, sides);

        // For the model to read back: what was rolled, not only the total.
        return new ChatToolCallResult(count == 1
            ? $"Rolled 1d{sides}: {rolls[0]}."
            : $"Rolled {count}d{sides}: {string.Join(", ", rolls)}. Total: {rolls.Sum()}.");
    }

    /// <summary>The model may send a number as a number or as a string, depending on the backend.</summary>
    private static int? GetInt(JsonElement? arguments, string name)
    {
        if (arguments is not { ValueKind: JsonValueKind.Object } args || !args.TryGetProperty(name, out var value)) return null;
        return value.ValueKind switch
        {
            JsonValueKind.Number when value.TryGetInt32(out var number) => number,
            JsonValueKind.String when int.TryParse(value.GetString(), CultureInfo.InvariantCulture, out var parsed) => parsed,
            _ => null,
        };
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
