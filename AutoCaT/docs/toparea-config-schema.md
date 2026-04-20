# TopArea Config Schema

## Primary Fields

- `WidgetKey`
- `WidgetOptions`

TopArea configuration now treats `WidgetKey + WidgetOptions` as the authoritative schema.

## Legacy Fields

- `WidgetType`
- `ContentTemplate`

Legacy fields are still read for compatibility, but they are normalized into primary fields during load/save.

## Migration Behavior

- `TopAreaConfigRoot.Normalize()` enforces schema version and normalizes all slots.
- `TopAreaSlotConfig.EnsurePrimaryFields()`:
  - fills missing `WidgetKey` from `WidgetType`
  - fills missing `WidgetOptions` from `ContentTemplate`
  - syncs legacy fields from primary fields for transition period
- Migration fallback usage is emitted via debug output for tracking.

## Current Version

- `SchemaVersion = 2`
