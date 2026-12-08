import { AsyncPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Producto } from '../../models/producto';
import { CategoriaService } from '../../services/categoria.service';
import { ProductoService } from '../../services/producto.service';

@Component({
  selector: 'app-producto-form',
  imports: [ReactiveFormsModule, AsyncPipe, RouterLink],
  templateUrl: './producto-form.component.html',
  styleUrl: './producto-form.component.css',
})
export class ProductoFormComponent {
  private formBuilder = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private productoService = inject(ProductoService);
  private categoriaService = inject(CategoriaService);

  // Categorías para el <select>, se leen en el HTML con el pipe async
  categorias$ = this.categoriaService.getCategorias();

  // Si hay :id en la ruta estamos editando
  productoId: number | null = null;
  errorServidor = signal('');

  productoForm = this.formBuilder.group({
    nombre: ['', [Validators.required, Validators.maxLength(100)]],
    precio: [null as number | null, [Validators.required, Validators.min(0.01)]],
    stock: [null as number | null, [Validators.required, Validators.min(0)]],
    categoriaId: [null as number | null, Validators.required],
    activo: [true],
  });

  constructor() {
    const idRuta = this.route.snapshot.params['id'];
    if (idRuta) {
      this.productoId = Number(idRuta);
      this.productoService.getProductoById(this.productoId).subscribe({
        next: (producto) => {
          // patchValue: carga solo las propiedades que le pasamos
          this.productoForm.patchValue({
            nombre: producto.nombre,
            precio: producto.precio,
            stock: producto.stock,
            categoriaId: producto.categoriaId,
            activo: producto.activo,
          });
        },
        error: () => this.router.navigate(['/productos']),
      });
    }
  }

  get esEdicion(): boolean {
    return this.productoId !== null;
  }

  // Lo usa el guard CanDeactivate
  hasUnsavedChanges(): boolean {
    return this.productoForm.dirty;
  }

  onSubmit(): void {
    if (this.productoForm.invalid) {
      this.productoForm.markAllAsTouched();
      return;
    }

    const producto = this.productoForm.value as Producto;
    this.errorServidor.set('');

    const peticion = this.esEdicion
      ? this.productoService.updateProducto(this.productoId!, producto)
      : this.productoService.createProducto(producto);

    peticion.subscribe({
      next: () => {
        // Se guardó: ya no hay cambios pendientes, el guard deja salir
        this.productoForm.markAsPristine();
        this.router.navigate(['/productos']);
      },
      error: (err: HttpErrorResponse) => {
        // BadRequest("mensaje") llega como texto; las Data Annotations llegan como objeto
        this.errorServidor.set(
          typeof err.error === 'string' ? err.error : 'Los datos enviados no son válidos'
        );
      },
    });
  }
}
