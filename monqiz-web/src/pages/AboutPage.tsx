import { Link } from 'react-router-dom';
import { PageHeader } from '../components/PageHeader';

export function AboutPage() {
  return (
    <div className="container static-page">
      <article className="card prose-card" aria-labelledby="page-title">
        <PageHeader
          eyebrow="عن منقذ"
          title="حول منصة منقذ (Monqiz)"
          description={
            <p>
              منقذ منصة للتبرع بالدم تربط المتبرعين بالمستشفيات التي تحتاج إلى
              الدم، وتُعرض هنا نظرة تعريفية أولية عن المشروع.
            </p>
          }
          note="تخضع هذه النبذة التعريفية للمراجعة وقد تُحدَّث قبل الإطلاق الرسمي."
        />

        <section className="prose-section" aria-labelledby="about-mission">
          <h2 id="about-mission" className="subsection-title">
            نظرة عامة على المشروع
          </h2>
          <p>
            منصة منقذ مشروع مفتوح المصدر يهدف إلى ربط المتبرعين بالدم
            بالمستشفيات التي تحتاج إلى الدم.
          </p>
          <p>
            التطبيق غير منشور بعد، ولا يُدّعى في هذه المرحلة أي إعلان عن موعد
            إطلاق أو تفاصيل تسعير أو خدمات إضافية غير معتمدة.
          </p>
          <p className="muted-note">
            سيُضاف لاحقاً النص التعريفي الكامل حول رؤية المشروع وفريقه بعد
            اعتماده.
          </p>
        </section>

        <section className="prose-section" aria-labelledby="about-donors">
          <h2 id="about-donors" className="subsection-title">
            مسار المتبرع
          </h2>
          <ul>
            <li>التسجيل مع تحديد فصيلة الدم ومناطق التبرع المفضلة.</li>
            <li>عرض طلبات المستشفيات المتوافقة مع فصيلة الدم.</li>
            <li>التعهد بالتبرع والتوجه إلى المستشفى.</li>
          </ul>
        </section>

        <section className="prose-section" aria-labelledby="about-hospitals">
          <h2 id="about-hospitals" className="subsection-title">
            مسار المستشفيات
          </h2>
          <ul>
            <li>إرسال طلب احتياج دم.</li>
            <li>تتم مطابقة الطلب مع المتبرعين المتوافقين.</li>
            <li>يمكن للمتبرعين التعهد بالتبرع.</li>
          </ul>
        </section>

        <div className="section-actions">
          <Link to="/contact" className="btn">
            تواصل معنا
          </Link>
          <Link to="/" className="btn btn--soft">
            العودة إلى الرئيسية
          </Link>
        </div>
      </article>
    </div>
  );
}
