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
      const snapshot = {
        box: {
          width: Number(box.width),
          height: Number(box.height),
          depth: Number(box.depth),
        },
        items: items.map((item, index) => ({
          ...item,
          width: Number(item.width),
          height: Number(item.height),
          depth: Number(item.depth),
          id: index.toString(),
        })),
      };
      const engineInput = {
        box: {
          x: snapshot.box.width,
          y: snapshot.box.height,
          z: snapshot.box.depth,
        },
        items: snapshot.items.map(({ width, height, depth, id }) => ({
          id,
          x: width,
          y: height,
          z: depth,
        })),
      };

      console.log(snapshot, engineInput);

      const result = await pack(engineInput);

      if (!result.success) {
        setPackingError("No packing solution found");
        return;
      }

      result.packedItems = result.packedItems.map((packedItem) => {
        const originalItem = snapshot.items.find(
          (item) => item.id === packedItem.itemId
        );
        const itemMetadata = Object.fromEntries(
          Object.entries(originalItem).filter(
            ([key]) => !["depth", "height", "width", "id"].includes(key)
          )
        );

        return {
          ...packedItem,
          ...itemMetadata,
        };
      });

      console.log(result);
      setPackingResult(result);
    } catch (error) {
      console.error(error);
      setPackingError(error instanceof Error ? error.message : String(error));
    }
  };

  return (
    <div>
      <Button
        data-btn-type="success"
        onClick={startPacking}
        disabled={isPacking}
      >
        {isPacking ? "Packing..." : "Start Packing"}
      </Button>
      <Button disabled={true}>Export Results</Button>
      <Button disabled={true}>Import Results</Button>
    </div>
  );
}

export default PackingButtons;
