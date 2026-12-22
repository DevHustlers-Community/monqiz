import { Link } from 'react-router-dom';

export function NotFoundPage() {
  return (
    <section className="card not-found" aria-labelledby="not-found-title">
      <p className="not-found-code" aria-hidden="true">
        404
      </p>
      <h1 id="not-found-title" className="page-title">
        Page Not Found
      </h1>
      <p className="page-description">
        The page you are looking for does not exist or may have been moved.
      </p>
      <Link to="/" className="btn">
        Back to Home
      </Link>
    </section>
  );
}
