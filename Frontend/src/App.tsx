// Minimal app shell — PoC scaffolding.
import { BrowserRouter, Routes, Route, Link } from 'react-router-dom';
import { CarsPage } from './pages/CarsPage';
import { CategoriesPage } from './pages/CategoriesPage';

export default function App() {
  return (
    <BrowserRouter>
      <div style={{ fontFamily: 'system-ui, sans-serif', padding: 20 }}>
        <nav style={{ marginBottom: 20, borderBottom: '1px solid #ddd', paddingBottom: 10 }}>
          <Link to="/" style={{ marginRight: 16 }}>Home</Link>
          <Link to="/cars" style={{ marginRight: 16 }}>Cars</Link>
          <Link to="/categories">Categories</Link>
        </nav>
        <Routes>
          <Route path="/" element={<div><h1>Fusion React PoC</h1><p>Schema-driven UI from generated artifacts.</p></div>} />
          <Route path="/cars" element={<CarsPage />} />
          <Route path="/categories" element={<CategoriesPage />} />
        </Routes>
      </div>
    </BrowserRouter>
  );
}
