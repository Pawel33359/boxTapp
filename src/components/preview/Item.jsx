import { Edges } from "@react-three/drei";

function Item({ dimensions, position, id }) {
  const { w, h, d } = dimensions;
  const color = "red";

  console.log(
    `Rendering item ${id} at position`,
    position,
    "with dimensions",
    dimensions
  );

  return (
    <mesh position={position}>
      <boxGeometry args={[w, h, d]} />
      <meshBasicMaterial color={color} transparent opacity={0.5} />
      <Edges color="black" transparent opacity={1} />
    </mesh>
  );
}

export default Item;
