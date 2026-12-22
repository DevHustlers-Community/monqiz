import { Link, NavLink } from 'react-router-dom';

export function Header() {
  return (
    <header className="app-header">
      <div className="container header-inner">
        <Link to="/" className="brand" aria-label="Monqiz Home">
          <span className="brand-mark" aria-hidden="true">
            M
          </span>
          <span>Monqiz</span>
        </Link>

        <nav className="nav" aria-label="Primary navigation">
          <NavLink
            to="/"
            end
            className={({ isActive }) =>
              isActive ? 'nav-link active' : 'nav-link'
            }
          >
            Home
          </NavLink>
        </nav>
      </div>
    </header>
  );
}
