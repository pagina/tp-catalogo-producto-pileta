import { CanDeactivateFn } from '@angular/router';
import { ProductoFormComponent } from '../pages/producto-form/producto-form.component';

// Guard funcional CanDeactivate: avisa si se intenta salir del formulario con cambios sin guardar
export const unsavedChangesGuard: CanDeactivateFn<ProductoFormComponent> = (
  component,
  currentRoute,
  currentState,
  nextState
) => {
  return component.hasUnsavedChanges()
    ? confirm('Tienes cambios sin guardar. ¿Seguro que quieres salir?')
    : true;
};
