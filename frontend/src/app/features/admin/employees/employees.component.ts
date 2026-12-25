import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { LucideAngularModule, Plus, Search, X } from 'lucide-angular';
import { EmployeeListItem, Role } from '../../../core/models/admin.models';
import { AdminService } from '../../../core/services/admin.service';

@Component({
  selector: 'app-employees',
  standalone: true,
  imports: [ReactiveFormsModule, LucideAngularModule],
  templateUrl: './employees.component.html'
})
export class EmployeesComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly admin = inject(AdminService);

  readonly plusIcon = Plus;
  readonly searchIcon = Search;
  readonly closeIcon = X;

  readonly employees = signal<EmployeeListItem[]>([]);
  readonly roles = signal<Role[]>([]);
  readonly search = signal('');
  readonly loading = signal(true);

  readonly modalOpen = signal(false);
  readonly saving = signal(false);
  readonly modalError = signal<string | null>(null);
  readonly editingEmployee = signal<EmployeeListItem | null>(null);
  readonly selectedRoleIds = signal<string[]>([]);
  readonly tempPasswordBanner = signal<{ employeeCode: string; tempPassword: string } | null>(null);

  readonly form = this.fb.nonNullable.group({
    fullName: ['', Validators.required],
    phone: ['', Validators.required],
    email: [''],
    isActive: [true]
  });

  readonly filteredEmployees = computed(() => {
    const q = this.search().trim().toLowerCase();
    if (!q) return this.employees();
    return this.employees().filter(
      (e) =>
        e.fullName.toLowerCase().includes(q) ||
        e.employeeCode.toLowerCase().includes(q) ||
        e.phone.toLowerCase().includes(q) ||
        (e.email?.toLowerCase().includes(q) ?? false)
    );
  });

  ngOnInit(): void {
    this.admin.getRoles().subscribe({
      next: (r) => this.roles.set(r.filter((x) => x.isActive))
    });
    this.loadEmployees();
  }

  openAddModal(): void {
    this.editingEmployee.set(null);
    this.modalError.set(null);
    this.form.setValue({ fullName: '', phone: '', email: '', isActive: true });
    const operatorRole = this.roles().find((r) => r.name === 'Parking Operator');
    this.selectedRoleIds.set(operatorRole ? [operatorRole.id] : []);
    this.modalOpen.set(true);
  }

  openEditModal(emp: EmployeeListItem): void {
    this.editingEmployee.set(emp);
    this.modalError.set(null);
    this.form.setValue({
      fullName: emp.fullName,
      phone: emp.phone,
      email: emp.email ?? '',
      isActive: emp.isActive
    });
    this.selectedRoleIds.set(emp.roles.map((r) => r.id));
    this.modalOpen.set(true);
  }

  closeModal(): void {
    this.modalOpen.set(false);
  }

  toggleRole(roleId: string): void {
    const current = this.selectedRoleIds();
    this.selectedRoleIds.set(
      current.includes(roleId) ? current.filter((id) => id !== roleId) : [...current, roleId]
    );
  }

  saveEmployee(): void {
    if (this.form.invalid) {
      this.modalError.set('Full name and phone number are required.');
      return;
    }

    this.saving.set(true);
    this.modalError.set(null);
    const raw = this.form.getRawValue();
    const editing = this.editingEmployee();

    if (editing) {
      this.admin
        .updateEmployee(editing.id, {
          fullName: raw.fullName,
          phone: raw.phone,
          email: raw.email.trim() || null,
          isActive: raw.isActive,
          roleIds: this.selectedRoleIds()
        })
        .subscribe({
          next: () => {
            this.saving.set(false);
            this.modalOpen.set(false);
            this.loadEmployees();
          },
          error: (err) => {
            this.saving.set(false);
            this.modalError.set(err?.error?.message ?? 'Unable to update employee.');
          }
        });
    } else {
      this.admin
        .createEmployee({
          fullName: raw.fullName,
          phone: raw.phone,
          email: raw.email.trim() || null,
          roleIds: this.selectedRoleIds()
        })
        .subscribe({
          next: (res) => {
            this.saving.set(false);
            this.modalOpen.set(false);
            this.tempPasswordBanner.set({
              employeeCode: res.employee.employeeCode,
              tempPassword: res.temporaryPassword
            });
            this.loadEmployees();
          },
          error: (err) => {
            this.saving.set(false);
            this.modalError.set(err?.error?.message ?? 'Unable to create employee.');
          }
        });
    }
  }

  resetPassword(emp: EmployeeListItem): void {
    this.saving.set(true);
    this.modalError.set(null);
    this.admin.resetEmployeePassword(emp.id).subscribe({
      next: (res) => {
        this.saving.set(false);
        this.modalOpen.set(false);
        this.tempPasswordBanner.set({
          employeeCode: res.employeeCode,
          tempPassword: res.temporaryPassword
        });
      },
      error: (err) => {
        this.saving.set(false);
        this.modalError.set(err?.error?.message ?? 'Unable to reset password.');
      }
    });
  }

  private loadEmployees(): void {
    this.loading.set(true);
    this.admin.getEmployees().subscribe({
      next: (list) => {
        this.employees.set(list);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }
}
