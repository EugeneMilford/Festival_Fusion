// login.component.ts
import { Component } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { AuthService } from '../services/auth.service';
import { LoginRequest } from '../models/login-request.model';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterLink, CommonModule],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent {

  model: LoginRequest;
  errorMessage: string = '';

  constructor(
    private authService: AuthService,
    private router: Router
  ) {
    this.model = {
      email: '',
      password: ''
    };
  }

  onFormSubmit(): void {
    this.errorMessage = '';
  
    console.log('🔐 Logging in...');
    console.log('📧 Email:', this.model.email);
  
    this.authService.login(this.model)
      .subscribe({
        next: (response) => {
          console.log('✅ Login successful!', response);
          
          // Store token
          localStorage.setItem('auth-token', response.token);
          
          // Set user with data from response
          this.authService.setUser({
            email: response.email,
            firstName: response.firstName,
            lastName: response.lastName,
            roles: response.roles
          });
          
          // Redirect to home page
          this.router.navigateByUrl('/home');
        },
        error: (error) => {
          console.error('❌ Login failed:', error);
          
          if (error.error && error.error.errors) {
            const errors = error.error.errors;
            this.errorMessage = Object.values(errors).flat().join(' ');
          } else if (error.error && typeof error.error === 'string') {
            this.errorMessage = error.error;
          } else {
            this.errorMessage = 'Invalid email or password. Please try again.';
          }
        }
      });
  }
}

