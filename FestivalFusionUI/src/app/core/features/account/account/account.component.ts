import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { Account } from '../models/account.model';
import { UpdateAccountRequest } from '../models/update-account-request.model';
import { ChangePasswordRequest } from '../models/change-password-request.model';
import { AccountService } from '../services/account.service';

@Component({
  selector: 'app-account',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './account.component.html',
  styleUrl: './account.component.css'
})
export class AccountComponent implements OnInit {
  account?: Account;
  updateModel: UpdateAccountRequest = {
    firstName: '',
    lastName: '',
    address: '',
    phoneNumber: ''
  };
  
  passwordModel: ChangePasswordRequest = {
    currentPassword: '',
    newPassword: '',
    confirmPassword: ''
  };

  isEditMode = false;
  isChangingPassword = false;
  successMessage = '';
  errorMessage = '';
  passwordSuccessMessage = '';
  passwordErrorMessage = '';

  constructor(
    private accountService: AccountService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.loadAccountDetails();
  }

  loadAccountDetails(): void {
    this.accountService.getAccountDetails().subscribe({
      next: (response) => {
        this.account = response;
        this.updateModel = {
          firstName: response.firstName,
          lastName: response.lastName,
          address: response.address,
          phoneNumber: response.phoneNumber
        };
      },
      error: (error) => {
        console.error('Error loading account details:', error);
        this.errorMessage = 'Failed to load account details. Please try again.';
      }
    });
  }

  toggleEditMode(): void {
    this.isEditMode = !this.isEditMode;
    if (!this.isEditMode && this.account) {
      this.updateModel = {
        firstName: this.account.firstName,
        lastName: this.account.lastName,
        address: this.account.address,
        phoneNumber: this.account.phoneNumber
      };
    }
    this.successMessage = '';
    this.errorMessage = '';
  }

  onUpdateAccount(): void {
    this.successMessage = '';
    this.errorMessage = '';

    this.accountService.updateAccount(this.updateModel).subscribe({
      next: (response) => {
        this.account = response;
        this.isEditMode = false;
        this.successMessage = 'Account updated successfully!';
        setTimeout(() => this.successMessage = '', 5000);
      },
      error: (error) => {
        console.error('Error updating account:', error);
        this.errorMessage = error.error?.message || 'Failed to update account. Please try again.';
      }
    });
  }

  togglePasswordChange(): void {
    this.isChangingPassword = !this.isChangingPassword;
    if (!this.isChangingPassword) {
      this.passwordModel = {
        currentPassword: '',
        newPassword: '',
        confirmPassword: ''
      };
    }
    this.passwordSuccessMessage = '';
    this.passwordErrorMessage = '';
  }

  onChangePassword(): void {
    this.passwordSuccessMessage = '';
    this.passwordErrorMessage = '';

    if (this.passwordModel.newPassword !== this.passwordModel.confirmPassword) {
      this.passwordErrorMessage = 'New password and confirm password do not match.';
      return;
    }

    if (this.passwordModel.newPassword.length < 6) {
      this.passwordErrorMessage = 'Password must be at least 6 characters long.';
      return;
    }

    this.accountService.changePassword(this.passwordModel).subscribe({
      next: () => {
        this.passwordSuccessMessage = 'Password changed successfully!';
        this.passwordModel = {
          currentPassword: '',
          newPassword: '',
          confirmPassword: ''
        };
        setTimeout(() => {
          this.passwordSuccessMessage = '';
          this.isChangingPassword = false;
        }, 3000);
      },
      error: (error) => {
        console.error('Error changing password:', error);
        this.passwordErrorMessage = error.error?.message || 'Failed to change password. Please check your current password and try again.';
      }
    });
  }

  onDeleteAccount(): void {
    if (confirm('Are you sure you want to delete your account? This action cannot be undone.')) {
      this.accountService.deleteAccount().subscribe({
        next: () => {
          alert('Account deleted successfully.');
          localStorage.removeItem('user');
          this.router.navigateByUrl('/welcome');
        },
        error: (error) => {
          console.error('Error deleting account:', error);
          this.errorMessage = 'Failed to delete account. Please try again.';
        }
      });
    }
  }
}