// Categories page — full CRUD via Fusion RPC (reads + commands).
// Reads use useComputedState with server-side invalidation.
// Writes use Fusion Commands (callTypeId: 0) with Session.Default.

import { useState } from 'react';
import { useComputedState } from '@actuallab/fusion-react';
import { AsyncContext } from '@actuallab/core';
import { useFusion } from '../lib/fusion-context';
import { DEFAULT_SESSION } from '../lib/fusion-client';
import { categorySchema } from '../schemas/category.schema';
import type { CategoryView } from '../types/category.types';
import { DataTable } from '../components/DataTable';
import { EntityForm } from '../components/EntityForm';

type Mode = 'list' | 'create' | 'edit';

const PAGE_SIZE = 10;

export function CategoriesPage() {
  const { categoryService } = useFusion();
  const [mode, setMode] = useState<Mode>('list');
  const [page, setPage] = useState(0);
  const [editingRow, setEditingRow] = useState<Record<string, unknown> | null>(null);

  // Fusion RPC reactive read — auto-invalidated when server signals changes after commands.
  const { value: data, isInitial, error } = useComputedState(
    () => {
      const ctx = AsyncContext.current;
      return categoryService.GetAll({ page, pageSize: PAGE_SIZE }, ctx);
    },
    [categoryService, page],
  );

  const items = (data?.items ?? []) as unknown as Record<string, unknown>[];
  const total = data?.totalItems ?? 0;

  // --- Write flows via Fusion RPC Commands ---

  function handleEdit(row: Record<string, unknown>) {
    setEditingRow(row);
    setMode('edit');
  }

  async function handleDelete(id: unknown) {
    if (!confirm(`Delete ${categorySchema.name} #${id}?`)) return;
    await categoryService.Delete({ session: DEFAULT_SESSION, id: id as number });
  }

  async function handleSubmit(payload: Record<string, unknown>) {
    const entity = payload as unknown as CategoryView;
    if (mode === 'create') {
      await categoryService.Create({ session: DEFAULT_SESSION, entity });
    } else {
      await categoryService.Update({ session: DEFAULT_SESSION, entity });
    }
    setMode('list');
    setEditingRow(null);
  }

  function handleCancel() {
    setMode('list');
    setEditingRow(null);
  }

  // --- Render ---

  if (mode === 'create' || mode === 'edit') {
    return (
      <div style={{ maxWidth: 500 }}>
        <EntityForm
          schema={categorySchema}
          initialData={mode === 'edit' ? editingRow : null}
          onSubmit={handleSubmit}
          onCancel={handleCancel}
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
      {isInitial && <div>Loading...</div>}
      {error != null && <div style={{ color: 'red' }}>Error: {String(error)}</div>}
      <DataTable
        schema={categorySchema}
        data={items}
        total={total}
        page={page}
        pageSize={PAGE_SIZE}
        onPageChange={setPage}
        onEdit={handleEdit}
        onDelete={handleDelete}
      />
    </div>
  );
}
