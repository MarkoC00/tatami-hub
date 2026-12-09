import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { Router } from '@angular/router';

import { Toast, ToastService } from '../../../core/services/toast.service';

@Component({
  selector: 'app-toast',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [],
  templateUrl: './toast.component.html',
  styleUrl: './toast.component.css',
})
export class ToastComponent {
  private toastService = inject(ToastService);
  private router = inject(Router);
  protected toasts = this.toastService.toasts;

  /** Klik: toast sa linkom vodi na stranicu; svaki toast se zatim zatvara. */
  klik(toast: Toast): void {
    if (toast.link) {
      this.router.navigate([toast.link.putanja], { queryParams: toast.link.queryParams });
    }
    this.toastService.dismiss(toast.id);
  }
}
