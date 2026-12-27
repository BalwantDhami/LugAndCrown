import { AfterViewInit, Component, ElementRef, OnDestroy, ViewChild, inject } from '@angular/core';
import { AuthService } from '../../core/auth/auth.service';

interface GoogleAccounts {
  accounts: {
    id: {
      initialize: (cfg: { client_id: string; callback: (resp: { credential: string }) => void }) => void;
      renderButton: (el: HTMLElement, opts: { theme: string; size: string }) => void;
    };
  };
}

@Component({
  selector: 'app-login',
  standalone: true,
  template: `
    <div #googleBtn></div>
    @if (errorMessage) {
      <p role="alert">{{ errorMessage }}</p>
    }
  `
})
export class LoginComponent implements AfterViewInit, OnDestroy {
  @ViewChild('googleBtn', { static: true }) googleBtn!: ElementRef<HTMLElement>;
  private readonly auth = inject(AuthService);
  private googleCheck?: ReturnType<typeof setInterval>;
  protected errorMessage = '';

  ngAfterViewInit(): void {
    this.waitForGoogle();
  }

  ngOnDestroy(): void {
    if (this.googleCheck) {
      clearInterval(this.googleCheck);
    }
  }

  private waitForGoogle(): void {
    const google = (window as Window & { google?: GoogleAccounts }).google;
    if (google) {
      this.initializeGoogle(google);
      return;
    }

    let attempts = 0;
    this.googleCheck = setInterval(() => {
      attempts++;
      const loadedGoogle = (window as Window & { google?: GoogleAccounts }).google;
      if (loadedGoogle) {
        clearInterval(this.googleCheck);
        this.googleCheck = undefined;
        this.initializeGoogle(loadedGoogle);
      } else if (attempts >= 100) {
        clearInterval(this.googleCheck);
        this.googleCheck = undefined;
        this.errorMessage = 'Google sign-in could not be loaded. Check your internet connection and try again.';
      }
    }, 100);
  }

  private initializeGoogle(google: GoogleAccounts): void {
    google.accounts.id.initialize({
      client_id: '1070756120862-kps8686o8v78r5rvqbquecv0t64vp37m.apps.googleusercontent.com',
      callback: ({ credential }) => {
        this.auth.loginWithGoogle(credential).subscribe();
      }
    });

    google.accounts.id.renderButton(this.googleBtn.nativeElement, {
      theme: 'outline',
      size: 'large'
    });
  }
}