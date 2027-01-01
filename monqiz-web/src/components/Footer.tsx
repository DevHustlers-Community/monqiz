import { Link } from 'react-router-dom';

interface FooterLink {
  readonly to: string;
  readonly label: string;
}

const platformLinks: readonly FooterLink[] = [
  { to: '/', label: 'الرئيسية' },
  { to: '/about', label: 'عن منقذ' },
  { to: '/contact', label: 'تواصل معنا' },
];

const legalLinks: readonly FooterLink[] = [
  { to: '/privacy', label: 'سياسة الخصوصية' },
  { to: '/terms', label: 'الشروط والأحكام' },
];

export function Footer() {
  const year = new Date().getFullYear();

  return (
    <footer className="app-footer">
      <div className="container">
        <div className="footer-grid">
          <div className="footer-brand">
            <Link to="/" className="brand footer-brand-link">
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
            <p className="footer-note">
              منصة للتبرع بالدم تربط المتبرعين بالمستشفيات التي تحتاج إلى الدم —
              مشروع مفتوح المصدر. التطبيق غير منشور بعد.
            </p>
          </div>

          <nav className="footer-nav" aria-label="روابط التذييل">
            <div className="footer-group">
              <h2 className="footer-heading">المنصة</h2>
              <ul className="footer-links">
                {platformLinks.map((link) => (
                  <li key={link.to}>
                    <Link to={link.to} className="footer-link">
                      {link.label}
                    </Link>
                  </li>
                ))}
              </ul>
            </div>

            <div className="footer-group">
              <h2 className="footer-heading">تنظيمي</h2>
              <ul className="footer-links">
                {legalLinks.map((link) => (
                  <li key={link.to}>
                    <Link to={link.to} className="footer-link">
                      {link.label}
                    </Link>
                  </li>
                ))}
              </ul>
            </div>
          </nav>
        </div>

        <div className="footer-bottom">
          <p className="footer-copyright">
            &copy; {year} منقذ (<span dir="ltr">Monqiz</span>)
          </p>
          <p className="footer-meta">صفحة تعريفية أولية قابلة للتحديث قبل الإطلاق الرسمي.</p>
        </div>
      </div>
    </footer>
  );
}
