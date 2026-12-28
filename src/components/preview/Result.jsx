import { OrbitControls } from "@react-three/drei";
import Item from "./Item";
import Box from "./Box";
import { usePackingStore } from "../../stores/packingStore";

function Result() {
  const packingResult = usePackingStore((state) => state.packingResult);
  console.log("Packing result:", packingResult);

  const boxDimensions = packingResult.boxDimensions;
  const items = packingResult.packedItems.map((packedItem) => ({
    dimensions: {
      w: packedItem.size.w,
      h: packedItem.size.h,
      d: packedItem.size.d,
    },
    position: [
      packedItem.positionStart.x + packedItem.size.w / 2 - boxDimensions.w / 2,
      packedItem.positionStart.y + packedItem.size.h / 2 - boxDimensions.h / 2,
      packedItem.positionStart.z + packedItem.size.d / 2 - boxDimensions.d / 2,
    ],
    id: packedItem.itemId,
  }));

  return (
    <>
      <Box dimensions={boxDimensions} />
      {items.map((item, index) => (
        <Item
          key={index}
          dimensions={item.dimensions}
          position={item.position}
          id={item.id}
        />
      ))}

      <OrbitControls />
    </>
  );
}

export default Result;
