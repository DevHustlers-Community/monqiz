export interface AwarenessArticle {
  readonly id: string;
  readonly statusLabel: string;
  readonly title: string;
  readonly summary: string;
  readonly linkLabel: string;
}

/**
 * Placeholder awareness article entries.
 * External URLs are intentionally omitted until approved links are supplied.
 */
export const awarenessArticles: readonly AwarenessArticle[] = [
  {
    id: 'article-placeholder-1',
    statusLabel: 'مقال مؤقت — بانتظار الاعتماد',
    title: 'مقال توعوي مؤقت (1)',
    summary: 'نص مؤقت — بانتظار الاعتماد. سيُضاف ملخص المقال التوعوي المعتمد هنا لاحقاً.',
    linkLabel: 'الرابط سيضاف لاحقاً',
  },
  {
    id: 'article-placeholder-2',
    statusLabel: 'مقال مؤقت — بانتظار الاعتماد',
    title: 'مقال توعوي مؤقت (2)',
    summary: 'نص مؤقت — بانتظار الاعتماد. سيُضاف ملخص المقال التوعوي المعتمد هنا لاحقاً.',
    linkLabel: 'الرابط سيضاف لاحقاً',
  },
  {
    id: 'article-placeholder-3',
    statusLabel: 'مقال مؤقت — بانتظار الاعتماد',
    title: 'مقال توعوي مؤقت (3)',
    summary: 'نص مؤقت — بانتظار الاعتماد. سيُضاف ملخص المقال التوعوي المعتمد هنا لاحقاً.',
    linkLabel: 'الرابط سيضاف لاحقاً',
  },
];
