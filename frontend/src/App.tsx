import { Routes, Route } from 'react-router'
import Navbar from './components/Navbar'

import Home from './pages/Home'
import ImageEditor from './pages/ImageEditor'
import FileConverter from './pages/FileConverter'
import PdfTools from './pages/PdfTools'

function App() {
  return (
    <>
      <Navbar />
      <main>
        <Routes>
          <Route path="/" element={<Home />} />
          <Route path="/images" element={<ImageEditor />} />
          <Route path="/converter" element={<FileConverter />} />
          <Route path="/pdfs" element={<PdfTools />} />
        </Routes>
      </main>
    </>
  )
}

export default App
