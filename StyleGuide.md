# **OBHP Management System – UI/UX Style Guide**

This document defines the **visual design system** for the OBHP Management System, based on the existing WPF resource dictionaries inside `/Styles/`.

It is _descriptive (explains existing patterns)_ rather than _strictly prescriptive_, allowing the design to evolve while still keeping consistency across the application.

---

# **1. Brand Identity**

### **Primary Themes**

- Clean, modern, friendly interface
- Rounded corners and soft shadows across cards and interactive components
- Professional “tourist attraction / heritage park” feel
- Muted natural colours (greens, neutrals)
- Simple and uncluttered layout using grids and spacing

### **Font**

- **Poppins** (embedded font)
- Used across the entire application
- Provides a contemporary, approachable feel

---

# **2. Colour System**

Defined in `Styles/Colours.xaml`.

### **Main Palette**

| Token                | Hex       | Usage                                         |
| -------------------- | --------- | --------------------------------------------- |
| **PrimaryColour**    | `#2D5F3F` | Brand colour, headings, icons, buttons        |
| **SecondaryColour**  | `#153315` | Darker accents, contrast, card headers        |
| **BackgroundColour** | `#F8F8F6` | Global background, surfaces, page backgrounds |

### **Brushes**

- `PrimaryBrush`
- `SecondaryBrush`
- `BackgroundBrush`

### **Usage Guidelines**

- Use **PrimaryColour** for key actions, highlighting, emphasis.
- Use **SecondaryColour** sparingly for headers, bold accents, or contrast.
- Backgrounds should primarily be soft off-white (`BackgroundColour`) to maintain readability and a clean aesthetic.
- Avoid introducing new colour tones unless adding to the palette via `Colours.xaml`.

---

# **3. Typography**

Defined in `Styles/Typography.xaml`.

### **Font Family**

- `PrimaryFontFamily` = **Poppins**

### **Text Styles**

#### **H3**

- **20px**, **Bold**
- Section subheadings or medium titles

#### **InputLabel**

- **12px**, Normal
- Form labels, small descriptors

#### **NavHeading**

- **18px**, Normal
- Sidebar or header navigation text

#### **SectionTitle**

- **25px**, Medium, PrimaryBrush
- Large page section titles
- Usually includes vertical padding: `0,20,0,15`

### **General Typography Rules**

- Use Poppins across all views for consistent typographic hierarchy.
- Avoid inline font declarations; always use style keys.
- Keep headings left-aligned for readability.
- Maintain consistent spacing above and below section titles.

---

# **4. Layout & Spacing System**

The project uses consistent spacing patterns across dashboards and views.

### **Spacing Guidelines**

- Page padding: **30–40px** from the window edges
- Section spacing: **20–25px** above titles
- Grid spacing: **10–20px** between UI blocks or columns
- Card internal padding: usually **15–25px**

### **Grid & Alignment**

- Majority of layouts use **Grid + RowDefinitions** for structured sections.
- Cards sit inside:

  - `UniformGrid`
  - `StackPanel` (for vertical lists)
  - `Grid` with proportional spacing

### **Responsiveness (WPF style)**

- Components should expand horizontally (`HorizontalAlignment="Stretch"`)
- Heights should adjust naturally to content (`Height="Auto"`)

---

# **5. Components & Cards**

The `/Styles` folder contains reusable card components:

- `AdminDashCard`
- `QuickActionCard`
- `StatCard`
- `MiniCard`
- `FeaturedEventCard`
- `PopularAttractions`

### **Card Design Principles**

- Rounded corners (typically **CornerRadius 10–20**)
- Light neutral backgrounds
- Soft depth via subtle borders or slight drop shadows
- Icons or images at the top, text content below
- Bottom-aligned action areas (buttons or metadata)

### **Visual Behaviour**

- Cards should remain consistent in:

  - Corner radius
  - Padding
  - Typography inside (use H3, InputLabel)
  - Colour usage (PrimaryBrush for accents)

---

# **6. Buttons**

Defined in `Styles/Buttons.xaml`.

### **General Button Characteristics**

- Rounded corners (radius typically between **6–10**)
- Solid PrimaryColour background for main actions
- White text for contrast
- Hover and pressed states likely defined through setters (e.g., darkened PrimaryColour)
- Consistent internal padding for clickability

### **Button Hierarchy**

#### **Primary Button**

- `Background = PrimaryBrush`
- `Foreground = White`
- Used for major actions: Save, Add, Submit

#### **Secondary Button**

- Light backgrounds
- PrimaryColour border
- Used for Cancel, Back, Less-important actions

---

# **7. Images & Media**

### **Section Headers & Banner Images**

Many views use:

```xaml
<Border CornerRadius="10,10,0,0">
    <Image Stretch="UniformToFill" />
</Border>
```

Guidelines:

- Banner images should fill horizontally with slight top rounding.
- Maintain consistent height across similar screens.
- When using a gradient or overlay, keep brand colours in mind.

### **Icons**

- Use **Segoe Fluent Icons** or custom vector items.
- Icons should inherit `Foreground` from `PrimaryBrush` where appropriate.

---

# **8. Window & Page Structure**

Across views (e.g., `VisitorDashView`, `AdminDashboard`, `EventEditorWindow`):

### **Structure Pattern**

1. **Top Header Banner**

   - Image or header background
   - Rounded top corners

2. **Section Title**

   - Using `SectionTitle` style

3. **Grid Layout**

   - Cards in `UniformGrid` or stacked layouts
   - Consistent spacing margins

4. **Bottom Action Area (Optional)**

---

# **9. Accessibility Considerations**

Although not formally implemented, recommended guidelines:

- Maintain contrast between text and background
  (Primary `#2D5F3F` on white provides good readability)
- Minimum font size: **12px**
- Ensure clickable areas are sufficiently padded
- Avoid relying on colour alone to convey meaning

---

# **10. How to Extend the Design System**

### **Add new colours**

Create them in `Colours.xaml` with:

```xaml
<Color x:Key="NewAccentColour">#XXXXXX</Color>
<SolidColorBrush x:Key="NewAccentBrush" Color="{StaticResource NewAccentColour}" />
```

### **Add new text styles**

Add to `Typography.xaml`, referencing `PrimaryFontFamily`.

### **Add new components**

Mirror structure of existing card styles:

- Define look in its own XAML in `/Styles/`
- Apply using `<Border Style="{StaticResource YourCardStyle}">…</Border>`

---

# **11. Summary**

The OBHP system uses:

- **Poppins** typography
- A natural, green-based colour palette
- Clean layouts with strong spacing
- Rounded cards with consistent padding
- A unified style for headings, navigation, and sections
- A component-based style architecture in `/Styles`

This guide ensures all new screens, controls, and visual features remain consistent with the existing design direction.
