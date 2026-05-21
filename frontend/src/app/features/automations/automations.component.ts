import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { AutomationService } from 'src/app/core/services/automation.service';
import { Automation } from 'src/app/core/models';

@Component({
  selector: 'app-automations',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="min-h-screen bg-gradient-to-br from-slate-900 via-slate-800 to-slate-900 p-8">
      <div class="max-w-7xl mx-auto">
        <!-- Header -->
        <div class="flex items-center justify-between mb-8">
          <div>
            <h1 class="text-4xl font-bold text-white">Automations</h1>
            <p class="text-slate-400 mt-2">Manage your Instagram comment automations</p>
          </div>
          <a routerLink="/automations/create" class="px-6 py-2 bg-blue-600 hover:bg-blue-700 text-white font-semibold rounded-lg transition">
            Create Automation
          </a>
        </div>

        <!-- Automations Grid -->
        <div *ngIf="automations.length > 0; else noAutomations" class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          <div *ngFor="let automation of automations" class="bg-slate-800 bg-opacity-50 backdrop-blur border border-slate-700 rounded-xl p-6 hover:border-slate-600 transition">
            <div class="flex items-start justify-between mb-4">
              <h3 class="text-lg font-semibold text-white">{{ automation.name }}</h3>
              <span [class]="'px-3 py-1 rounded-full text-xs font-semibold ' + (automation.isActive ? 'bg-green-500 text-white' : 'bg-slate-600 text-slate-200')">
                {{ automation.isActive ? 'Active' : 'Inactive' }}
              </span>
            </div>

            <p class="text-slate-400 text-sm mb-4">{{ automation.description }}</p>

            <!-- Stats -->
            <div class="grid grid-cols-2 gap-4 mb-4">
              <div class="bg-slate-700 bg-opacity-50 rounded p-3">
                <p class="text-slate-400 text-xs">Success Rate</p>
                <p class="text-lg font-bold text-green-400">{{ automation.successRate.toFixed(1) }}%</p>
              </div>
              <div class="bg-slate-700 bg-opacity-50 rounded p-3">
                <p class="text-slate-400 text-xs">Triggers</p>
                <p class="text-lg font-bold text-blue-400">{{ automation.triggerCount }}</p>
              </div>
            </div>

            <!-- Keywords -->
            <div class="mb-4">
              <p class="text-xs text-slate-400 mb-2">Keywords:</p>
              <div class="flex flex-wrap gap-2">
                <span *ngFor="let keyword of automation.keywords" class="px-2 py-1 bg-blue-600 text-blue-100 text-xs rounded">
                  {{ keyword }}
                </span>
              </div>
            </div>

            <!-- Actions -->
            <div class="flex gap-2">
              <button class="flex-1 px-3 py-2 bg-blue-600 hover:bg-blue-700 text-white text-sm font-semibold rounded transition">
                Edit
              </button>
              <button class="flex-1 px-3 py-2 bg-red-600 hover:bg-red-700 text-white text-sm font-semibold rounded transition">
                Delete
              </button>
            </div>
          </div>
        </div>

        <ng-template #noAutomations>
          <div class="text-center py-12">
            <p class="text-slate-400 mb-4">You haven't created any automations yet</p>
            <a routerLink="/automations/create" class="px-6 py-2 bg-blue-600 hover:bg-blue-700 text-white font-semibold rounded-lg transition">
              Create Your First Automation
            </a>
          </div>
        </ng-template>
      </div>
    </div>
  `,
  styles: []
})
export class AutomationsComponent implements OnInit {
  automations: Automation[] = [];
  isLoading = false;

  constructor(private automationService: AutomationService) {}

  ngOnInit(): void {
    this.loadAutomations();
  }

  private loadAutomations(): void {
    this.isLoading = true;
    this.automationService.getAutomations().subscribe({
      next: (response) => {
        this.automations = response.data;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading automations:', error);
        this.isLoading = false;
      }
    });
  }
}
