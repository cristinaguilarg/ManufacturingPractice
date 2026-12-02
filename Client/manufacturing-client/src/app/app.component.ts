import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ManufacturingService } from './services/manufacturing.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css',
})
export class AppComponent implements OnInit {
  api = inject(ManufacturingService);
  tab: 'wips' | 'materials' | 'customers' = 'wips';
  errorMsg = '';

  customers: any[] = [];
  materials: any[] = [];
  wips: any[] = [];

  custForm: any = { customerCode: '', name: '' };
  matForm: any = {
    partNumber: '',
    description: '',
    onHandQty: 0,
    unitOfMeasure: 'EA',
  };
  wipForm: any = {
    serialNumber: '',
    workOrder: '',
    customerId: null,
    partNumber: '',
    operation: 'Assembly',
    status: 'In Process',
  };

  selectedWip: any = null;
  assignMatId: number | null = null;
  assignQty = 1;

  ngOnInit() {
    this.loadAll();
  }

  loadAll() {
    this.errorMsg = '';
    this.api.getCustomers().subscribe({
      next: (d) => (this.customers = d),
      error: this.handleError,
    });
    this.api.getMaterials().subscribe({
      next: (d) => (this.materials = d),
      error: this.handleError,
    });
    this.api.getWips().subscribe({
      next: (d) => {
        this.wips = d;
        if (this.selectedWip) {
          this.selectedWip =
            this.wips.find((x) => x.id === this.selectedWip.id) || null;
        }
      },
      error: this.handleError,
    });
  }

  private handleError = (err: any) => {
    this.errorMsg =
      typeof err.error === 'string'
        ? err.error
        : err.error?.title ||
          'No se pudo conectar con la API. Verifica que el backend esté ejecutándose.';
  };

  submitCustomer() {
    this.api.saveCustomer(this.custForm).subscribe({
      next: () => {
        this.resetCustForm();
        this.loadAll();
      },
      error: this.handleError,
    });
  }

  editCustomer(c: any) {
    this.custForm = { ...c };
  }

  removeCustomer(id: number) {
    this.api
      .deleteCustomer(id)
      .subscribe({ next: () => this.loadAll(), error: this.handleError });
  }

  resetCustForm() {
    this.custForm = { customerCode: '', name: '' };
  }

  submitMaterial() {
    this.api.saveMaterial(this.matForm).subscribe({
      next: () => {
        this.resetMatForm();
        this.loadAll();
      },
      error: this.handleError,
    });
  }

  editMaterial(m: any) {
    this.matForm = { ...m };
  }

  removeMaterial(id: number) {
    this.api
      .deleteMaterial(id)
      .subscribe({ next: () => this.loadAll(), error: this.handleError });
  }

  resetMatForm() {
    this.matForm = {
      partNumber: '',
      description: '',
      onHandQty: 0,
      unitOfMeasure: 'EA',
    };
  }

  submitWip() {
    this.api.saveWip(this.wipForm).subscribe({
      next: () => {
        this.resetWipForm();
        this.loadAll();
      },
      error: this.handleError,
    });
  }

  editWip(w: any) {
    this.wipForm = { ...w };
  }

  removeWip(id: number) {
    if (this.selectedWip?.id === id) this.selectedWip = null;
    this.api
      .deleteWip(id)
      .subscribe({ next: () => this.loadAll(), error: this.handleError });
  }

  resetWipForm() {
    this.wipForm = {
      serialNumber: '',
      workOrder: '',
      customerId: null,
      partNumber: '',
      operation: 'Assembly',
      status: 'In Process',
    };
  }

  selectWipForMaterials(w: any) {
    this.selectedWip = w;
    this.assignMatId = null;
    this.assignQty = 1;
  }

  addMaterialToWip() {
    if (!this.selectedWip || !this.assignMatId) return;
    this.api
      .assignMaterial(this.selectedWip.id, this.assignMatId, this.assignQty)
      .subscribe({
        next: () => {
          this.assignQty = 1;
          this.loadAll();
        },
        error: this.handleError,
      });
  }

  unassignMaterial(assignmentId: number) {
    this.api.removeMaterial(assignmentId).subscribe({
      next: () => this.loadAll(),
      error: this.handleError,
    });
  }
}
