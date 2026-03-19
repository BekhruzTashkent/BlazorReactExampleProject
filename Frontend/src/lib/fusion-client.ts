// Fusion RPC service layer — hub, peer, service definitions + typed clients.
// Server is ActualLab.Fusion v11.4.7; TS client is @actuallab/* v12.1.100.
// Uses "json5" format (v11 does not support "json5np" added in v12).
// The "json5" format sends PascalCase property names (.NET convention),
// so we normalize responses to camelCase to match our TypeScript types.

import { FusionHub, defineComputeService } from "@actuallab/fusion-rpc";
import { RpcClientPeer, RpcPeerStateMonitor } from "@actuallab/rpc";
import type { AsyncContext } from "@actuallab/core";
import type { TableOptions, TableResponse } from "../types/common.types";
import type { CarView } from "../types/car.types";
import type { CategoryView } from "../types/category.types";

// --- Casing normalizer ---
// The "json5" format may use PascalCase property names (.NET convention).
// toCamelCase normalizes output to match TS types; it's a no-op if already camelCase.

function toCamelCase<T>(obj: unknown): T {
  if (Array.isArray(obj)) return obj.map(item => toCamelCase(item)) as T;
  if (obj !== null && typeof obj === 'object') {
    return Object.fromEntries(
      Object.entries(obj as Record<string, unknown>).map(([k, v]) => [
        k[0].toLowerCase() + k.slice(1),
        toCamelCase(v),
      ])
    ) as T;
  }
  return obj as T;
}

// --- Service Definitions ---
// Must match .NET interface names exactly.
// Compute methods default to callTypeId: 1 (cached + server-side invalidation).
// When adding commands (Create/Update/Delete), use callTypeId: 0.

export const CarServiceDef = defineComputeService("ICarService", {
  GetAll: { args: [{}] },   // (TableOptions) → TableResponse<CarView>
  Get:    { args: [0] },    // (long Id) → CarView
  Create: { args: [{}], callTypeId: 0 },  // (CreateCarCommand) → void
  Update: { args: [{}], callTypeId: 0 },  // (UpdateCarCommand) → void
  Delete: { args: [{}], callTypeId: 0 },  // (DeleteCarCommand) → void
});

export const CategoryServiceDef = defineComputeService("ICategoryService", {
  GetAll: { args: [{}] },   // (TableOptions) → TableResponse<CategoryView>
  Get:    { args: [0] },    // (long Id) → CategoryView
  Create: { args: [{}], callTypeId: 0 },  // (CreateCategoryCommand) → void
  Update: { args: [{}], callTypeId: 0 },  // (UpdateCategoryCommand) → void
  Delete: { args: [{}], callTypeId: 0 },  // (DeleteCategoryCommand) → void
});

// --- Command types (match .NET *Command records) ---
// Session is serialized as a plain string (the session ID). Session.Default.Id = "~".

export const DEFAULT_SESSION = "~";

export interface CreateCarCommand { session: string; entity: CarView; }
export interface UpdateCarCommand { session: string; entity: CarView; }
export interface DeleteCarCommand { session: string; id: number; }

export interface CreateCategoryCommand { session: string; entity: CategoryView; }
export interface UpdateCategoryCommand { session: string; entity: CategoryView; }
export interface DeleteCategoryCommand { session: string; id: number; }

// --- Typed Client Interfaces ---

export interface ICarService {
  GetAll(options: TableOptions, ctx?: AsyncContext): Promise<TableResponse<CarView>>;
  Get(id: number, ctx?: AsyncContext): Promise<CarView>;
  Create(command: CreateCarCommand): Promise<void>;
  Update(command: UpdateCarCommand): Promise<void>;
  Delete(command: DeleteCarCommand): Promise<void>;
}

export interface ICategoryService {
  GetAll(options: TableOptions, ctx?: AsyncContext): Promise<TableResponse<CategoryView>>;
  Get(id: number, ctx?: AsyncContext): Promise<CategoryView>;
  Create(command: CreateCategoryCommand): Promise<void>;
  Update(command: UpdateCategoryCommand): Promise<void>;
  Delete(command: DeleteCategoryCommand): Promise<void>;
}

// --- Hub + Peer ---

function getWsUrl(): string {
  const loc = window.location;
  const protocol = loc.protocol === "https:" ? "wss:" : "ws:";
  return `${protocol}//${loc.host}/rpc/ws`;
}

export const hub = new FusionHub();
export const peer = new RpcClientPeer(hub, getWsUrl(), "json5");
hub.addPeer(peer);
export const monitor = new RpcPeerStateMonitor(peer);

// --- Raw RPC proxies (PascalCase responses) ---

const rawCarService = hub.addClient<{
  GetAll(options: TableOptions, ctx?: AsyncContext): Promise<unknown>;
  Get(id: number, ctx?: AsyncContext): Promise<unknown>;
  Create(command: CreateCarCommand): Promise<unknown>;
  Update(command: UpdateCarCommand): Promise<unknown>;
  Delete(command: DeleteCarCommand): Promise<unknown>;
}>(peer, CarServiceDef);

const rawCategoryService = hub.addClient<{
  GetAll(options: TableOptions, ctx?: AsyncContext): Promise<unknown>;
  Get(id: number, ctx?: AsyncContext): Promise<unknown>;
  Create(command: CreateCategoryCommand): Promise<unknown>;
  Update(command: UpdateCategoryCommand): Promise<unknown>;
  Delete(command: DeleteCategoryCommand): Promise<unknown>;
}>(peer, CategoryServiceDef);

// --- Normalized service clients (camelCase) ---
// Wraps the raw RPC proxy to normalize PascalCase → camelCase.
// If the server already sends camelCase (e.g. after upgrading to json5np),
// toCamelCase is a no-op for already-lowercase keys.

export const carService: ICarService = {
  GetAll: async (options, ctx?) => {
    const raw = await rawCarService.GetAll(options, ctx);
    return toCamelCase<TableResponse<CarView>>(raw);
  },
  Get: async (id, ctx?) => {
    const raw = await rawCarService.Get(id, ctx);
    return toCamelCase<CarView>(raw);
  },
  Create: (command) => rawCarService.Create(command) as Promise<void>,
  Update: (command) => rawCarService.Update(command) as Promise<void>,
  Delete: (command) => rawCarService.Delete(command) as Promise<void>,
};

export const categoryService: ICategoryService = {
  GetAll: async (options, ctx?) => {
    const raw = await rawCategoryService.GetAll(options, ctx);
    return toCamelCase<TableResponse<CategoryView>>(raw);
  },
  Get: async (id, ctx?) => {
    const raw = await rawCategoryService.Get(id, ctx);
    return toCamelCase<CategoryView>(raw);
  },
  Create: (command) => rawCategoryService.Create(command) as Promise<void>,
  Update: (command) => rawCategoryService.Update(command) as Promise<void>,
  Delete: (command) => rawCategoryService.Delete(command) as Promise<void>,
};

// --- Start ---

peer.run().catch(err => console.error("[Fusion] peer.run() error:", err));
