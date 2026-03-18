// Generic schema-driven data table.
// PoC scaffolding — not generated, not production-ready.

import { useEffect, useState } from 'react';
import type { EntitySchema, FieldSchema } from '../schemas/car.schema';
import type { TableResponse } from '../types/common.types';
import { getVisibleFields, humanizeLabel } from '../lib/schema-utils';
import { apiClient } from '../api/client';

type Row = Record<string, unknown>;

interface DataTableProps {
  schema: EntitySchema;
  data: Row[];
  total: number;
  page: number;
  pageSize: number;
  onPageChange: (page: number) => void;
  onEdit: (row: Row) => void;
  onDelete: (id: unknown) => void;
}

// Cache for relation display values
const relationCache = new Map<string, Map<unknown, string>>();

async function loadRelationOptions(field: FieldSchema): Promise<Map<unknown, string>> {
  const cacheKey = field.relation!.endpoint;
  if (relationCache.has(cacheKey)) return relationCache.get(cacheKey)!;

  const res = await apiClient.get<TableResponse<Row>>(
    field.relation!.endpoint, { page: 0, pageSize: 1000 }
  );
  const map = new Map<unknown, string>();
  for (const item of res.items) {
    map.set(item[field.relation!.valueField], String(item[field.relation!.displayField] ?? ''));
  }
  relationCache.set(cacheKey, map);
  return map;
}

export function DataTable({
  schema, data, total, page, pageSize, onPageChange, onEdit, onDelete,
}: DataTableProps) {
  const fields = getVisibleFields(schema.fields);
  const totalPages = Math.max(1, Math.ceil(total / pageSize));

  // Load relation display values
  const [relationMaps, setRelationMaps] = useState<Record<string, Map<unknown, string>>>({});

  useEffect(() => {
    const relationFields = fields.filter(f => f.type === 'relation' && f.relation);
    if (relationFields.length === 0) return;

    Promise.all(
      relationFields.map(async f => {
        const map = await loadRelationOptions(f);
        return [f.name, map] as const;
      })
    ).then(entries => {
      setRelationMaps(Object.fromEntries(entries));
    });
  }, [schema.name]);

  function renderCell(row: Row, field: FieldSchema): string {
    const value = row[field.name];

    if (field.type === 'relation' && field.relation) {
      const map = relationMaps[field.name];
      if (map) return map.get(value) ?? String(value ?? '');
      return String(value ?? '');
    }

    if (field.type === 'relation-multi') {
      const arr = value as unknown[] | null;
      return arr ? `${arr.length} item(s)` : '\u2014';
    }

    if (field.type === 'boolean') return value ? 'Yes' : 'No';
    if (field.type === 'date') {
      if (!value) return '\u2014';
      return new Date(String(value)).toLocaleDateString();
    }

    return String(value ?? '\u2014');
  }

  return (
    <div>
      <table style={{ width: '100%', borderCollapse: 'collapse' }}>
        <thead>
          <tr>
            {fields.map(f => (
              <th key={f.name} style={{ border: '1px solid #ddd', padding: '8px', textAlign: 'left', background: '#f5f5f5' }}>
                {humanizeLabel(f.label)}
              </th>
            ))}
            <th style={{ border: '1px solid #ddd', padding: '8px', background: '#f5f5f5' }}>Actions</th>
          </tr>
        </thead>
        <tbody>
          {data.length === 0 && (
            <tr>
              <td colSpan={fields.length + 1} style={{ textAlign: 'center', padding: '16px', color: '#999' }}>
                No records found.
              </td>
            </tr>
          )}
          {data.map((row, i) => (
            <tr key={String(row[schema.primaryKey] ?? i)}>
              {fields.map(f => (
                <td key={f.name} style={{ border: '1px solid #ddd', padding: '8px' }}>
                  {renderCell(row, f)}
                </td>
              ))}
              <td style={{ border: '1px solid #ddd', padding: '8px' }}>
                <button onClick={() => onEdit(row)} style={{ marginRight: 4 }}>Edit</button>
                <button onClick={() => onDelete(row[schema.primaryKey])}>Delete</button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>

      {totalPages > 1 && (
        <div style={{ marginTop: 8, display: 'flex', gap: 4, alignItems: 'center' }}>
          <button disabled={page <= 0} onClick={() => onPageChange(page - 1)}>Prev</button>
          <span>Page {page + 1} of {totalPages}</span>
          <button disabled={page >= totalPages - 1} onClick={() => onPageChange(page + 1)}>Next</button>
        </div>
      )}
    </div>
  );
}
