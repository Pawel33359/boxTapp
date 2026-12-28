let worker;
let nextRequestId = 0;
const pendingRequests = new Map();

function rejectPendingRequests(error) {
  for (const { reject } of pendingRequests.values()) {
    reject(error);
  }
  pendingRequests.clear();
}

function getWorker() {
  if (worker) return worker;

  worker = new Worker(
    new URL("../workers/packing.worker.js", import.meta.url),
    {
      type: "module",
    }
  );

  worker.addEventListener("message", ({ data }) => {
    const request = pendingRequests.get(data.id);
    if (!request) return;

    pendingRequests.delete(data.id);

    if (data.error) request.reject(new Error(data.error));
    else request.resolve(data.result);
  });

  worker.addEventListener("error", (event) => {
    rejectPendingRequests(
      new Error(event.message || "The packing worker failed.")
    );
    worker.terminate();
    worker = undefined;
  });

  return worker;
}

export function pack(input) {
  return new Promise((resolve, reject) => {
    const id = nextRequestId++;
    pendingRequests.set(id, { resolve, reject });
    getWorker().postMessage({ id, input });
  });
}
