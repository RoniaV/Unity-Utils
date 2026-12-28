# Menu System

A small system to build menus made of screens: main menu, options, pause menu or a game based on navigating between menus. It handles which screen is visible, the transitions between screens and going back. It does not include specific menus (volume sliders, level selectors...).

| Script | What it does |
|---|---|
| `MenuScreen` | A menu panel. Shows and hides itself with a fade, an Animator or no transition, and selects its first button. |
| `MenuNavigator` | Keeps the visible screen and a history, so `Back()` returns to the previous screen. |

## Setup

1. Put the `MenuNavigator` on the canvas (or on a parent of the screens).
2. Make each menu panel a child of it with a `MenuScreen` (it adds a `CanvasGroup`). All the `MenuScreen` children are managed automatically.
3. Choose the `Initial Screen`. Leave it empty if the menu starts closed (a pause menu).
4. Wire the buttons with their `OnClick` event: `MenuNavigator.Open` (choose the target screen), `MenuNavigator.Back` or `MenuNavigator.CloseAll`.

## Back

`Back()` is a normal public method, so a UI button can call it. A physical input can also be used: assign an action to `Back Action` (for example `UI/Cancel`) and both work at the same time. On the first screen, Back raises `On Back From First Screen`, which is useful to close a pause menu.

## Transitions

- **Fade**: fades the `CanvasGroup`. Uses unscaled time, so it works while the game is paused.
- **Animator**: plays the states `Show` and `Hide` (configurable) and waits for them to finish. The states need no connections. Use `Unscaled Time` update mode if the menu is used while paused.
- **None**: instant.
- `Overlap Transitions` starts showing the next screen while the previous one is still hiding.

Buttons cannot be pressed while a screen is transitioning, and the first selectable of the new screen is highlighted so the menu works with keyboard and gamepad.

## Multiple event systems

Each `MenuScreen` can use its own `EventSystem` (for two players navigating different menus). For that, Unity's `MultiplayerEventSystem` (Input System package) can be used.
