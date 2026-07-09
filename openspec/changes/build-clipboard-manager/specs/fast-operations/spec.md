## ADDED Requirements

### Requirement: Fast copy on click
When fast copy is enabled, the system SHALL copy the content of a non-empty clipboard block to the system clipboard when the user clicks that block.

#### Scenario: Copy content to system clipboard
- **WHEN** fast copy is enabled AND user clicks a block that has content
- **THEN** the block's text content is copied to the Windows system clipboard

#### Scenario: No action on empty block click
- **WHEN** fast copy is enabled AND user clicks an empty block
- **THEN** nothing happens (the block remains empty and clipboard is not modified)

### Requirement: Fast paste on click
When fast paste is enabled, the system SHALL read text content from the system clipboard and write it into an empty clipboard block when the user clicks that empty block. Non-text clipboard content SHALL be ignored.

#### Scenario: Paste clipboard content into empty block
- **WHEN** fast paste is enabled AND user clicks an empty block AND the system clipboard contains text
- **THEN** the clipboard text is written into that block and persisted

#### Scenario: Ignore non-text clipboard content
- **WHEN** fast paste is enabled AND user clicks an empty block AND the system clipboard contains non-text data (e.g. image)
- **THEN** the block remains empty and the operation is silently ignored

#### Scenario: Empty clipboard on click
- **WHEN** fast paste is enabled AND user clicks an empty block AND the system clipboard is empty
- **THEN** nothing happens, the block remains empty

### Requirement: Fast operations are configurable
The system SHALL allow enabling/disabling fast copy and fast paste independently through the settings panel.

#### Scenario: Toggle fast copy off
- **WHEN** fast copy is disabled in settings
- **THEN** clicking a block with content enters edit mode instead of copying

#### Scenario: Toggle fast paste off
- **WHEN** fast paste is disabled in settings
- **THEN** clicking an empty block enters edit mode instead of pasting

#### Scenario: Both fast operations disabled
- **WHEN** both fast copy and fast paste are disabled
- **THEN** clicking any block (empty or filled) enters edit mode
