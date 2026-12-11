import { useCallback } from 'react';
import { Link, useParams } from 'react-router';
import { EmptyState, LoadError, Loading } from '../../shared/components/DataStates';
import { PageHeader } from '../../shared/components/PageHeader';
import { ApiError } from '../../shared/lib/api-client';
import { useAsyncData } from '../../shared/lib/use-async-data';
import { EnrollmentsCard } from './EnrollmentsCard';
import { getStudent } from './students.api';
import { StudentProfileCard } from './StudentProfileCard';

export function StudentDetailPage() {
  const { studentId = '' } = useParams();
  const profile = useAsyncData(useCallback(() => getStudent(studentId), [studentId]));
  const back = (
    <Link to="/students" className="back-link">
      <svg viewBox="0 0 16 16" aria-hidden="true"><path d="M10 3.5 5.5 8l4.5 4.5" /></svg>
      Students
    </Link>
  );

  if (profile.error instanceof ApiError && profile.error.status === 404) {
    return (
      <>
        <PageHeader back={back} title="Student not found" />
        <EmptyState>This student profile doesn't exist or has been removed.</EmptyState>
      </>
    );
  }
  if (profile.error) {
    return <><PageHeader back={back} title="Student" /><LoadError error={profile.error} onRetry={profile.reload} /></>;
  }
  if (!profile.data) {
    return <Loading />;
  }

  const student = profile.data;

  return (
    <>
      <PageHeader
        back={back}
        eyebrow="Student record"
        title={student.fullName}
        subtitle={<>Student code <span className="mono">{student.studentCode}</span> · Account {student.username}</>}
      />
      <div className="detail-grid">
        <EnrollmentsCard studentId={student.id} />
        <StudentProfileCard profile={student} onSaved={(updated) => profile.update(() => updated)} />
      </div>
    </>
  );
}
