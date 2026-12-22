import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';

import { ClaimService } from '../../services/claim.service';
import { Claim } from '../../models/claim.model';

@Component({
  selector: 'app-claim-details',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './claim-details.component.html',
  styleUrl: './claim-details.component.css'
})
export class ClaimDetailsComponent implements OnInit {

  claim?: Claim;
  isLoading = false;
  errorMessage = '';

  selectedStatus = '';
  sender = 'Adjuster';
  message = '';

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private claimService: ClaimService
  ) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (!id || Number.isNaN(id)) {
      this.errorMessage = 'Invalid claim ID.';
      return;
    }

    this.loadClaim(id);
  }

  loadClaim(id: number): void {
    this.isLoading = true;

    this.claimService.getClaimById(id).subscribe({
      next: (response) => {
        this.claim = response;
        this.selectedStatus = response.status;
        this.isLoading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load claim details.';
        this.isLoading = false;
      }
    });
  }

  updateStatus(): void {
    if (!this.claim || !this.selectedStatus) return;

    this.claimService.updateClaimStatus(
      this.claim.id,
      this.selectedStatus
    ).subscribe({
      next: () => {
        alert('Claim status updated successfully.');
        this.loadClaim(this.claim!.id);
      },
      error: () => alert('Unable to update claim status.')
    });
  }

  addMessage(): void {
    if (!this.claim || !this.message.trim()) return;

    this.claimService.addMessage(
      this.claim.id,
      this.sender,
      this.message
    ).subscribe({
      next: () => {
        this.message = '';
        alert('Communication note added successfully.');
        this.loadClaim(this.claim!.id);
      },
      error: () => alert('Unable to add communication note.')
    });
  }

  uploadDocument(event: Event): void {
    if (!this.claim) return;

    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (!file) return;

    this.claimService.uploadDocument(this.claim.id, file)
      .subscribe({
        next: () => {
          alert('Document uploaded successfully.');
          input.value = '';
          this.loadClaim(this.claim!.id);
        },
        error: () => alert('Document upload failed.')
      });
  }

  goBack(): void {
    this.router.navigate(['/']);
  }
}