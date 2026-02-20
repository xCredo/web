import React from 'react';
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import ValeraList from './ValeraList';
import ValeraStats from './ValeraStats'; // Импортируем новый компонент

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<ValeraList />} />
        <Route path="/valera/:id" element={<ValeraStats />} />
      </Routes>
    </BrowserRouter>
  );
}

export default App;