interface WorkflowStep {
  readonly number: string;
  readonly title: string;
  readonly description: string;
}

const donorSteps: readonly WorkflowStep[] = [
  {
    number: '01',
    title: 'التسجيل وتحديد البيانات الأساسية',
    description: 'سجّل حسابك مع تحديد فصيلة دمك ومناطق التبرع المفضلة لديك.',
  },
  {
    number: '02',
    title: 'عرض الطلبات المتوافقة',
    description: 'اطّلع على طلبات المستشفيات المتوافقة مع فصيلة دمك.',
  },
  {
    number: '03',
    title: 'التعهد والتوجه للمستشفى',
    description: 'تعهّد بالتبرع وتوجّه إلى المستشفى لإتمام التبرع.',
  },
];

export function HowItWorksSection() {
  return (
    <section
      id="how-it-works"
      className="section section--surface"
      aria-labelledby="how-it-works-title"
    >
      <div className="container">
        <div className="section-header">
          <p className="eyebrow">للمتبرعين</p>
          <h2 id="how-it-works-title" className="section-title">
            كيف تعمل منصة منقذ؟
          </h2>
          <p className="section-description">
            خطوات واضحة توضّح رحلة المتبرع داخل المنصة، وقد تُحدَّث صياغة هذه
            النبذة قبل الإطلاق الرسمي.
          </p>
        </div>

        <ol className="timeline">
          {donorSteps.map((step) => (
            <li key={step.number} className="timeline-step">
              <span className="timeline-marker" aria-hidden="true">
                {step.number}
              </span>
              <div className="timeline-body">
                <h3 className="timeline-title">{step.title}</h3>
                <p className="timeline-description">{step.description}</p>
              </div>
            </li>
          ))}
        </ol>
      </div>
    </section>
  );
}
