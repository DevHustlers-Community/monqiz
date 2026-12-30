import { Link } from 'react-router-dom';
import { HeroIllustration } from './HeroIllustration';

export function HeroSection() {
  return (
    <section className="section section--hero" aria-labelledby="hero-title">
      <div className="container hero-layout">
        <div className="hero-content">
          <p className="eyebrow hero-eyebrow">
            <span className="eyebrow-dot" aria-hidden="true" />
            منقذ | <span dir="ltr">Monqiz</span> — منصة التبرع بالدم
          </p>

          <h1 id="hero-title" className="hero-title">
            منصة تربط المتبرعين بالدم{' '}
            <span className="hero-title-accent">
              بالمستشفيات التي تحتاج إلى الدم
            </span>
          </h1>

          <p className="hero-description">
            تعمل منصة منقذ على تنظيم طلبات التبرع بالدم وربط المستشفيات
            بالمتبرعين المتوافقين ضمن تجربة واضحة وهادئة. قد تُحدَّث هذه النبذة
            قبل الإطلاق الرسمي.
          </p>

          <div className="hero-actions">
            <a href="#how-it-works" className="btn btn--cta">
              <span>كيف تعمل المنصة</span>
              <svg
                className="btn-arrow"
                width="17"
                height="17"
                viewBox="0 0 24 24"
                fill="none"
                stroke="currentColor"
                strokeWidth="2.2"
                strokeLinecap="round"
                strokeLinejoin="round"
                aria-hidden="true"
                focusable="false"
              >
                <line x1="19" y1="12" x2="5" y2="12" />
                <polyline points="12 19 5 12 12 5" />
              </svg>
            </a>
            <a href="#eligibility" className="hero-secondary-link">
              توافق فصائل الدم
            </a>
          </div>

          <p className="hero-status" role="note">
            <span className="status-dot" aria-hidden="true" />
            التطبيق غير منشور بعد ·{' '}
            <Link to="/about" className="hero-about-link">
              عن المشروع
            </Link>
          </p>
        </div>

        <HeroIllustration />
      </div>
    </section>
  );
}
