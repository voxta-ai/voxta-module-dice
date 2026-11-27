# Dice

A Voxta module that lets characters roll dice. The character calls `roll_dice` whenever chance should decide: a
game, a skill check, a choice left to fate. It never makes up a number.

[![Install in Voxta](.github/install-in-voxta.svg)](https://portal.voxta.ai/modules/install?repo=voxta-ai/vx-module-dice)

## Use it

1. Install it, from the button above or **Add Modules → Module Registries** with `voxta-ai/vx-module-dice`.
2. Turn on the `dice` augmentation on a character, or in a chat. Assistants get it without asking; the module's
   settings say which chats do.
3. Ask for a roll: "Roll 2d6 for the door."

The model has to support tool calling.

| Tool | Arguments |
|---|---|
| `roll_dice` | `sides`: 4, 6, 8, 10, 12, 20 or 100. `count`: 1 to 100, default 1 |

It reads and changes nothing outside the chat, so Voxta never asks before a roll.

## Build

```
dotnet build
```

In Voxta, **Add Modules → Add Custom Module**, add this folder, **Apply**. After each build, **Apply** again.

## Release

Bump `version` in `Voxta.Modules.Dice/module.json`, commit, then `git tag v0.2.0 && git push --tags`. The release
workflow builds the zip and its `voxta-module.json` and attaches both to the GitHub release.

Made from the [voxta-module-template](https://github.com/voxta-ai/voxta-module-template), which explains the rest:
`module.json`, releases, Voxta Hub.

## License

MIT.
