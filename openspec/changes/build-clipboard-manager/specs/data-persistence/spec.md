## ADDED Requirements

### Requirement: Save data to local JSON file
The system SHALL persist block contents and settings to a single JSON file at `%AppData%\FastClipboard\data.json`. The file SHALL be written atomically to prevent corruption.

#### Scenario: Save on block content change
- **WHEN** a block's content changes (via fast paste or edit mode save)
- **THEN** the updated data is written to the JSON file

#### Scenario: Save on settings change
- **WHEN** any setting value is changed
- **THEN** the updated settings are written to the JSON file along with current block data

#### Scenario: Atomic write to prevent corruption
- **WHEN** the JSON file is being written
- **THEN** the system writes to a temporary file first, then replaces the original file

### Requirement: Load data on startup
The system SHALL load block contents and settings from the JSON file when the application starts. If the file does not exist or is invalid, the system SHALL create default data.

#### Scenario: Load existing data
- **WHEN** the application starts AND the JSON file exists and is valid
- **THEN** blocks and settings are populated from the file

#### Scenario: Create default data if file missing
- **WHEN** the application starts AND the JSON file does not exist
- **THEN** the application creates 5 empty blocks with default settings and writes the default JSON file

#### Scenario: Recover from corrupted file
- **WHEN** the application starts AND the JSON file exists but cannot be parsed
- **THEN** the application creates default data and overwrites the corrupted file

### Requirement: Data directory creation
The system SHALL create the `%AppData%\FastClipboard\` directory if it does not exist before writing the JSON file.

#### Scenario: Create directory on first launch
- **WHEN** the application is launched for the first time
- **THEN** the FastClipboard directory is created under %AppData% before the JSON file is written

### Requirement: JSON schema
The stored JSON file SHALL contain two top-level keys: `blocks` (an array of objects with `index` and `content` fields) and `settings` (an object with all setting keys).

#### Scenario: JSON structure
- **WHEN** data is saved to the JSON file
- **THEN** the file contains a valid JSON object with `blocks: [{index: number, content: string}, ...]` and `settings: {isAlwaysOnTop, fastCopyEnabled, fastPasteEnabled, blockCount, fontFamily, fontSize, fontColor}`
