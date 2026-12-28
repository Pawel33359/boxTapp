import { Edges } from "@react-three/drei";

function Box({ dimensions }) {
  const { w, h, d } = dimensions;

  return (
    <mesh position={[0, 0, 0]}>
      <boxGeometry args={[w, h, d]} />
      <meshStandardMaterial
        transparent
        opacity={0}
        depthWrite={false}
      />
      <Edges color="black" />
    </mesh>
  );
}

export default Box;
