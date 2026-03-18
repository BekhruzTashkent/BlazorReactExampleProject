// PoC UI-layer workarounds for schema gaps.
// These compensate for generator limitations that should be fixed in TSSchema.txt later.

import type { FieldSchema } from '../schemas/car.schema';

/**
 * GAP WORKAROUND #1: Duplicate FK vs relation field.
 * If a relation field's name matches a raw field name, drop the raw field.
 * e.g. schema has both { name:'categoryId', type:'number' } and { name:'categoryId', type:'relation' }
 * — keep only the relation.
 */
export function deduplicateFields(fields: FieldSchema[]): FieldSchema[] {
  const relationNames = new Set(
    fields.filter(f => f.type === 'relation' || f.type === 'relation-multi').map(f => f.name)
  );
  return fields.filter(f => {
    if (f.type !== 'relation' && f.type !== 'relation-multi' && relationNames.has(f.name)) {
      return false; // skip raw field that duplicates a relation
    }
    return true;
  });
}

/**
 * GAP WORKAROUND #2: Collection relations (relation-multi) should not be required in forms.
 * The generator marks List<T> as required because it's non-nullable in C#.
 */
export function isFieldRequired(field: FieldSchema): boolean {
  if (field.type === 'relation-multi') return false;
  return field.required;
}

/**
 * GAP WORKAROUND #4: Humanize raw property names for display labels.
 * "CategoryName" → "Category Name", "carType" → "Car Type"
 */
export function humanizeLabel(label: string): string {
  return label
    .replace(/([a-z])([A-Z])/g, '$1 $2')
    .replace(/([A-Z])([A-Z][a-z])/g, '$1 $2')
    .replace(/^./, s => s.toUpperCase());
}

/** Get visible fields (not hidden), with duplicates removed. */
export function getVisibleFields(fields: FieldSchema[]): FieldSchema[] {
  return deduplicateFields(fields).filter(f => !f.hidden);
}
