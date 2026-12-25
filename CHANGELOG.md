# Changelog

Notable changes to LucideSharp. Versions follow [Semantic Versioning](https://semver.org/).

## [1.1.0] - 2026-12-25

### Added

- `LucideMenuIcons`, a component that adds icons to the ordinary menu items of a `MenuStrip` or `ContextMenuStrip`, with one shared color and size. Works in code and through the Windows Forms designer.
- The Lucide (ISC) and Feather (MIT) license notices are now included in the package.

### Changed

- **Tool strip icons are now drawn at `IconSize`.** `IconToolStripButton`, `IconDropDownButton`, `IconToolStripSplitButton` and `IconToolStripMenuItem` default to `ImageScaling = None`. Before, Windows Forms scaled every icon to the tool strip's `ImageScalingSize` (16×16 by default). Icons with an `IconSize` other than 16 will change size; set `ImageScaling = SizeToFit` to get the old look back.
- `LucideIcon.Spin` starts from `Rotation` and no longer changes it. `Rotation` can also be set while the icon spins.
- `Lucide.GetBitmap` and `Lucide.GetImage` throw `ArgumentOutOfRangeException` for sizes below 1.
- An icon that cannot be rendered now raises an error instead of showing up blank.
- The icon generator keeps existing `LucideKind` values: new icons are added at the end, and icons removed from Lucide are kept.

### Fixed

- Rendering failed with `ArgumentException` once more than 2,048 different icons had been cached.
- Semi-transparent colors were drawn in the wrong color or not at all.
- `Lucide.GetBitmap` and `Lucide.GetImage` could fail when called from several threads.
- `LucideIcon` did not redraw when the `ForeColor` it inherits from its parent changed, and ignored an explicit `ForeColor` equal to the inherited one.
- `LucideIcon` applied `Rotation` twice while spinning.
- Every render with the default engine allocated a bitmap that was never used.

## [1.0.7] - 2026-08-11

### Changed

- Updated Svg.Skia to 5.2.0 and SkiaSharp to 4.151.1.

## [1.0.6] - 2026-08-05

### Added

- `IconToolStripSplitButton` and `IconToolStripMenuItem`.

## [1.0.5] - 2026-08-04

### Changed

- Updated Svg to 3.4.8.

## [1.0.4] - 2026-07-25

### Fixed

- Corrected the project and repository links of the package.

## [1.0.3] - 2026-07-25

### Added

- `IconButton`, `IconToolStripButton` and `IconDropDownButton`.

### Changed

- Updated Svg.Skia to 5.1.1.

### Removed

- `MultiSplitContainer`.

## [1.0.2] - 2026-06-28

### Fixed

- The symbol package now matches the published assemblies.

## [1.0.1] - 2026-06-28

### Added

- `MultiSplitContainer`.

## [1.0.0] - 2026-06-14

- First release.

[1.1.0]: https://github.com/kushanp/LucideSharp/compare/v1.0.7...v1.1.0
[1.0.7]: https://github.com/kushanp/LucideSharp/compare/v1.0.6...v1.0.7
[1.0.6]: https://github.com/kushanp/LucideSharp/compare/v1.0.5...v1.0.6
[1.0.5]: https://github.com/kushanp/LucideSharp/compare/v1.0.4...v1.0.5
[1.0.4]: https://github.com/kushanp/LucideSharp/compare/v1.0.3...v1.0.4
[1.0.3]: https://github.com/kushanp/LucideSharp/compare/v1.0.2...v1.0.3
[1.0.2]: https://github.com/kushanp/LucideSharp/compare/v1.0.1...v1.0.2
[1.0.1]: https://github.com/kushanp/LucideSharp/compare/v1.0.0...v1.0.1
[1.0.0]: https://github.com/kushanp/LucideSharp/releases/tag/v1.0.0
