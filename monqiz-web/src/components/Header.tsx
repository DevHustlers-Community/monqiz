import { useEffect, useRef, useState } from 'react';
import { Link, NavLink, useLocation } from 'react-router-dom';

interface NavItem {
  readonly to: string;
  readonly label: string;
  readonly end?: boolean;
}

const navItems: readonly NavItem[] = [
  { to: '/', label: 'الرئيسية', end: true },
  { to: '/about', label: 'عن منقذ' },
  { to: '/contact', label: 'تواصل معنا' },
];

const NAV_ID = 'primary-navigation';

export function Header() {
  const [isMenuOpen, setIsMenuOpen] = useState(false);
  const toggleButtonRef = useRef<HTMLButtonElement>(null);
  const { pathname } = useLocation();

  const closeMenu = () => setIsMenuOpen(false);

  // Close the mobile menu whenever the route changes.
  useEffect(() => {
    setIsMenuOpen(false);
  }, [pathname]);

  // Close on Escape and return focus to the toggle button.
  useEffect(() => {
    if (!isMenuOpen) {
      return;
    }

    const handleKeyDown = (event: KeyboardEvent) => {
      if (event.key === 'Escape') {
        setIsMenuOpen(false);
        toggleButtonRef.current?.focus();
      }
    };

    document.addEventListener('keydown', handleKeyDown);
    return () => {
      document.removeEventListener('keydown', handleKeyDown);
    };
  }, [isMenuOpen]);

  return (
    <header className="app-header">
      <div className="container header-inner">
        <Link
          to="/"
          className="brand"
          aria-label="منقذ (Monqiz) — الصفحة الرئيسية"
          onClick={closeMenu}
        >
          <span className="brand-mark" aria-hidden="true">
            <svg
              width="18"
              height="18"
              viewBox="0 0 24 24"
              fill="currentColor"
              focusable="false"
            >
              <path d="M12 2.69C12 2.69 5.5 10.22 5.5 14.5C5.5 18.09 8.41 21 12 21C15.59 21 18.5 18.09 18.5 14.5C18.5 10.22 12 2.69 12 2.69Z" />
            </svg>
          </span>
          <span className="brand-text">
            <span>منقذ</span>{' '}
            <span className="brand-latin" dir="ltr">
              Monqiz
            </span>
          </span>
        </Link>

        <button
          ref={toggleButtonRef}
          type="button"
          className="menu-toggle"
          aria-expanded={isMenuOpen}
          aria-controls={NAV_ID}
          aria-label={isMenuOpen ? 'إغلاق القائمة' : 'فتح القائمة'}
          onClick={() => setIsMenuOpen((prev) => !prev)}
        >
          {isMenuOpen ? (
            <svg
              width="22"
              height="22"
              viewBox="0 0 24 24"
              fill="none"
              stroke="currentColor"
              strokeWidth="2"
              strokeLinecap="round"
              strokeLinejoin="round"
              aria-hidden="true"
            >
              <line x1="18" y1="6" x2="6" y2="18" />
              <line x1="6" y1="6" x2="18" y2="18" />
            </svg>
          ) : (
            <svg
              width="22"
              height="22"
              viewBox="0 0 24 24"
              fill="none"
              stroke="currentColor"
              strokeWidth="2"
              strokeLinecap="round"
              strokeLinejoin="round"
              aria-hidden="true"
            >
              <line x1="3" y1="6" x2="21" y2="6" />
              <line x1="3" y1="12" x2="21" y2="12" />
              <line x1="3" y1="18" x2="21" y2="18" />
            </svg>
          )}
        </button>

        <nav
          id={NAV_ID}
          className={isMenuOpen ? 'nav nav--open' : 'nav'}
          aria-label="التنقل الرئيسي"
        >
          {navItems.map((item) => (
            <NavLink
              key={item.to}
              to={item.to}
              end={item.end}
              onClick={closeMenu}
              className={({ isActive }) =>
                isActive ? 'nav-link active' : 'nav-link'
              }
            >
              {item.label}
            </NavLink>
          ))}
        </nav>
      </div>
    </header>
  );
}
