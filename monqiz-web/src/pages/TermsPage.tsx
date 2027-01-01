import { Link } from 'react-router-dom';
import { PageHeader } from '../components/PageHeader';

interface LegalSection {
  readonly id: string;
  readonly heading: string;
}

const termsSections: readonly LegalSection[] = [
  { id: 'terms-acceptance', heading: '1. القبول بالشروط' },
  { id: 'terms-service', heading: '2. وصف الخدمة' },
  { id: 'terms-eligibility', heading: '3. أهلية المستخدم' },
  { id: 'terms-responsibilities', heading: '4. مسؤوليات المستخدم' },
  { id: 'terms-medical-disclaimer', heading: '5. إخلاء المسؤولية الطبية' },
  { id: 'terms-liability', heading: '6. حدود المسؤولية' },
  { id: 'terms-changes', heading: '7. التعديلات على الشروط' },
  { id: 'terms-contact', heading: '8. التواصل' },
];

export function TermsPage() {
  return (
    <div className="container static-page">
      <article className="card prose-card" aria-labelledby="page-title">
        <PageHeader
          eyebrow="مسودة تنظيمية"
          title="الشروط والأحكام"
          showPlaceholderBadge
          description={<p>نص مؤقت — بانتظار الاعتماد</p>}
        />

        {termsSections.map((section) => (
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
          <Link to="/privacy" className="btn btn--secondary">
            سياسة الخصوصية
          </Link>
          <Link to="/" className="btn btn--ghost">
            العودة إلى الرئيسية
          </Link>
        </div>
      </article>
    </div>
  );
}
