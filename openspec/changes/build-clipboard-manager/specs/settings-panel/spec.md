## ADDED Requirements

### Requirement: Open settings panel
The system SHALL display a gear icon in the top-right corner of the main window. Clicking it SHALL open the settings panel as a side panel sliding in from the right.

#### Scenario: Open settings via gear icon
- **WHEN** the user clicks the gear icon
- **THEN** the settings panel slides in from the right side of the main window

#### Scenario: Close settings panel
- **WHEN** the user clicks the close button on the settings panel OR clicks outside the panel area
- **THEN** the settings panel slides out and the main window returns to normal

### Requirement: Always-on-top setting
The system SHALL provide a toggle in the settings panel to set the main window to always be on top of other windows.

#### Scenario: Enable always-on-top
- **WHEN** the user toggles "always-on-top" on in settings
- **THEN** the main window stays above all other application windows immediately

#### Scenario: Disable always-on-top
- **WHEN** the user toggles "always-on-top" off in settings
- **THEN** the main window behaves as a normal window that can be covered by other windows

### Requirement: Fast operations toggles
The system SHALL provide independent toggles for fast copy and fast paste in the settings panel.

#### Scenario: Toggle fast copy
- **WHEN** the user toggles the fast copy switch in settings
- **THEN** the click behavior for filled blocks changes immediately between copy and edit mode

#### Scenario: Toggle fast paste
- **WHEN** the user toggles the fast paste switch in settings
- **THEN** the click behavior for empty blocks changes immediately between paste and edit mode

### Requirement: Block count adjustment
The system SHALL allow the user to change the number of clipboard blocks via a numeric control with +/- buttons in the settings panel. Changes SHALL take effect immediately.

#### Scenario: Increase block count
- **WHEN** the user increases the block count from N to N+K
- **THEN** K new empty blocks are appended to the list

#### Scenario: Decrease block count with empty trailing blocks
- **WHEN** the user decreases the block count AND the blocks being removed are empty
- **THEN** the trailing blocks are removed immediately

#### Scenario: Decrease block count requires confirmation
- **WHEN** the user decreases the block count AND any of the blocks being removed contain text
- **THEN** a confirmation dialog is shown before removing the blocks

### Requirement: Font customization
The system SHALL allow the user to select the font family, font size, and font color for clipboard block text from the settings panel. Changes SHALL apply in real time.

#### Scenario: Change font family
- **WHEN** the user selects a new font from the dropdown
- **THEN** all clipboard blocks immediately use the new font

#### Scenario: Change font size
- **WHEN** the user adjusts the font size
- **THEN** all clipboard blocks immediately reflect the new size

#### Scenario: Change font color
- **WHEN** the user selects a new text color
- **THEN** all clipboard blocks immediately use the new color

#### Scenario: Font list filters to monospace fonts only
- **WHEN** the user opens the font dropdown
- **THEN** only system-installed monospace fonts are listed

#### Scenario: Default font is Consolas
- **WHEN** the application is first launched without prior settings
- **THEN** the default font is Consolas at 14pt with white text

### Requirement: Reset to defaults
The system SHALL provide a "Restore Defaults" button that resets all settings to their initial values.

#### Scenario: Restore default settings
- **WHEN** the user clicks "Restore Defaults"
- **THEN** all settings return to defaults: 5 blocks, Consolas 14pt, white text, fast copy ON, fast paste ON, always-on-top OFF
