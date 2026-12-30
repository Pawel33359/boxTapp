import { usePackingStore } from "../../stores/packingStore";
import Input from "../Input";

function PackingBox() {
  const { width, height, depth } = usePackingStore((state) => state.box);
  const changeBox = usePackingStore((state) => state.changeBox);

  const inputProperties = (dimension, value) => ({
    min: "0",
    type: "number",
    id: `box-${dimension}`,
    value: value,
    onChange: (e) => {
      changeBox({ dimension, value: e.target.value });
    },
  });

  return (
    <div className="packing_box">
      <h2>Box Params</h2>
      <div className="packing_box__inputs">
        <Input {...inputProperties("width", width)}>Box's width</Input>
        <Input {...inputProperties("height", height)}>Box's height</Input>
        <Input {...inputProperties("depth", depth)}>Box's depth</Input>
      </div>
    </div>
  );
}

export default PackingBox;
