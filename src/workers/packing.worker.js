let packPromise;

self.addEventListener("message", async ({ data }) => {
  const { id, input } = data;
  console.log("Worker received packing request:", input, id);

  try {
    if (!packPromise) {
      const runtimeUrl = new URL(
        "dotnet/wwwroot/main.js",
        new URL(import.meta.env.BASE_URL, self.location.origin)
      );
      packPromise = import(/* @vite-ignore */ runtimeUrl.href).then(
        ({ pack }) => pack
      );
    }

    const pack = await packPromise;
    const { path, ...resultSummary } = await pack(input);
    const result = {
      ...resultSummary,
      boxDimensions: {
        w: input.box.x,
        h: input.box.y,
        d: input.box.z,
      },
      packedItems: path.map((step) => step.packedItem),
    };

    self.postMessage({ id, result });
  } catch (error) {
    self.postMessage({
      id,
      error: error instanceof Error ? error.message : String(error),
    });
  }
});
