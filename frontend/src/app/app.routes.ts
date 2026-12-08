import { Routes } from '@angular/router';
import { unsavedChangesGuard } from './guards/unsaved-changes.guard';
import { NotFoundComponent } from './pages/not-found/not-found.component';
import { ProductoFormComponent } from './pages/producto-form/producto-form.component';
import { ProductoListaComponent } from './pages/producto-lista/producto-lista.component';

export const routes: Routes = [
  { path: '', redirectTo: 'productos', pathMatch: 'full' },
  { path: 'productos', component: ProductoListaComponent, title: 'Productos' },
  // Las rutas específicas van antes que las que llevan parámetros
  {
    path: 'productos/nuevo',
    component: ProductoFormComponent,
    title: 'Nuevo producto',
    canDeactivate: [unsavedChangesGuard],
  },
  {
    path: 'productos/editar/:id',
    component: ProductoFormComponent,
    title: 'Editar producto',
    canDeactivate: [unsavedChangesGuard],
  },
  // El comodín siempre va al final
  { path: '**', component: NotFoundComponent, title: 'No encontrado' },
];
