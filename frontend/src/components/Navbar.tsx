import { NavLink } from 'react-router'
import './Navbar.css'

function Navbar() {
  return (
    <header>
      <nav className="nav-bar">
        <span className="app-name">ToBeDetermined</span>

        <ul className="nav-list">
          <li><NavLink to="/" end>Home</NavLink></li>
          <li><NavLink to="/images">Edit Image</NavLink></li>
          <li><NavLink to="/converter">Convert File</NavLink></li>
          <li><NavLink to="/pdfs">PDF Tools</NavLink></li>
        </ul>
      </nav>
    </header>
  )
}

export default Navbar