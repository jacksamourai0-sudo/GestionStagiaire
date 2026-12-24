# Contributing

## Guidelines

- Preserve the existing .NET Framework 4.8 target unless a migration is explicitly requested.
- Preserve the existing database schema and behavior unless a change is explicitly requested.
- Build and test the application after code or interface changes.

## User Interface Standards

The WinForms interface uses exactly three primary colors:

- Deep navy: `#1F3A5F` for headers and navigation.
- Teal: `#2A9D8F` for primary actions and selected elements.
- Light background: `#F6F8FB` for the main content area.

Controls must be aligned consistently, must not overlap, and should use anchoring, docking, or layout panels instead of fragile absolute positioning wherever practical.