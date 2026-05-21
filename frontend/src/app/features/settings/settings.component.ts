import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-settings',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="min-h-screen bg-gradient-to-br from-slate-900 via-slate-800 to-slate-900 p-8">
      <div class="max-w-4xl mx-auto">
        <h1 class="text-4xl font-bold text-white mb-8">Settings</h1>

        <div class="space-y-6">
          <!-- Instagram Accounts -->
          <div class="bg-slate-800 bg-opacity-50 backdrop-blur border border-slate-700 rounded-xl p-6">
            <h2 class="text-lg font-semibold text-white mb-4">Connected Instagram Accounts</h2>
            <button class="px-6 py-2 bg-blue-600 hover:bg-blue-700 text-white font-semibold rounded-lg transition">
              Connect Instagram Account
            </button>
          </div>

          <!-- Preferences -->
          <div class="bg-slate-800 bg-opacity-50 backdrop-blur border border-slate-700 rounded-xl p-6">
            <h2 class="text-lg font-semibold text-white mb-4">Preferences</h2>
            <p class="text-slate-400">Your preferences settings will appear here...</p>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: []
})
export class SettingsComponent {}
