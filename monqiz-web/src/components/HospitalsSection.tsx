import { Link } from 'react-router-dom';

interface HospitalStep {
  readonly number: string;
  readonly title: string;
  readonly description: string;
}

const hospitalSteps: readonly HospitalStep[] = [
  {
    number: '01',
    title: 'إرسال طلب دم',
    description: 'يقوم المستشفى بإرسال طلب يحدد فيه احتياجه من الدم.',
  },
  {
    number: '02',
    title: 'مطابقة المتبرعين المتوافقين',
    description: 'تتم مطابقة الطلب مع المتبرعين المتوافقين.',
  },
  {
    number: '03',
    title: 'تعهّد المتبرعين بالتبرع',
    description: 'يمكن للمتبرعين المتوافقين التعهد بالتبرع للطلب.',
  },
];

export function HospitalsSection() {
  return (
    <section
      id="hospitals"
      className="section section--surface"
      aria-labelledby="hospitals-title"
    >
      <div className="container">
        <div className="hospitals-layout">
          <div className="hospitals-intro">
            <p className="eyebrow">للمستشفيات</p>
            <h2 id="hospitals-title" className="section-title">
              آلية العمل للمستشفيات
            </h2>
            <p className="section-description">
              نموذج واضح يبيّن كيفية تنظيم طلبات احتياج الدم للمستشفيات عبر منصة
              منقذ. تُراجَع هذه النبذة قبل الإطلاق الرسمي.
            </p>
            <div className="section-actions">
              <Link to="/contact" className="btn btn--soft">
                صفحة التواصل للمستشفيات
              </Link>
            </div>
          </div>

          <ol className="hospitals-list">
            {hospitalSteps.map((step) => (
              <li key={step.number} className="hospitals-item">
                <span className="hospitals-index" aria-hidden="true">
                  {step.number}
                </span>
                <div>
                  <h3 className="hospitals-item-title">{step.title}</h3>
                  <p className="hospitals-item-body">{step.description}</p>
                </div>
              </li>
            ))}
          </ol>
        </div>
      </div>
    </section>
  );
}
