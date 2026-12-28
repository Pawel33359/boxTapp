import { Canvas /*, useFrame*/ } from "@react-three/fiber";
import Result from "./Result";
import Idle from "./Idle";
import { usePackingStore } from "../../stores/packingStore";

function Scene() {
  const packingResult = usePackingStore((state) => !!state.packingResult);

  return (
    <div className="scene-container" style={{ width: "100%", height: "400px" }}>
      <Canvas>
        {packingResult ? <Result /> : <Idle />}

        <ambientLight intensity={0.5} />
      </Canvas>
    </div>
  );
}

export default Scene;
