import { usePackingStore } from "../../stores/packingStore";
import { pack } from "../../services/packingEngine";
import Button from "../Button";

function PackingButtons() {
  const box = usePackingStore((state) => state.box);
  const items = usePackingStore((state) => state.items);
  const isPacking = usePackingStore((state) => state.isPacking);
  const setPackingStarted = usePackingStore((state) => state.setPackingStarted);
  const setPackingResult = usePackingStore((state) => state.setPackingResult);
  const setPackingError = usePackingStore((state) => state.setPackingError);

  const startPacking = async () => {
    setPackingStarted();

    try {
      const result = await pack({
        box: { x: Number(box.x), y: Number(box.y), z: Number(box.z) },
        items: items.map((item, index) => ({
          x: Number(item.x),
          y: Number(item.y),
          z: Number(item.z),
          id: index.toString(),
        })),
      });

      if (!result.success) {
        setPackingError("No packing solution found");
        return;
      }

      setPackingResult(result);
    } catch (error) {
      setPackingError(error instanceof Error ? error.message : String(error));
    }
  };

  return (
    <div>
      <Button onClick={startPacking} disabled={isPacking}>
        {isPacking ? "Packing..." : "Start Packing"}
      </Button>
    </div>
  );
}

export default PackingButtons;
