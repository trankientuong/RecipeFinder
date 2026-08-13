# Recipe Finder UI/UX requirements

This document translates the visual reference in [docs/references/recipe-finder-mockup.png](../references/recipe-finder-mockup.png) into functional UI requirements for a Blazor implementation. It is intentionally component-oriented and should not be treated as a single background image.

## 1. Screen states

### Closed recipe-book cover
- The app opens on a centered antique book against a wooden tabletop background.
- The cover is a decorative book object with a title, line-art illustrations, and a single primary call to action.
- Required content:
  - Title: “My Recipe Book” or equivalent serif heading.
  - Small food-themed illustration elements on the cover.
  - Primary action text: “Tap to Open”.
- Interaction:
  - Tap/click on the book or CTA opens the recipe-book experience.
  - The opening should feel like a gentle book-spread transition rather than a plain modal fade.

### Open search page
- After opening, the book displays a two-page spread resembling a recipe journal.
- Left page: search heading and input controls.
- Right page: a recipe preview card or empty state panel.
- Required elements:
  - search title in a stylized serif treatment
  - text input with placeholder text such as “Enter ingredients…”
  - primary “Search” button in a leather-brown treatment
  - optional decorative tabs or notes inline with the page style
- Search state:
  - while loading, the button and input should show an active searching state with disabled interaction and visible feedback, such as a spinner or loading label.

### Search-result cards
- Search results appear as torn-paper recipe cards laid out in a grid or horizontal spread.
- Each card includes:
  - food image or illustration
  - recipe title
  - short description/subtitle
  - actions: “View Recipe” and “Save”
- Save action uses a red heart icon and should toggle favorite state.
- Cards should retain the handcrafted paper aesthetic, with irregular edges and layered shadows.

### Recipe details
- Selecting a result opens a detail view that preserves the book metaphor.
- The detail panel shows:
  - larger hero image or illustration
  - recipe title
  - short description and preparation context
  - call to action such as “Watch Now” or equivalent recipe-view control
- The detail view should have a clear back action to return to results.

### Favorites
- Favorites are a distinct state or page within the book.
- Each saved recipe appears as a compact paper card with:
  - title
  - short description
  - red heart indicator
  - “Remove” action
- Existing favorite entries remain visible until removed or cleared.

## 2. Layout requirements

### Wooden table background
- Background is a warm, textured wood surface with visible grain and subtle variation.
- The wood should remain a supporting backdrop, not the dominant UI layer.

### Centered antique book
- The book should be centered within the viewport and visually dominant.
- The cover and open pages should feel like a physical object rather than a flat card container.

### Two-page desktop layout
- On desktop, the book is shown as a two-page spread.
- Left and right pages have aligned content areas and consistent visual gravity.
- Spacing between the book and viewport edges should preserve the ‘book on table’ composition.

### Single-page mobile layout
- On narrow screens, the design collapses into a single, vertically stacked page experience.
- The book may still read as a single notebook-page surface, but the layout should avoid requiring a horizontal spread.
- All core interactions must remain reachable without truncating the primary workflow.

## 3. Visual language

- Paper and ink:
  - aged cream or parchment paper tones
  - dark brown or espresso-like typography
  - high contrast serif styles for headings and labels
- Leather and buttons:
  - brown leather-like buttons with subtle depth and border highlights
  - tactile hover/pressed states with shadow and tone changes
- Recipe cards:
  - torn-paper or clipped-edge card treatment
  - layered shadows and irregular edges to mimic handmade paper cutouts
- Favorite and accent states:
  - red heart/favorite indicator
  - warm accent colors for sticky tabs and notes
- Illustration style:
  - food-themed line drawings and simple ingredient icons
  - light, hand-drawn texture to support the cookbook theme
- Texture and depth:
  - shadow layering, paper grain, subtle wear, slight vignette or rough border treatment
  - generous spacing between content blocks to avoid crowding the composition

## 4. Interaction requirements

- Tap to open:
  - initial cover interaction opens the recipe book.
- Book-opening transition:
  - opening animation should simulate page spread or hinge movement without excessive complexity.
- Search loading state:
  - when a search is submitted, the view enters a loading state with clear feedback and disabled duplicate submissions.
- View recipe:
  - selecting a result should navigate to the detail view for that recipe.
- Add/remove favorite:
  - toggling the heart should update state immediately and persist in the current session.
- Back to results:
  - detail view must include a clear back action to return to the prior list or result set.

## 5. Accessibility and responsive behavior

- Semantic structure:
  - use semantic heading, button, form, and navigation elements rather than generic divs for critical UI.
  - keep actions discoverable and programmatically labeled.
- Keyboard and touch:
  - all primary actions must be keyboard-focusable.
  - touch targets should be large enough for mobile use, with no tiny controls.
- Contrast and readability:
  - maintain accessible contrast between paper, ink, and accent colors.
  - preserve legibility for serif headings and small labels.
- Responsive behavior:
  - adapt the spread to a single-column flow on smaller screens.
  - maintain card clarity and hotspot sizing across breakpoints.
  - avoid hiding essential actions behind hover-only behavior.

## 6. Measurable visual acceptance criteria

- Desktop composition:
  - the book occupies approximately 70%–85% of the viewport width on standard desktop screens.
  - the spread remains centered with balanced margin around the outer book edges.
- Card sizing:
  - recipe cards use consistent width and spacing, with clear separation between each item.
  - cards maintain readability without crowding the book page.
- Text and controls:
  - search input height should be comfortable for touch and keyboard use.
  - primary buttons should be visually distinct from secondary actions and maintain adequate touch target size.
- Visual treatment:
  - background wood texture remains visible behind the book without overpowering the content.
  - paper surfaces read as parchment, not plain white panels.
  - favorite heart and accent tabs maintain a strong visible signal without flattening the overall style.
- Motion:
  - initial book opening and any route transitions feel deliberate and smooth, without jarring layout shifts.

## Implementation notes

- The mockup should be built as a set of real UI sections and reusable components, not as a single illustrative background.
- Priority states are: cover → search → result cards → detail → favorites.
- The design should preserve the handcrafted cookbook theme while keeping the structure accessible, responsive, and semantically correct.
