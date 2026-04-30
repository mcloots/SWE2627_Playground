import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { User } from '../../../core/models/user.model';
import { UsersApiService } from '../../../core/services/users-api.service';
import { Card } from '../../../shared/ui/card';
import { PageTitle } from '../../../shared/ui/page-title';
import { CreateUserFromIdentityRequest } from '../../../core/models/create-user-from-identity-request.model';

type SaveState = 'idle' | 'saving' | 'saved' | 'error';

@Component({
  selector: 'app-create-user-from-identity',
  imports: [FormsModule, PageTitle, Card],
  templateUrl: './create-user-from-identity.html',
})
export class CreateUserFromIdentity {
  private readonly usersApi = inject(UsersApiService);

  readonly externalUserId = signal('external-user-123');
  readonly email = signal('student@itf.be');
  readonly userName = signal('student01');

  readonly state = signal<SaveState>('idle');
  readonly user = signal<User | null>(null);
  readonly error = signal<string | null>(null);

  readonly isSaving = computed(() => this.state() === 'saving');

  createUser(): void {
    this.state.set('saving');
    this.error.set(null);

    const request: CreateUserFromIdentityRequest = {
      externalUserId: this.externalUserId(),
      email: this.email(),
      userName: this.userName(),
    };

    this.usersApi.createFromIdentity(request).subscribe({
      next: (user) => {
        this.user.set(user);
        this.state.set('saved');
      },
      error: () => {
        this.user.set(null);
        this.error.set('Could not create user from identity.');
        this.state.set('error');
      },
    });
  }
}
