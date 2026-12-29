export interface Supplier {
  id: number;
  name: string;
  contactPerson: string | null;
  phone: string;
  email: string | null;
  gstNumber: string | null;
  city: string | null;
  isActive: boolean;
  ownerName: string | null;
  canEdit: boolean;
}

// id, ownerName aur canEdit server khud tay karta hai
export type SaveSupplier = Omit<Supplier, 'id' | 'ownerName' | 'canEdit'>;
