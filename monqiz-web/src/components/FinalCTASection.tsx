import { Link } from 'react-router-dom';

export function FinalCTASection() {
  return (
    <section
      className="section section--closing"
      aria-labelledby="final-cta-title"
    >
      <div className="container">
        <div className="cta-banner">
          <div className="cta-content">
            <p className="cta-eyebrow">المتابعة والاطلاع</p>
            <h2 id="final-cta-title" className="cta-title">
              تابع تطورات منصة منقذ
            </h2>
            <p className="cta-description">
              التطبيق غير منشور بعد. يمكنك استعراض معلومات المشروع أو مراجعة
              جدول توافق كريات الدم الحمراء إلى حين الإعلان عن الإطلاق الرسمي.
            </p>
          </div>
          <div className="cta-actions">
            <Link to="/about" className="btn btn--inverse">
              عن منقذ
            </Link>
            <Link to="/contact" className="btn btn--outline-light">
              تواصل معنا
            </Link>
          </div>
        </div>
      </div>
    </section>
  );
}
