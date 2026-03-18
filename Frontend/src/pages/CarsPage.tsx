// Thin page shell connecting Car schema/api to generic components.
// PoC scaffolding — proves one entity E2E without entity-specific UI code.

import { useEffect, useState, useCallback } from 'react';
import { carApi } from '../api/car.api';
import { carSchema } from '../schemas/car.schema';
import type { CarView } from '../types/car.types';
import type { TableResponse } from '../types/common.types';
import { DataTable } from '../components/DataTable';
import { EntityForm } from '../components/EntityForm';

type Mode = 'list' | 'create' | 'edit';

const PAGE_SIZE = 10;

export function CarsPage() {
  const [mode, setMode] = useState<Mode>('list');
  const [data, setData] = useState<TableResponse<CarView>>({ items: [], totalItems: 0 });
  const [page, setPage] = useState(0);
  const [editingRow, setEditingRow] = useState<Record<string, unknown> | null>(null);
  const [loading, setLoading] = useState(false);

  const load = useCallback(async (p: number) => {
    setLoading(true);
    try {
      const res = await carApi.getAll({ page: p, pageSize: PAGE_SIZE });
      setData(res);
      setPage(p);
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => { load(0); }, [load]);

  function handleEdit(row: Record<string, unknown>) {
    setEditingRow(row);
    setMode('edit');
  }

  async function handleDelete(id: unknown) {
    if (!confirm(`Delete ${carSchema.name} #${id}?`)) return;
    await carApi.delete(id as number);
    load(page);
  }

  async function handleSubmit(payload: Record<string, unknown>) {
    if (mode === 'create') {
      await carApi.create(payload as unknown as CarView);
    } else {
      await carApi.update(payload as unknown as CarView);
    }
    setMode('list');
    setEditingRow(null);
    load(page);
  }

  function handleCancel() {
    setMode('list');
    setEditingRow(null);
  }

  if (mode === 'create' || mode === 'edit') {
    return (
      <div style={{ maxWidth: 500 }}>
        <EntityForm
          schema={carSchema}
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
        <h2>Cars</h2>
        <button onClick={() => setMode('create')}>+ New Car</button>
      </div>
      {loading && <div>Loading...</div>}
      <DataTable
        schema={carSchema}
        data={data.items as unknown as Record<string, unknown>[]}
        total={data.totalItems}
        page={page}
        pageSize={PAGE_SIZE}
        onPageChange={p => load(p)}
        onEdit={handleEdit}
        onDelete={handleDelete}
      />
    </div>
  );
}
