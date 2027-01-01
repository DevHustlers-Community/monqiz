import { Link } from 'react-router-dom';
import { PageHeader } from '../components/PageHeader';

export function ContactPage() {
  return (
    <div className="container static-page">
      <article className="card prose-card" aria-labelledby="page-title">
        <PageHeader
          eyebrow="التواصل"
          title="تواصل معنا"
          description={
            <p>
              قنوات التواصل الرسمية لمنصة منقذ لم تُعتمد بعد، وستُضاف هنا فور
              تأكيدها قبل الإطلاق الرسمي.
            </p>
          }
        />

        <section className="prose-section" aria-labelledby="contact-channels">
          <h2 id="contact-channels" className="subsection-title">
            قنوات التواصل
          </h2>
          <div className="placeholder-box" role="note">
            <span className="placeholder-badge">قنوات مؤقتة — قيد الاعتماد</span>
            <p>
              البريد الإلكتروني الرسمي ووسائل التواصل المعتمدة للمتبرعين
              والمستشفيات ستُضاف في هذا القسم بعد اعتمادها من فريق المشروع.
            </p>
            <p className="muted-note">
              لا يتوفر نموذج إرسال رسائل حالياً، ولا تُجمع أي بيانات تواصل من هذه
              الصفحة.
            </p>
          </div>
        </section>

        <section className="prose-section" aria-labelledby="contact-related">
          <h2 id="contact-related" className="subsection-title">
            صفحات ذات صلة
          </h2>
          <p>
            يمكنك الاطلاع على الصفحات التالية لمعرفة معلومات المشروع والمسودات
            التنظيمية:
          </p>
          <div className="section-actions">
            <Link to="/about" className="btn btn--soft">
              عن منقذ
            </Link>
            <Link to="/privacy" className="btn btn--outline">
              سياسة الخصوصية
            </Link>
            <Link to="/terms" className="btn btn--outline">
              الشروط والأحكام
            </Link>
          </div>
        </section>
      </article>
    </div>
  );
}
