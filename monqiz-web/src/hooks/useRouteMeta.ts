import { useEffect } from 'react';
import { useLocation } from 'react-router-dom';

interface RouteMeta {
  readonly title: string;
  readonly description: string;
}

const routeMetaMap: Readonly<Record<string, RouteMeta>> = {
  '/': {
    title: 'منقذ | Monqiz — منصة التبرع بالدم',
    description:
      'منصة منقذ (Monqiz) للتبرع بالدم، مشروع مفتوح المصدر يربط المتبرعين بالمستشفيات التي تحتاج إلى الدم. التطبيق غير منشور بعد.',
  },
  '/about': {
    title: 'عن منقذ | Monqiz',
    description:
      'معلومات أولية عن منصة منقذ (Monqiz) مفتوحة المصدر للتبرع بالدم ومسارَي المتبرع والمستشفيات. التطبيق غير منشور بعد.',
  },
  '/contact': {
    title: 'تواصل معنا | منقذ (Monqiz)',
    description:
      'صفحة التواصل المؤقتة لمنصة منقذ (Monqiz). قنوات التواصل الرسمية بانتظار الاعتماد.',
  },
  '/privacy': {
    title: 'سياسة الخصوصية | منقذ (Monqiz)',
    description:
      'مسودة مؤقتة لسياسة الخصوصية لمنصة منقذ (Monqiz) — بانتظار الاعتماد.',
  },
  '/terms': {
    title: 'الشروط والأحكام | منقذ (Monqiz)',
    description:
      'مسودة مؤقتة للشروط والأحكام لمنصة منقذ (Monqiz) — بانتظار الاعتماد.',
  },
};

const notFoundMeta: RouteMeta = {
  title: 'الصفحة غير موجودة | منقذ (Monqiz)',
  description:
    'الصفحة المطلوبة غير موجودة على منصة منقذ (Monqiz). يمكنك العودة إلى الصفحة الرئيسية.',
};

function upsertMetaTag(
  selector: string,
  attribute: 'name' | 'property',
  key: string,
  content: string,
): void {
  let tag = document.head.querySelector<HTMLMetaElement>(selector);
  if (!tag) {
    tag = document.createElement('meta');
    tag.setAttribute(attribute, key);
    document.head.appendChild(tag);
  }
  tag.setAttribute('content', content);
}

export function useRouteMeta(): void {
  const { pathname } = useLocation();

  useEffect(() => {
    const normalizedPath =
      pathname.length > 1 ? pathname.replace(/\/+$/, '') : pathname;
    const meta = routeMetaMap[normalizedPath] ?? notFoundMeta;

    document.title = meta.title;
    upsertMetaTag('meta[name="description"]', 'name', 'description', meta.description);
    upsertMetaTag('meta[property="og:title"]', 'property', 'og:title', meta.title);
    upsertMetaTag(
      'meta[property="og:description"]',
      'property',
      'og:description',
      meta.description,
    );
  }, [pathname]);
}
