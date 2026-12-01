# PRYSMATCH

**Football redefined.**

PRYSMATCH is an original football game project targeting Android, with an offline 11v11 match against AI as its first major goal.

## Development tracks

The repository preserves the original Unity 6 / C# foundation and now includes a separate browser-native 3D implementation intended for Android packaging through Capacitor.

- **Unity foundation:** `development/unity-foundation`
- **Three.js + Capacitor Android track:** `development/capacitor-threejs`

The Capacitor branch is based on the Unity foundation branch, so the original scripts, project settings, documentation and development history remain available alongside the new web runtime. Neither track changes `main`.

## Android packaging

The Three.js game lives in `web/` and uses Vite, Three.js and Capacitor. A GitHub Actions workflow builds a debug APK on pushes to `development/capacitor-threejs`.

Workflow: `.github/workflows/android-capacitor-apk.yml`

The APK is published as the Actions artifact **PRYSMATCH-Android-APK** after a successful build. The debug APK is for device testing and is not Play Store signed.

## Current web-game prototype

The initial runtime scaffold includes:

- Landscape-first match HUD and touch joystick
- A 3D pitch, goals, stadium blockout and ball
- 22 on-pitch player prototypes in 11v11 formations
- Basic player switching, movement, sprint, passing, through balls, shooting and tackling
- Early opponent/team movement logic, scoring, clock, halftime and pause/restart UI

This is an early playable foundation, not a finished football simulation. Player visuals are temporary procedural prototypes; realistic skinned player models, proper animation clips, advanced football AI, goalkeeper behaviours, substitutions, fouls/cards, set pieces, referees, crowd/audio and complete match rules still need implementation and testing.

## Product principles

- Prioritise a genuinely playable match over decorative menus.
- Keep the game offline-first and single-player against AI initially.
- Use original fictional teams, players, branding and presentation.
- Use original or properly licensed models, animations, audio and other assets.
- Never present placeholder assets or untested code as finished gameplay.

## Fictional player roster

The original character names include Jay, Joseph, Lameck, Scott, Einstein and Ernest. These are fictional game characters, not depictions of real people unless separately authorised and supplied as references.

## Asset and licensing policy

Do not use unauthorised club marks, player likenesses, game assets, commentary or music. Keep third-party asset licences and attribution with the project.

## Build status

An installable APK is only considered available after the Android workflow succeeds and produces the artifact. Device gameplay testing is a separate quality gate.
