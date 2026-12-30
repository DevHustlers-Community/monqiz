import { awarenessArticles } from '../data/articles';

export function ArticlesSection() {
  return (
    <section
      id="articles"
      className="section section--tint"
      aria-labelledby="articles-title"
    >
      <div className="container">
        <div className="section-header">
          <p className="eyebrow">التوعية</p>
          <h2 id="articles-title" className="section-title">
            مقالات توعوية
          </h2>
          <p className="section-description">
            محتوى تجريبي مؤقت حتى يتم اعتماد المقالات والروابط الخارجية الرسمية.
          </p>
        </div>

        <div className="articles-grid">
          {awarenessArticles.map((article, index) => (
            <article key={article.id} className="article-card">
              <div className="article-card-meta">
                <span className="article-index" aria-hidden="true">
                  {String(index + 1).padStart(2, '0')}
                </span>
                <span className="placeholder-badge">{article.statusLabel}</span>
              </div>
              <h3 className="article-title">{article.title}</h3>
              <p className="article-summary">{article.summary}</p>
              <span className="article-link-disabled" aria-disabled="true">
                {article.linkLabel}
              </span>
            </article>
          ))}
        </div>
      </div>
    </section>
  );
}
