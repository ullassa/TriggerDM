import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AutomationService } from 'src/app/core/services/automation.service';
import { ToastService } from 'src/app/core/services/toast.service';

@Component({
  selector: 'app-create-automation',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <div class="min-h-screen bg-gradient-to-br from-slate-900 via-slate-800 to-slate-900 p-8">
      <div class="max-w-2xl mx-auto">
        <h1 class="text-4xl font-bold text-white mb-8">Create Automation</h1>

        <div class="bg-slate-800 bg-opacity-50 backdrop-blur border border-slate-700 rounded-xl p-8">
          <form [formGroup]="automationForm" (ngSubmit)="onSubmit()" class="space-y-6">
            <!-- Name -->
            <div>
              <label class="block text-sm font-medium text-slate-200 mb-2">Automation Name</label>
              <input
                type="text"
                formControlName="name"
                class="w-full px-4 py-2 bg-slate-700 border border-slate-600 rounded-lg text-white placeholder-slate-400 focus:outline-none focus:ring-2 focus:ring-blue-500"
                placeholder="e.g., Lead Capture"
              />
            </div>

            <!-- Description -->
            <div>
              <label class="block text-sm font-medium text-slate-200 mb-2">Description</label>
              <textarea
                formControlName="description"
                rows="3"
                class="w-full px-4 py-2 bg-slate-700 border border-slate-600 rounded-lg text-white placeholder-slate-400 focus:outline-none focus:ring-2 focus:ring-blue-500"
                placeholder="Describe what this automation does"
              ></textarea>
            </div>

            <!-- Keywords -->
            <div>
              <label class="block text-sm font-medium text-slate-200 mb-2">Trigger Keywords (comma-separated)</label>
              <input
                type="text"
                formControlName="keywords"
                class="w-full px-4 py-2 bg-slate-700 border border-slate-600 rounded-lg text-white placeholder-slate-400 focus:outline-none focus:ring-2 focus:ring-blue-500"
                placeholder="link, guide, ebook, course"
              />
              <p class="text-slate-400 text-sm mt-2">When someone comments these keywords, the auto reply will be sent</p>
            </div>

            <!-- Auto Reply Message -->
            <div>
              <label class="block text-sm font-medium text-slate-200 mb-2">Auto Reply Message</label>
              <textarea
                formControlName="autoReplyMessage"
                rows="4"
                class="w-full px-4 py-2 bg-slate-700 border border-slate-600 rounded-lg text-white placeholder-slate-400 focus:outline-none focus:ring-2 focus:ring-blue-500"
                placeholder="The message to send when keywords are triggered..."
              ></textarea>
            </div>

            <!-- Optional Link -->
            <div>
              <label class="block text-sm font-medium text-slate-200 mb-2">Optional CTA Link</label>
              <input
                type="url"
                formControlName="optionalLink"
                class="w-full px-4 py-2 bg-slate-700 border border-slate-600 rounded-lg text-white placeholder-slate-400 focus:outline-none focus:ring-2 focus:ring-blue-500"
                placeholder="https://example.com"
              />
            </div>

            <!-- Submit -->
            <button
              type="submit"
              [disabled]="isLoading"
              class="w-full py-2 bg-blue-600 hover:bg-blue-700 text-white font-semibold rounded-lg transition duration-200"
            >
              {{ isLoading ? 'Creating...' : 'Create Automation' }}
            </button>
          </form>
        </div>
      </div>
    </div>
  `,
  styles: []
})
export class CreateAutomationComponent implements OnInit {
  automationForm!: FormGroup;
  isLoading = false;

  constructor(
    private fb: FormBuilder,
    private automationService: AutomationService,
    private toastService: ToastService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.automationForm = this.fb.group({
      name: ['', [Validators.required]],
      description: ['', []],
      keywords: ['', [Validators.required]],
      autoReplyMessage: ['', [Validators.required]],
      optionalLink: ['', [Validators.pattern('https?://.+')]],
      instagramAccountId: ['', [Validators.required]] // Would be populated from account selection
    });
  }

  onSubmit(): void {
    if (this.automationForm.invalid) {
      this.toastService.error('Please fill all required fields');
      return;
    }

    this.isLoading = true;
    const formValue = this.automationForm.value;
    const payload = {
      ...formValue,
      keywords: formValue.keywords.split(',').map((k: string) => k.trim())
    };

    this.automationService.createAutomation(payload).subscribe({
      next: () => {
        this.toastService.success('Automation created successfully!');
        this.router.navigate(['/automations']);
      },
      error: (error) => {
        this.isLoading = false;
        this.toastService.error(error.error?.message || 'Failed to create automation');
      }
    });
  }
}
