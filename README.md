# boxTup

A web application for visualizing 3D bin packing algorithms. It uses a C# algorithm compiled to WebAssembly to calculate item placement and React with Three.js to render the results in an interactive 3D scene.

## Tech Stack
- React + Vite + Javascript
- Zustand for state management
- Three.js / React Three Fiber for 3D visualization
- C# / WebAssembly for packing calculations

## Packing engine

The React app calls the C# engine through a .NET browser-WASM bridge. `npm run dev`
and `npm run build` publish the runtime into `public/dotnet` automatically; this
requires the .NET 11 SDK and its `wasm-tools` workload.

The JavaScript bridge exports `pack(input)`, accepting:

```js
{
  box: { x: 15, y: 5, z: 15 },
  items: [{ x: 5, y: 5, z: 4, id: "item-1" }]
}
```

It resolves to `{ success, elapsedMs, path }`. Each path step contains the packed
item and its oriented dimensions and position, the added corners, and the removed
corner. The React app runs packing in a Web Worker and stores the full result in
the packing store's `packingResult`.