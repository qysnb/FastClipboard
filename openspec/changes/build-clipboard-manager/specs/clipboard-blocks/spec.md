## ADDED Requirements

### Requirement: Display clipboard block list
The system SHALL display a vertically-scrollable list of clipboard blocks, each showing a truncated 3-line preview of its content. The window size SHALL be resizable (minimum 180x200), and blocks SHALL resize horizontally to fill the available width.

#### Scenario: Default window displays 5 blocks
- **WHEN** the application starts for the first time
- **THEN** 5 empty clipboard blocks are displayed, each showing placeholder for empty state

#### Scenario: Block shows 3-line truncated preview
- **WHEN** a clipboard block contains text that exceeds 3 lines
- **THEN** the block displays only the first 3 lines with a visual truncation indicator

#### Scenario: Resize window adjusts block width
- **WHEN** the user drags the window edge to resize
- **THEN** all clipboard blocks resize horizontally to match the new window width

### Requirement: Click to expand block content
The system SHALL allow users to click a truncated clipboard block to expand it and view the full content.

#### Scenario: Expand truncated block
- **WHEN** the user clicks on a truncated clipboard block
- **THEN** the block expands to display its full content, pushing subsequent blocks downward

#### Scenario: Collapse expanded block
- **WHEN** the user clicks on an already-expanded block
- **THEN** the block collapses back to the 3-line truncated view

### Requirement: Add clipboard block
The system SHALL provide a button at the bottom of the block list to add a new empty block.

#### Scenario: Add a new block
- **WHEN** the user clicks the "+" add button
- **THEN** a new empty clipboard block is appended to the end of the list

### Requirement: Delete clipboard block
The system SHALL provide a delete button on each block to remove it. The minimum block count SHALL be 1, at which point delete buttons are hidden.

#### Scenario: Delete a block
- **WHEN** the user clicks the delete button on a clipboard block
- **THEN** that block is removed and subsequent block indices shift up

#### Scenario: Delete button hidden when only one block
- **WHEN** there is only 1 clipboard block
- **THEN** the delete button is not displayed on that block

### Requirement: Move clipboard block position
The system SHALL provide up/down buttons on each block to reorder the list.

#### Scenario: Move block up
- **WHEN** the user clicks the up button on a non-first block
- **THEN** the block swaps position with the block above it

#### Scenario: Move block down
- **WHEN** the user clicks the down button on a non-last block
- **THEN** the block swaps position with the block below it

#### Scenario: Up button disabled at top
- **WHEN** the block is at the top of the list
- **THEN** the up button is visually disabled

#### Scenario: Down button disabled at bottom
- **WHEN** the block is at the bottom of the list
- **THEN** the down button is visually disabled

### Requirement: Edit clipboard block content in edit mode
The system SHALL allow users to edit block content when fast operations are disabled. Content SHALL be auto-saved when focus leaves the text field.

#### Scenario: Enter edit mode on click when fast copy disabled
- **WHEN** fast copy is disabled AND user clicks a block with content
- **THEN** the block enters edit mode with the text field focused

#### Scenario: Enter edit mode on click when fast paste disabled
- **WHEN** fast paste is disabled AND user clicks an empty block
- **THEN** the block enters edit mode with the text field focused

#### Scenario: Save on focus lost
- **WHEN** editing a block AND the user clicks outside the text field
- **THEN** the edited content is persisted to the local JSON file

#### Scenario: Cancel edit with Escape
- **WHEN** editing a block AND the user presses Escape
- **THEN** the content reverts to its pre-edit state and the block exits edit mode

### Requirement: Smooth scroll for overflow
The system SHALL support smooth mouse wheel scrolling when block list content exceeds the visible area.

#### Scenario: Scroll with mouse wheel
- **WHEN** the total block list height exceeds the window height AND the user scrolls the mouse wheel
- **THEN** the content scrolls smoothly to reveal blocks below
