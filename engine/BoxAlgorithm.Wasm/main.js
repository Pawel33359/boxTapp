import { dotnet } from "./_framework/dotnet.js";

let exportsPromise;

function getExports() {
  if (!exportsPromise) {
    exportsPromise = createRuntimeAndGetExports();
  }

  return exportsPromise;
}

async function createRuntimeAndGetExports() {
  const { getAssemblyExports, getConfig } = await dotnet.create();
  const config = getConfig();
  return await getAssemblyExports(config.mainAssemblyName);
}

export async function pack(input) {
  if (!input || typeof input !== "object" || !input.box || !Array.isArray(input.items)) {
    throw new TypeError("Packing input must contain a box object and an items array.");
  }

  const exports = await getExports();
  const startedAt = performance.now();
  const result = JSON.parse(exports.JSBridge.Pack(JSON.stringify(input)));
  result.elapsedMs = performance.now() - startedAt;
  return result;
}
