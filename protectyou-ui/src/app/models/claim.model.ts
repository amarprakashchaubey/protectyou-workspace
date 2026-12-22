export interface Claim {
  id: number;
  claimNumber: string;
  customerName: string;
  customerEmail: string;
  policyNumber: string;
  claimType: string;
  description: string;
  incidentDate: string;
  createdAt: string;
  status: string;
  statusHistory?: ClaimStatusHistory[];
  messages?: ClaimMessage[];
  documents?: ClaimDocument[];
}

export interface ClaimStatusHistory {
  id: number;
  oldStatus: string;
  newStatus: string;
  changedAt: string;
}

export interface ClaimMessage {
  id: number;
  claimId: number;
  sender: string;
  message: string;
  createdAt: string;
}

export interface ClaimDocument {
  id: number;
  claimId: number;
  fileName: string;
  filePath: string;
  uploadedAt: string;
}