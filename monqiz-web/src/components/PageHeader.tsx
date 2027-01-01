import type { ReactNode } from 'react';

interface PageHeaderProps {
  readonly eyebrow: string;
  readonly title: string;
  readonly description?: ReactNode;
  readonly showPlaceholderBadge?: boolean;
  readonly note?: string;
}

export function PageHeader({
  eyebrow,
  title,
  description,
  showPlaceholderBadge = false,
  note,
}: PageHeaderProps) {
  return (
    <header className="page-header">
      <p className="eyebrow">{eyebrow}</p>
      <h1 id="page-title" className="page-title">
        {title}
      </h1>
      {showPlaceholderBadge ? (
        <p className="page-placeholder-note">
          <span className="placeholder-badge">نص مؤقت — بانتظار الاعتماد</span>
        </p>
      ) : null}
      {description ? <div className="page-description">{description}</div> : null}
      {note ? <p className="page-subtle-note">{note}</p> : null}
    </header>
  );
}
