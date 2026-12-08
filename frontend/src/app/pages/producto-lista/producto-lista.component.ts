import { CurrencyPipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Producto } from '../../models/producto';
import { ProductoService } from '../../services/producto.service';

@Component({
  selector: 'app-producto-lista',
  imports: [RouterLink, CurrencyPipe],
  templateUrl: './producto-lista.component.html',
  styleUrl: './producto-lista.component.css',
})
export class ProductoListaComponent {
  private productoService = inject(ProductoService);
  private router = inject(Router);

  // Estado con signals
  productos = signal<Producto[]>([]);
  termino = signal('');
  cargando = signal(true);
  error = signal('');

  // Lista filtrada por nombre, se recalcula sola cuando cambia productos o termino
  productosFiltrados = computed(() => {
    const texto = this.termino().trim().toLowerCase();
    return this.productos().filter((p) => p.nombre.toLowerCase().includes(texto));
  });

  constructor() {
    this.cargarProductos();
  }

  cargarProductos(): void {
    this.productoService.getProductos().subscribe({
      next: (productos) => {
        this.productos.set(productos);
        this.cargando.set(false);
      },
      error: () => {
        this.error.set('No se pudo conectar con la API. ¿Está corriendo el backend?');
        this.cargando.set(false);
      },
    });
  }

  buscar(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.termino.set(input.value);
  }

  editar(id: number): void {
    this.router.navigate(['/productos/editar', id]);
  }

  eliminar(producto: Producto): void {
    if (!confirm(`¿Eliminar "${producto.nombre}"?`)) {
      return;
    }
    this.productoService.deleteProducto(producto.id!).subscribe({
      next: () => {
        // update: el nuevo valor depende del valor anterior de la lista
        this.productos.update((lista) => lista.filter((p) => p.id !== producto.id));
      },
      error: () => this.error.set('No se pudo eliminar el producto'),
    });
  }
}
