// Thin page shell — proves schema-driven approach generalizes to second entity.
// PoC scaffolding — zero entity-specific UI logic.

import { useEffect, useState, useCallback } from 'react';
import { categoryApi } from '../api/category.api';
import { categorySchema } from '../schemas/category.schema';
import type { CategoryView } from '../types/category.types';
import type { TableResponse } from '../types/common.types';
import { DataTable } from '../components/DataTable';
import { EntityForm } from '../components/EntityForm';

type Mode = 'list' | 'create' | 'edit';

const PAGE_SIZE = 10;

export function CategoriesPage() {
  const [mode, setMode] = useState<Mode>('list');
  const [data, setData] = useState<TableResponse<CategoryView>>({ items: [], totalItems: 0 });
  const [page, setPage] = useState(0);
  const [editingRow, setEditingRow] = useState<Record<string, unknown> | null>(null);
  const [loading, setLoading] = useState(false);

  const load = useCallback(async (p: number) => {
    setLoading(true);
    try {
      const res = await categoryApi.getAll({ page: p, pageSize: PAGE_SIZE });
      setData(res);
      setPage(p);
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => { load(0); }, [load]);

  async function handleDelete(id: unknown) {
    if (!confirm(`Delete ${categorySchema.name} #${id}?`)) return;
    await categoryApi.delete(id as number);
    load(page);
  }

  async function handleSubmit(payload: Record<string, unknown>) {
    if (mode === 'create') {
      await categoryApi.create(payload as unknown as CategoryView);
    } else {
      await categoryApi.update(payload as unknown as CategoryView);
    }
    setMode('list');
    setEditingRow(null);
    load(page);
  }

  if (mode === 'create' || mode === 'edit') {
    return (
      <div style={{ maxWidth: 500 }}>
        <EntityForm
          schema={categorySchema}
          initialData={mode === 'edit' ? editingRow : null}
          onSubmit={handleSubmit}
          onCancel={() => { setMode('list'); setEditingRow(null); }}
        />
      </div>
    );
  }

  return (
    <div>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 12 }}>
        <h2>Categories</h2>
        <button onClick={() => setMode('create')}>+ New Category</button>
      </div>
      {loading && <div>Loading...</div>}
      <DataTable
        schema={categorySchema}
        data={data.items as unknown as Record<string, unknown>[]}
        total={data.totalItems}
        page={page}
        pageSize={PAGE_SIZE}
        onPageChange={p => load(p)}
        onEdit={row => { setEditingRow(row); setMode('edit'); }}
        onDelete={handleDelete}
      />
    </div>
  );
}
