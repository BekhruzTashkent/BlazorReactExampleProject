// Generic schema-driven entity form.
// PoC scaffolding — not generated, not production-ready.

import { useEffect, useState } from 'react';
import type { EntitySchema, FieldSchema } from '../schemas/car.schema';
import type { TableResponse } from '../types/common.types';
import { getVisibleFields, humanizeLabel, isFieldRequired } from '../lib/schema-utils';
import { apiClient } from '../api/client';

interface EntityFormProps {
  schema: EntitySchema;
  initialData?: Record<string, unknown> | null;
  onSubmit: (data: Record<string, unknown>) => Promise<void>;
  onCancel: () => void;
}

interface RelationOption {
  value: unknown;
  label: string;
  fullRecord: Record<string, unknown>;
}

export function EntityForm({ schema, initialData, onSubmit, onCancel }: EntityFormProps) {
  const isEdit = !!initialData;
  const fields = getVisibleFields(schema.fields);
  const [formData, setFormData] = useState<Record<string, unknown>>({});
  const [relationOptions, setRelationOptions] = useState<Record<string, RelationOption[]>>({});
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  // Initialize form data
  useEffect(() => {
    if (initialData) {
      setFormData({ ...initialData });
    } else {
      const defaults: Record<string, unknown> = {};
      for (const f of fields) {
        if (f.type === 'boolean') defaults[f.name] = false;
        else if (f.type === 'number' || f.type === 'relation') defaults[f.name] = 0;
        else if (f.type === 'relation-multi') defaults[f.name] = [];
        else defaults[f.name] = '';
      }
      setFormData(defaults);
    }
  }, [initialData, schema.name]);

  // Load relation options
  useEffect(() => {
    const relationFields = fields.filter(f => (f.type === 'relation') && f.relation);
    if (relationFields.length === 0) return;

    Promise.all(
      relationFields.map(async f => {
        const res = await apiClient.get<TableResponse<Record<string, unknown>>>(
          f.relation!.endpoint, { Page: 0, PageSize: 1000 }
        );
        const options: RelationOption[] = res.items.map(item => ({
          value: item[f.relation!.valueField],
          label: String(item[f.relation!.displayField] ?? ''),
          fullRecord: item,
        }));
        return [f.name, options] as const;
      })
    ).then(entries => {
      setRelationOptions(Object.fromEntries(entries));
    });
  }, [schema.name]);

  function setValue(name: string, value: unknown) {
    setFormData(prev => ({ ...prev, [name]: value }));
  }

  /**
   * PoC WORKAROUND: PUT flow for relations.
   * When editing Car and changing categoryId, we must send full categoryView
   * because the backend's Reattach method maps null View → null Entity → lost record.
   * We look up the full record from loaded relation options and attach it.
   */
  function buildSubmitPayload(): Record<string, unknown> {
    const payload = { ...formData };

    // PoC WORKAROUND: Always explicitly set relation view fields.
    // Without this, the C# default `= new()` on CarView.CategoryView creates
    // an empty object (Id=0), and Reattach fails with .First() on a non-existent Id.
    // By sending null explicitly, we override the C# default.
    // For UPDATE, we attach the full record to prevent the known Reattach-null-delete bug.
    for (const f of fields) {
      if (f.type === 'relation' && f.relation) {
        const viewFieldName = f.relation.entity + 'View';
        const selectedId = payload[f.name];
        const options = relationOptions[f.name];
        const selected = options?.find(o => String(o.value) === String(selectedId));

        if (selected) {
          // PoC WORKAROUND: Send relation record with scalar fields only.
          // Full record includes nested collections (carsView) which cause
          // deep validation errors. Strip arrays/objects, keep primitives
          // (id, categoryName, carType etc.) to satisfy both ASP.NET Core
          // model validation and Reattach's .First(x => x.Id == ...) lookup.
          const flat: Record<string, unknown> = {};
          for (const [k, v] of Object.entries(selected.fullRecord)) {
            if (!Array.isArray(v) && (v === null || typeof v !== 'object')) {
              flat[k] = v;
            }
          }
          payload[viewFieldName] = flat;
        } else {
          // No selection: null overrides C# = new() default
          payload[viewFieldName] = null;
        }
      }
    }

    // Ensure hidden primary key is included
    if (initialData && schema.primaryKey) {
      payload[schema.primaryKey] = initialData[schema.primaryKey];
    }

    return payload;
  }

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setSubmitting(true);
    setError(null);
    try {
      await onSubmit(buildSubmitPayload());
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Unknown error');
    } finally {
      setSubmitting(false);
    }
  }

  function renderField(field: FieldSchema) {
    const value = formData[field.name];
    const required = isFieldRequired(field);

    // Skip relation-multi in forms for now (PoC: only single relations)
    if (field.type === 'relation-multi') return null;

    if (field.type === 'relation' && field.relation) {
      const options = relationOptions[field.name] ?? [];
      return (
        <select
          value={String(value ?? '')}
          onChange={e => setValue(field.name, Number(e.target.value))}
          required={required}
        >
          <option value="">— Select —</option>
          {options.map(o => (
            <option key={String(o.value)} value={String(o.value)}>{o.label}</option>
          ))}
        </select>
      );
    }

    if (field.type === 'boolean') {
      return (
        <input
          type="checkbox"
          checked={!!value}
          onChange={e => setValue(field.name, e.target.checked)}
        />
      );
    }

    if (field.type === 'date') {
      return (
        <input
          type="date"
          value={value ? String(value).substring(0, 10) : ''}
          onChange={e => setValue(field.name, e.target.value)}
          required={required}
        />
      );
    }

    if (field.type === 'number') {
      return (
        <input
          type="number"
          value={value !== undefined && value !== null ? String(value) : ''}
          onChange={e => setValue(field.name, e.target.value === '' ? '' : Number(e.target.value))}
          required={required}
        />
      );
    }

    // Default: string / enum
    return (
      <input
        type="text"
        value={String(value ?? '')}
        onChange={e => setValue(field.name, e.target.value)}
        required={required}
      />
    );
  }

  return (
    <form onSubmit={handleSubmit}>
      <h3>{isEdit ? 'Edit' : 'Create'} {schema.name}</h3>
      {error && <div style={{ color: 'red', marginBottom: 8 }}>{error}</div>}

      {fields.map(field => {
        const rendered = renderField(field);
        if (!rendered) return null;
        return (
          <div key={field.name} style={{ marginBottom: 12 }}>
            <label style={{ display: 'block', marginBottom: 4, fontWeight: 'bold' }}>
              {humanizeLabel(field.label)}
              {isFieldRequired(field) && <span style={{ color: 'red' }}> *</span>}
            </label>
            {rendered}
          </div>
        );
      })}

      <div style={{ marginTop: 16, display: 'flex', gap: 8 }}>
        <button type="submit" disabled={submitting}>
          {submitting ? 'Saving...' : isEdit ? 'Update' : 'Create'}
        </button>
        <button type="button" onClick={onCancel}>Cancel</button>
      </div>
    </form>
  );
}
