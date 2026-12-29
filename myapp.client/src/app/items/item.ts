export interface Item {
  id: number;
  code: string;
  name: string;
  unit: string;
  rate: number;
  gstPercent: number;
  isActive: boolean;
}

export type SaveItem = Omit<Item, 'id'>;
