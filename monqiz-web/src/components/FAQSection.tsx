import { Link } from 'react-router-dom';

function ChevronIcon() {
  return (
    <svg
      className="faq-chevron"
      width="18"
      height="18"
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth="2"
      strokeLinecap="round"
      strokeLinejoin="round"
      aria-hidden="true"
      focusable="false"
    >
      <polyline points="6 9 12 15 18 9" />
    </svg>
  );
}

export function FAQSection() {
  return (
    <section
      id="faq"
      className="section section--surface"
      aria-labelledby="faq-title"
    >
      <div className="container split-layout split-layout--faq">
        <div className="split-intro">
          <p className="eyebrow">الأسئلة الشائعة</p>
          <h2 id="faq-title" className="section-title">
            إجابات على الأسئلة الأساسية
          </h2>
          <p className="section-description">
            جمعنا أبرز التساؤلات حول مشروع منقذ استناداً إلى المعلومات المؤكدة
            حالياً. يمكنك زيارة{' '}
            <Link to="/about" className="inline-link">
              عن منقذ
            </Link>{' '}
            أو{' '}
            <Link to="/contact" className="inline-link">
              تواصل معنا
            </Link>{' '}
            لمزيد من التفاصيل.
          </p>
        </div>

        <div className="faq-list">
          <details className="faq-item">
            <summary className="faq-question">
              <span>ما هي منصة منقذ (Monqiz)؟</span>
              <ChevronIcon />
            </summary>
            <div className="faq-answer">
              <p>
                منقذ منصة للتبرع بالدم تربط المتبرعين بالمستشفيات التي تحتاج إلى
                الدم، بحيث تُرسل المستشفيات طلبات الدم، وتُطابق مع المتبرعين
                المتوافقين، ويمكن للمتبرعين التعهد بالتبرع والتوجه إلى المستشفى.
              </p>
            </div>
          </details>

          <details className="faq-item">
            <summary className="faq-question">
              <span>هل منصة منقذ مفتوحة المصدر؟ وهل الخدمة مجانية؟</span>
              <ChevronIcon />
            </summary>
            <div className="faq-answer">
              <p>
                نعم، مشروع منقذ مفتوح المصدر. أما بشأن مجانية الخدمة أو أي تفاصيل
                تشغيلية مرتبطة بالتكلفة، فلم يتم تأكيد ذلك رسمياً بعد.
              </p>
            </div>
          </details>

          <details className="faq-item">
            <summary className="faq-question">
              <span>هل تطبيق منقذ متاح للتحميل الآن؟</span>
              <ChevronIcon />
            </summary>
            <div className="faq-answer">
              <p>
                لا، التطبيق غير منشور بعد، ولا توجد حالياً روابط تحميل رسمية
                متاحة.
              </p>
            </div>
          </details>

          <details className="faq-item">
            <summary className="faq-question">
              <span>كيف تُستخدم بياناتي؟</span>
              <ChevronIcon />
            </summary>
            <div className="faq-answer">
              <p>
                تُستخدم بيانات التسجيل الأساسية مثل فصيلة الدم ومناطق التبرع
                المفضلة لعرض الطلبات المتوافقة ومطابقة طلبات المستشفيات. النص
                النهائي لسياسة استخدام البيانات وحمايتها قيد الاعتماد؛ يمكنك
                الاطلاع على مسودة{' '}
                <Link to="/privacy">سياسة الخصوصية</Link>.
              </p>
            </div>
          </details>

          <details className="faq-item">
            <summary className="faq-question">
              <span>ما هي فترة الراحة المحددة بين كل تبرع بالدم وآخر؟</span>
              <ChevronIcon />
            </summary>
            <div className="faq-answer">
              <p>
                فترة الراحة المحددة في هذه الصفحة هي 3 أشهر للرجال و4 أشهر
                للنساء. يُرجى مراجعة قسم{' '}
                <a href="#eligibility">الفاصل الزمني وتوافق فصائل الدم</a>{' '}
                والالتزام بتقييم الطبيب وبنك الدم المعتمد قبل التبرع.
              </p>
            </div>
          </details>

          <details className="faq-item">
            <summary className="faq-question">
              <span>كيف يمكنني التواصل أو معرفة المزيد عن المشروع؟</span>
              <ChevronIcon />
            </summary>
            <div className="faq-answer">
              <p>
                يمكنك زيارة صفحة <Link to="/about">عن منقذ</Link> أو صفحة{' '}
                <Link to="/contact">تواصل معنا</Link>. قنوات التواصل الرسمية قيد
                الاعتماد وسيتم إضافتها عند توفرها.
              </p>
            </div>
          </details>
        </div>
      </div>
    </section>
  );
}
