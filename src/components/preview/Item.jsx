import { Edges } from "@react-three/drei";

function Item({ dimensions, position, color, name }) {
  const { w, h, d } = dimensions;
  console.log(name);

  return (
    <mesh position={position}>
      <boxGeometry args={[w, h, d]} />
      <meshBasicMaterial color={color} transparent opacity={0.5} />
      <Edges color="black" transparent opacity={1} />
    </mesh>
  );
}

export default Item;
