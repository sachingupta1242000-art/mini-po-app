import { TextKey } from '../i18n/texts';

export type OrderStatus = 'Draft' | 'Submitted' | 'Approved' | 'Rejected';

export const statusTexts: Record<OrderStatus | 'Pending', TextKey> = {
  Draft: 'statusDraft',
  Submitted: 'statusSubmitted',
  Approved: 'statusApproved',
  Rejected: 'statusRejected',
  Pending: 'statusPending',
};

export interface OrderRow {
  id: number;
  number: number;
  date: string;
  supplierName: string;
  ownerName: string;
  total: number;
  status: OrderStatus;
  waitingFor: string | null;
}

export interface OrderLine {
  itemId: number;
  itemCode: string;
  itemName: string;
  unit: string;
  quantity: number;
  rate: number;
  gstPercent: number;
  amount: number;
  gstAmount: number;
}

export interface OrderApproval {
  step: number;
  approverName: string;
  status: 'Pending' | 'Approved' | 'Rejected';
  comment: string | null;
  decidedAt: string | null;
}

export interface Order {
  id: number;
  number: number;
  date: string;
  supplier: { id: number; name: string; phone: string; gstNumber: string | null; city: string | null };
  ownerName: string;
  notes: string | null;
  status: OrderStatus;
  subTotal: number;
  gstTotal: number;
  total: number;
  lines: OrderLine[];
  approvals: OrderApproval[];
  canEdit: boolean;
  canWithdraw: boolean;
  canDecide: boolean;
}

export interface ItemOption {
  id: number;
  code: string;
  name: string;
  unit: string;
  rate: number;
  gstPercent: number;
}

export interface OrderOptions {
  suppliers: { id: number; name: string }[];
  items: ItemOption[];
}

export interface SaveOrder {
  date: string;
  supplierId: number;
  notes: string | null;
  lines: { itemId: number; quantity: number; rate: number }[];
}

export interface SavedOrder {
  id: number;
  number: number;
}

// 7 -> PO-0007
export const orderName = (number: number) => 'PO-' + String(number).padStart(4, '0');
