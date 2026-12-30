import Header from "./components/Header";
import Footer from "./components/Footer";
import PackingControls from "./components/packing/PackingControls";
import Preview from "./components/preview/Preview";

function App() {
  return (
    <div class="container">
      <Header />
      <main>
        <PackingControls />
        <Preview />
      </main>
      <Footer />
    </div>
  );
}

export default App;
