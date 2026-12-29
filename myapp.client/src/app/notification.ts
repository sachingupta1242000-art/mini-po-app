import { TextKey } from './i18n/texts';
import { OrderStatus } from './purchase-orders/purchase-order';

export type NotificationEvent = 'Created' | 'Submitted' | 'Approved' | 'Rejected';

export interface AppNotification {
  id: number;
  event: NotificationEvent;
  message: string | null; // null = default message
  reason: string | null;
  actorName: string;
  createdAt: string;
  isRead: boolean;
  order: {
    id: number;
    code: string;
    date: string;
    supplierName: string;
    total: number;
    itemCount: number;
    status: OrderStatus;
    createdBy: string;
    createdAt: string;
    decisions: { name: string; status: 'Approved' | 'Rejected'; decidedAt: string }[];
  };
}

// Har event ka naam (Settings mein) aur default message
export const events: { id: NotificationEvent; title: TextKey; message: TextKey }[] = [
  { id: 'Created', title: 'eventCreated', message: 'messageCreated' },
  { id: 'Submitted', title: 'eventSubmitted', message: 'messageSubmitted' },
  { id: 'Approved', title: 'eventApproved', message: 'messageApproved' },
  { id: 'Rejected', title: 'eventRejected', message: 'messageRejected' },
];

// Template mein {poNumber} jaise shabd. Server ki MessageTemplate.cs mein bhi yahi list hai.
export const placeholders: { name: string; text: TextKey; sample: string }[] = [
  { name: 'poNumber', text: 'orderNumber', sample: 'PO-0001' },
  { name: 'user', text: 'doneBy', sample: 'Rohit' },
  { name: 'createdBy', text: 'createdBy', sample: 'Amit' },
  { name: 'supplier', text: 'supplier', sample: 'Tata Steel' },
  { name: 'total', text: 'total', sample: '₹1,18,000.00' },
  { name: 'date', text: 'date', sample: '29/12/2026' },
  { name: 'reason', text: 'rejectHint', sample: 'Rate is too high' }, // sirf Rejected mein
];

const pattern = /\{([^{}]*)\}/g;

export function fillTemplate(text: string, values: Record<string, string>) {
  return text.replace(pattern, (whole, name: string) => values[name] ?? whole);
}

export function isValidTemplate(event: NotificationEvent, text: string) {
  return [...text.matchAll(pattern)].every(
    ([, name]) => placeholders.some((p) => p.name === name) && (name !== 'reason' || event === 'Rejected')
  );
}
