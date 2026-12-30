import { usePackingStore } from "../../stores/packingStore";
import Button from "../Button";
import Input from "../Input";

function PackingItem({ index, length }) {
  const { width, height, depth, itemName, itemColor } = usePackingStore(
    (state) => state.items[index]
  );
  const removeItem = usePackingStore((state) => state.removeItem);
  const changeItem = usePackingStore((state) => state.changeItem);

  const dimensionInputProperties = (dimension, value) => ({
    min: "0",
    type: "number",
    id: `item-${index + 1}-${dimension}`,
    value: value,
    onChange: (e) => {
      changeItem({ index, key: dimension, value: e.target.value });
    },
  });

  return (
    <li className="packing_items__single">
      <div className="packing_items__single_data">
        <div className="packing_items__single_name">
          <h3>Item {index + 1}: </h3>
          <Input
            type="text"
            placeholder="Item's Name"
            value={itemName}
            onChange={(e) =>
              changeItem({ index, key: "itemName", value: e.target.value })
            }
          >
            Item's Name
          </Input>
        </div>
        <div className="packing_items__single_inputs">
          <Input {...dimensionInputProperties("width", width)}>Item's width</Input>
          <Input {...dimensionInputProperties("height", height)}>Item's height</Input>
          <Input {...dimensionInputProperties("depth", depth)}>Item's depth</Input>
        </div>
        <div className="packing_items__single_additional">
          <input
            type="color"
            value={itemColor}
            onChange={(e) =>
              changeItem({ index, key: "itemColor", value: e.target.value })
            }
          />
        </div>
      </div>
      <Button
        classes="packing_items__single_remove_btn"
        data-btn-type="danger"
        onClick={() => removeItem(index)}
        disabled={length === 1}
      >
        X
      </Button>
    </li>
  );
}

export default PackingItem;
