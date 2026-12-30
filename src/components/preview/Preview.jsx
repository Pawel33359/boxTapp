import { usePackingStore } from "../../stores/packingStore";
import Scene from "./Scene";

function Preview() {
  const isPacking = usePackingStore((state) => state.isPacking);
  const packingError = usePackingStore((state) => state.packingError);
  const packingResult = usePackingStore((state) => state.packingResult);

  console.log("Preview render", { isPacking, packingError, packingResult });

  return (
    <section aria-live="polite">
      <h2>Packing result</h2>
      {isPacking && <p>Calculating packing result...</p>}
      {packingError && <p role="alert">{packingError}</p>}
      {packingResult && (
        <>
          <p>
            {packingResult.success
              ? `Packed ${packingResult.packedItems.length} ${
                  packingResult.packedItems.length === 1 ? "item" : "items"
                }`
              : "No packing solution found"}
            {` in ${packingResult.elapsedMs.toFixed(2)} ms`}
          </p>
          {packingResult.success && (
            <ol>
              {packingResult.packedItems.map((item) => (
                <li key={item.itemId}>
                  {item.itemId} at ({item.positionStart.x},{" "}
                  {item.positionStart.y}, {item.positionStart.z}) - size (
                  {item.size.w}, {item.size.h}, {item.size.d})
                </li>
              ))}
            </ol>
          )}
        </>
      )}

      {/* TEST */}
      <Scene />
    </section>
  );
}

export default Preview;
