// src/app/core/components/navbar/navbar.component.ts
import { Component, OnInit } from '@angular/core';
import { Router, RouterLink, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../features/auth/services/auth.service';
import { User } from '../../features/auth/models/user.model';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [RouterLink, RouterModule, CommonModule],
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.css'
})
export class NavbarComponent implements OnInit {
  user?: User;

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    // Load user from localStorage on init
    this.user = this.authService.getUser();
    
    // Subscribe to user changes
    this.authService.user().subscribe({
      next: (user) => {
        this.user = user;
      }
    });
  }

  onLogout(): void {
    this.authService.logout();
    this.router.navigateByUrl('/welcome');  // Redirect to welcome instead of login
  }
}
