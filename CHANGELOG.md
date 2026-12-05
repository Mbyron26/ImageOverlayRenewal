# Changelog

All notable changes to this project will be documented in this file.

## [1.11.1] - 2026-12-05
- Updated to support game version 1.21.2.
- Fixed an issue where `Preserve Aspect Ratio` was not saved correctly.
- Added an option to automatically load the last used image when loading a game.

## [1.11] - 2026-10-20
- Improved opacity switching performance for faster and smoother transitions.
- Opacity settings no longer require applying the opacity value to take effect.
-  Removed the default behavior of loading all available images when loading the game, images are now loaded only when manually selected.
-  Image loading is now manual and supports selecting individual image files.
- Added the Preserve Aspect Ratio option. For non‑square images, the control now supports both stretching and preserving the original aspect ratio.
- Now works in the Asset Editor.

## [1.10.4] - 2026-03-14

- Updated to support game version 1.21.1
- Updated to CSLModsCommon framework 1.0.2

## [1.10.3] - 2025-12-23

- Optimized opacity adjustment for various PNG texture formats.
- Fixed the incorrect mod description issue.

## [1.10.2] - 2025-12-21

- Optimized slow performance when switching between different images.
- Optimized several controls in the control panel.

## [1.10.1] - 2025-12-20

- Optimized opacity adjustment UI.
- Added PNG image loading mode.
- Fixed the issue where the control panel cannot be invoked in the map editor mode.

## [1.10] - 2025-12-07

- Updated to support game version 1.20.1
- Updated to CSLModsCommon framework 1.0
- This update automatically resets all settings.
- Optimized algorithm logic to improve texture processing speed.
- Resolved unpredictable image inversion triggered when switching between images.

## [1.9.4] - 2024-09-07

- Fixed serialization exception issues.
- Updated localization.

## [1.9.3] - 2024-8-31

- Code cleanup.
- Updated to CSShared framework.
- Remove Harmony dependency.
- Updated localization.

## [1.9.2] - 2024-07-20

- Code cleanup.
- Updated mod common.

## [1.9.1] - 2023-08-05

- Updated mod common.
- Updated localization.

## [1.9.0] - 2023-07-03

- Added independent support for multiple image parameters.
- Added support for looping image shortcuts.

## [1.8.5] - 2023-06-13

- Updated to support game version 1.17.1
- UUI button and separate tool button are now optional.
- Fixed an issue where placing PNG files after loading the game would not display images.
- Fixed an issue with incorrect PNG folder directory in the option panel under OSX system.

## [1.8.4] - 2023-05-23

- Updated to support game version 1.17.0
- Added Dutch translation.
- Added Korean translation.
- Updated to the latest common framework.

## [1.8.3] - 2023-03-22

- Added UUI button to invoke control panel.
- Added advanced option for reset mod config.
- Updated option panel UI style.
- Fixed an issue with control panel background texture not displaying correctly.
- Fixed exception thrown when there is no file.

## [1.8.2] - 2023-01-25

- Increase the maximum adjustable side length.
- Add Japanese and French localization.

## [1.8.1] - 2023-01-17

- Added display image hotkey toggle.
- Fixed an issue that the control panel language was incorrect after game language was switched.
- Updated rotation angle step.

## [1.8.0] - 2023-01-16

- Add control panel instead of shortcut key.
- Add overlay image parameter settings.
- Added display reload texture results.
- Update whole mod framework to improve expansibility.
- Update show image logic.
- Optimized loading texture logic to improve performance.
- Fixed an issue where occasional settings were reset.
- Because of mod was completely rewritten so settings will be reset.