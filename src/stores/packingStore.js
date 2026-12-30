import { create } from "zustand";

const DEFAULT_DIMENSIONS = { width: 1, height: 1, depth: 1 };
const DEFAULT_ITEM_COLOR = "#ff0000";

export const usePackingStore = create((set) => ({
  box: { ...DEFAULT_DIMENSIONS },
  items: [
    {
      ...DEFAULT_DIMENSIONS,
      itemName: "Item 1",
      itemColor: DEFAULT_ITEM_COLOR,
    },
  ],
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
        {
          ...DEFAULT_DIMENSIONS,
          itemName: `Item ${state.items.length + 1}`,
          itemColor: DEFAULT_ITEM_COLOR,
        },
      ],
    })),

  removeItem: (index) =>
    set((state) => ({
      items: state.items.filter((_, id) => id !== index),
    })),
}));
