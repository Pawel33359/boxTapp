import { OrbitControls } from "@react-three/drei";
import Item from "./Item";
import Box from "./Box";

function Idle() {
  const boxDimensions = { w: 3, h: 3, d: 3 };
  const items = [
    { dimensions: { w: 1, h: 1, d: 1 }, position: [0, 0, 0] },
    { dimensions: { w: 1, h: 2, d: 2 }, position: [1, 0, 0] },
  ];

  return (
    <>
      <Box dimensions={boxDimensions} />
      {items.map((item, index) => (
        <Item
          key={index}
          dimensions={item.dimensions}
          position={item.position}
        />
      ))}

      <OrbitControls />
    </>
  );
}

export default Idle;
