import { Component, input, ChangeDetectionStrategy } from '@angular/core';
import {
  ControlContainer,
  FormControl,
  ReactiveFormsModule,
  FormGroupDirective,
} from '@angular/forms';

@Component({
  selector: 'app-unos-lozinke',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [ReactiveFormsModule],
  templateUrl: './unos-lozinke.component.html',
  styleUrls: ['./unos-lozinke.component.css'],
  viewProviders: [{ provide: ControlContainer, useExisting: FormGroupDirective }],
})
export class UnosLozinkeComponent {
  nazivKontrole = input.required<string>();
  placeholder = input('');
  porukaGreske = input('Neispravna lozinka');

  prikaziLozinku = false;

  constructor(private kontejnerKontrole: ControlContainer) {}

  get kontrola(): FormControl {
    return this.kontejnerKontrole.control?.get(this.nazivKontrole()) as FormControl;
  }

  get neispravno(): boolean {
    return !!(this.kontrola?.invalid && this.kontrola?.touched);
  }

  preklopiLozinku(): void {
    this.prikaziLozinku = !this.prikaziLozinku;
  }
}
