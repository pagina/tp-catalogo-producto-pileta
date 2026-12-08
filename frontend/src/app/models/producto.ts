import { Categoria } from './categoria';

export interface Producto {
  id?: number;
  nombre: string;
  precio: number;
  stock: number;
  categoriaId: number;
  activo: boolean;
  categoria?: Categoria | null;
}
