type BloodType = 'O-' | 'O+' | 'A-' | 'A+' | 'B-' | 'B+' | 'AB-' | 'AB+';

const bloodTypes: readonly BloodType[] = [
  'O-',
  'O+',
  'A-',
  'A+',
  'B-',
  'B+',
  'AB-',
  'AB+',
];

/**
 * Standard ABO/Rh red-blood-cell (RBC) donation compatibility matrix.
 * Key = donor blood type, value = compatible recipient blood types.
 */
const rbcCompatibility: Readonly<Record<BloodType, readonly BloodType[]>> = {
  'O-': ['O-', 'O+', 'A-', 'A+', 'B-', 'B+', 'AB-', 'AB+'],
  'O+': ['O+', 'A+', 'B+', 'AB+'],
  'A-': ['A-', 'A+', 'AB-', 'AB+'],
  'A+': ['A+', 'AB+'],
  'B-': ['B-', 'B+', 'AB-', 'AB+'],
  'B+': ['B+', 'AB+'],
  'AB-': ['AB-', 'AB+'],
  'AB+': ['AB+'],
};

function formatBloodType(type: BloodType): string {
  return type.replace('-', '−');
}

export function EligibilitySection() {
  return (
    <section
      id="eligibility"
      className="section section--tint"
      aria-labelledby="eligibility-title"
    >
      <div className="container">
        <div className="clinical-card">
          <div className="clinical-header">
            <div className="clinical-heading">
              <p className="eyebrow">إرشادات عامة</p>
              <h2 id="eligibility-title" className="section-title">
                الفاصل الزمني وتوافق فصائل الدم
              </h2>
              <p className="section-description">
                فترات الراحة المحددة بين التبرعات وجدول توافق التبرع بكريات الدم
                الحمراء.
              </p>
            </div>

            <div className="rest-pills" aria-label="فترات الراحة بين التبرعات">
              <div className="rest-pill">
                <p className="rest-pill-value">3 أشهر</p>
                <p className="rest-pill-label">للرجال</p>
              </div>
              <div className="rest-pill-sep" aria-hidden="true" />
              <div className="rest-pill">
                <p className="rest-pill-value">4 أشهر</p>
                <p className="rest-pill-label">للنساء</p>
              </div>
            </div>
          </div>

          <div className="clinical-body">
            <div className="compatibility-toolbar">
              <h3
                id="compatibility-table-heading"
                className="compatibility-title"
              >
                جدول توافق التبرع بكريات الدم الحمراء (
                <bdi dir="ltr">ABO / Rh</bdi>)
              </h3>
              <p id="table-scroll-hint" className="table-scroll-hint">
                مرر أفقياً لعرض كامل الجدول على الشاشات الصغيرة.
              </p>
            </div>

            <div
              className="table-scroll"
              role="region"
              aria-labelledby="compatibility-table-heading"
              aria-describedby="table-scroll-hint"
              tabIndex={0}
            >
              <table className="compatibility-table">
                <caption>
                  توافق التبرع بكريات الدم الحمراء وفق قواعد{' '}
                  <bdi dir="ltr">ABO/Rh</bdi> القياسية: الصف يمثل فصيلة المتبرع
                  والعمود يمثل فصيلة المستقبِل.
                </caption>
                <thead>
                  <tr>
                    <th scope="col" className="table-corner">
                      المتبرع \ المستقبِل
                    </th>
                    {bloodTypes.map((recipient) => (
                      <th key={recipient} scope="col">
                        <bdi dir="ltr">{formatBloodType(recipient)}</bdi>
                      </th>
                    ))}
                  </tr>
                </thead>
                <tbody>
                  {bloodTypes.map((donor) => (
                    <tr key={donor}>
                      <th scope="row">
                        <bdi dir="ltr">{formatBloodType(donor)}</bdi>
                      </th>
                      {bloodTypes.map((recipient) => {
                        const isCompatible =
                          rbcCompatibility[donor].includes(recipient);

                        return (
                          <td
                            key={recipient}
                            className={
                              isCompatible
                                ? 'cell-compatible'
                                : 'cell-incompatible'
                            }
                          >
                            {isCompatible ? (
                              <span className="compat-mark" aria-hidden="true">
                                ✓
                              </span>
                            ) : (
                              <span
                                className="incompat-mark"
                                aria-hidden="true"
                              >
                                —
                              </span>
                            )}
                            <span className="sr-only">
                              {isCompatible ? 'متوافق' : 'غير متوافق'}
                            </span>
                          </td>
                        );
                      })}
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>

          <div className="clinical-disclaimer" role="note">
            <h3 className="disclaimer-title">إخلاء مسؤولية طبية</h3>
            <p className="disclaimer-body">
              المعلومات الواردة في هذا القسم لأغراض التوعية العامة فقط، والجدول
              مخصص لتوافق التبرع بكريات الدم الحمراء وفق قواعد{' '}
              <bdi dir="ltr">ABO/Rh</bdi> القياسية. لا تُغني هذه المعلومات عن
              الفحص الطبي أو اختبارات المطابقة المخبرية أو تقييم الطبيب وبنك
              الدم المعتمد قبل التبرع أو النقل.
            </p>
          </div>
        </div>
      </div>
    </section>
  );
}
