import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { ClaimService } from '../../services/claim.service';
import { Claim } from '../../models/claim.model';
import { Router } from '@angular/router';

@Component({
  selector: 'app-claims-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './claims-dashboard.component.html',
  styleUrl: './claims-dashboard.component.css'
})
export class ClaimsDashboardComponent implements OnInit {

  claims: Claim[] = [];

  searchText = '';
  selectedStatus = '';
  selectedType = '';

  isLoading = false;
  errorMessage = '';

  constructor(
    private claimService: ClaimService,
    private router: Router) {}

  ngOnInit(): void {
    this.loadClaims();
  }

  loadClaims(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.claimService.getClaims().subscribe({
      next: (response) => {
        this.claims = response;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading claims:', error);
        this.errorMessage = 'Unable to load claims. Please check the API.';
        this.isLoading = false;
      }
    });
  }

  get filteredClaims(): Claim[] {
    return this.claims.filter(claim => {
      const search = this.searchText.toLowerCase().trim();

      const matchesSearch =
        !search ||
        claim.claimNumber.toLowerCase().includes(search) ||
        claim.customerName.toLowerCase().includes(search) ||
        claim.policyNumber.toLowerCase().includes(search);

      const matchesStatus =
        !this.selectedStatus ||
        claim.status.toLowerCase() === this.selectedStatus.toLowerCase();

      const matchesType =
        !this.selectedType ||
        claim.claimType.toLowerCase() === this.selectedType.toLowerCase();

      return matchesSearch && matchesStatus && matchesType;
    });
  }

  get totalClaims(): number {
    return this.claims.length;
  }

  get submittedClaims(): number {
    return this.countByStatus('Submitted');
  }

  get underReviewClaims(): number {
    return this.countByStatus('UnderReview');
  }

  get approvedClaims(): number {
    return this.countByStatus('Approved');
  }

  get rejectedClaims(): number {
    return this.countByStatus('Rejected');
  }

  private countByStatus(status: string): number {
    return this.claims.filter(
      claim => claim.status.toLowerCase() === status.toLowerCase()
    ).length;
  }

viewClaim(claim: Claim): void {
  this.router.navigate(['/claims', claim.id]);
}

  getStatusClass(status: string): string {
    return status.toLowerCase().replace(/\s+/g, '-');
  }
}