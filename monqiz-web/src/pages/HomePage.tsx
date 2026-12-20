// import { apiConfig } from '../config/api';

export function HomePage() {
  return (
    <section className="card" aria-labelledby="home-title">
      <span className="eyebrow">Monqiz Web</span>
      <h1 id="home-title" className="page-title">
        Welcome to Monqiz
      </h1>
      <p className="page-description">
        The web frontend scaffold for the Monqiz blood donation platform,
        connecting donors, hospitals, and patients. Application pages and
      </p>

      {/* {apiConfig.isConfigured && apiConfig.baseUrl !== null ? (
        <div className="status-panel status-panel--success" role="status">
          <p className="status-title">API Configuration Ready</p>
          <p className="status-body">
            <code>VITE_API_BASE_URL</code> is configured to{' '}
            <code>{apiConfig.baseUrl || '/'}</code>.
          </p>
        </div>
      ) : (
        <div className="status-panel status-panel--warning" role="alert">
          <p className="status-title">
            {apiConfig.status === 'invalid'
              ? 'API Configuration Invalid'
              : 'API Configuration Missing'}
          </p>
          <p className="status-body">{apiConfig.error}</p>
        </div>
      )} */}
    </section>
  );
}
