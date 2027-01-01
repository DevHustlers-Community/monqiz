import { Link } from 'react-router-dom';
import { PageHeader } from '../components/PageHeader';

interface LegalSection {
  readonly id: string;
  readonly heading: string;
}

const privacySections: readonly LegalSection[] = [
  { id: 'privacy-overview', heading: '1. نظرة عامة' },
  { id: 'privacy-data-collected', heading: '2. البيانات التي قد تُجمع' },
  { id: 'privacy-data-use', heading: '3. استخدام البيانات' },
  { id: 'privacy-retention', heading: '4. حفظ البيانات وحمايتها' },
  { id: 'privacy-rights', heading: '5. حقوق المستخدم' },
  { id: 'privacy-contact', heading: '6. التواصل' },
];

export function PrivacyPage() {
  return (
    <div className="container static-page">
      <article className="card prose-card" aria-labelledby="page-title">
        <PageHeader
          eyebrow="مسودة تنظيمية"
          title="سياسة الخصوصية"
          showPlaceholderBadge
          description={<p>نص مؤقت — بانتظار الاعتماد</p>}
        />

        {privacySections.map((section) => (
          <section
            key={section.id}
            className="prose-section"
            aria-labelledby={section.id}
          >
            <h2 id={section.id} className="subsection-title">
              {section.heading}
            </h2>
            <p>نص مؤقت — بانتظار الاعتماد</p>
          </section>
        ))}

        <div className="section-actions">
          <Link to="/terms" className="btn btn--secondary">
            الشروط والأحكام
          </Link>
          <Link to="/" className="btn btn--ghost">
            العودة إلى الرئيسية
          </Link>
        </div>
      </article>
    </div>
  );
}
