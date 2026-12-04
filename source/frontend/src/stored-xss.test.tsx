import { renderToStaticMarkup } from 'react-dom/server';
import { describe, expect, it } from 'vitest';
import { AuditLogTable } from './features/audit-log/AuditLogTable';
import { StudentProfileCard } from './features/students/StudentProfileCard';
import { ToastProvider } from './shared/components/Toast';

// T19: text saved by one user is shown to another as plain text, never as markup.
const SCRIPT = '<script>alert(1)</script>';
const IMAGE = '<img src=x onerror=alert(1)>';

describe('stored text from other users', () => {
  it('appears as text on the student detail page (S05)', () => {
    const html = renderToStaticMarkup(
      <ToastProvider>
        <StudentProfileCard
          profile={{
            id: '1',
            username: 'student1',
            studentCode: '523K0001',
            fullName: IMAGE,
            contactInfo: { email: 'student1@student.tdtu.edu.vn', phone: null, address: SCRIPT },
          }}
          onSaved={() => {}}
        />
      </ToastProvider>,
    );

    expect(html).toContain('&lt;script&gt;alert(1)&lt;/script&gt;');
    expect(html).not.toMatch(/<script|<img/);
  });

  it('appears as text in the audit log, where failed sign-ins record whatever was typed (S07)', () => {
    const html = renderToStaticMarkup(
      <AuditLogTable
        entries={[{
          id: 1,
          timestamp: '2026-03-01T10:00:00Z',
          actorUserId: null,
          actorUsername: IMAGE,
          eventType: 'LoginFailed',
          targetType: 'User',
          targetId: null,
          result: 'Failure',
          details: SCRIPT,
        }]}
      />,
    );

    expect(html).toContain('&lt;img src=x onerror=alert(1)&gt;');
    expect(html).not.toMatch(/<script|<img/);
  });
});
