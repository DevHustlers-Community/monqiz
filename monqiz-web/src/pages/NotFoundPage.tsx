import { Link } from 'react-router-dom';

export function NotFoundPage() {
  return (
    <div className="container static-page">
      <section className="card not-found" aria-labelledby="not-found-title">
        <p className="not-found-code" aria-hidden="true">
          404
        </p>
        <h1 id="not-found-title" className="page-title">
          الصفحة غير موجودة
        </h1>
        <p className="page-description">
          الصفحة التي تبحث عنها غير متوفرة أو ربما تم نقلها.
        </p>
        <Link to="/" className="btn">
          العودة إلى الرئيسية
        </Link>
      </section>
    </div>
  );
}
