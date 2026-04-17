import { useState } from 'react' 
import './App.css'
import Failure from './pages/Failure'
import Home from './pages/Home'
import Success from './pages/Success'
import { BrowserRouter, Routes, Route } from "react-router-dom";


function App() {

  return (
   <BrowserRouter>
      <Routes>
        <Route path="/" element={<Home />} />
        <Route path="/success" element={<Success />} />
        <Route path="/failure" element={<Failure />} />
      </Routes>

   </BrowserRouter>
  )
}

export default App
