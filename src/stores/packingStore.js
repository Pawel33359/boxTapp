import { create } from "zustand";

const DEFAULT_DIMENSIONS = { x: 0, y: 0, z: 0 };

export const usePackingStore = create((set) => ({
  box: { ...DEFAULT_DIMENSIONS },
  items: [{ ...DEFAULT_DIMENSIONS, itemName: "Item 1" }],
  packingResult: null,
  packingError: null,
  isPacking: false,

  setPackingStarted: () =>
    set({ isPacking: true, packingResult: null, packingError: null }),
  setPackingResult: (packingResult) =>
    set({ isPacking: false, packingResult, packingError: null }),
  setPackingError: (packingError) =>
    set({ isPacking: false, packingResult: null, packingError }),

  changeBox: ({ dimension, value }) =>
    set((state) => ({
      box: {
        ...state.box,
        [dimension]: value,
      },
    })),

  changeItem: ({ index, key, value }) =>
    set((state) => ({
      items: state.items.map((item, id) => {
        if (id !== index) return item;
        else
          return {
            ...item,
            [key]: value,
          };
      }),
    })),

  addItem: () =>
    set((state) => ({
      items: [
        ...state.items,
        { ...DEFAULT_DIMENSIONS, itemName: `Item ${state.items.length + 1}` },
      ],
    })),

  removeItem: (index) =>
    set((state) => ({
      items: state.items.filter((_, id) => id !== index),
    })),
}));
