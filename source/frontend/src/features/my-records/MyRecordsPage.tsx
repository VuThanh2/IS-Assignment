import { useCallback } from 'react';
import { EmptyState, LoadError, Loading } from '../../shared/components/DataStates';
import { GradeValue } from '../../shared/components/GradeValue';
import { PageHeader } from '../../shared/components/PageHeader';
import { ApiError } from '../../shared/lib/api-client';
import { formatDate } from '../../shared/lib/format';
import { useAsyncData } from '../../shared/lib/use-async-data';
import { ContactCard } from './ContactCard';
import { getMyEnrollments, getMyProfile } from './my-records.api';
import type { StudentEnrollment } from './my-records.types';

export function MyRecordsPage() {
  const profile = useAsyncData(useCallback(() => getMyProfile(), []));
  const enrollments = useAsyncData(useCallback(() => getMyEnrollments(), []));

  if (profile.error instanceof ApiError && profile.error.status === 404) {
    return (
      <>
        <PageHeader title="My records" />
        <EmptyState>
          Your student profile hasn't been set up yet. Please contact the registrar's office.
        </EmptyState>
      </>
    );
  }

  if (profile.error) {
    return <><PageHeader title="My records" /><LoadError error={profile.error} onRetry={profile.reload} /></>;
  }

  if (!profile.data) {
    return <Loading />;
  }

  const student = profile.data;

  return (
    <>
      <PageHeader
        eyebrow="My records"
        title={student.fullName}
        subtitle={<>Student code <span className="mono">{student.studentCode}</span> · Account {student.username}</>}
      />

      <div className="detail-grid">
        <section className="card">
          <div className="card-header">
            <h2>Courses and grades</h2>
            {enrollments.data && <span className="muted">{summarize(enrollments.data)}</span>}
          </div>
          {enrollments.error ? (
            <LoadError error={enrollments.error} onRetry={enrollments.reload} />
          ) : !enrollments.data ? (
            <Loading />
          ) : enrollments.data.length === 0 ? (
            <EmptyState>You're not enrolled in any courses yet.</EmptyState>
          ) : (
            <EnrollmentTable enrollments={enrollments.data} />
          )}
        </section>

        <ContactCard profile={student} onSaved={(contactInfo) => profile.update((current) => ({ ...current, contactInfo }))} />
      </div>
    </>
  );
}

function EnrollmentTable({ enrollments }: { enrollments: StudentEnrollment[] }) {
  return (
    <div className="table-wrap">
      <table className="table">
        <thead>
          <tr>
            <th scope="col">Code</th>
            <th scope="col">Course</th>
            <th scope="col">Enrolled</th>
            <th scope="col" className="num">Grade</th>
          </tr>
        </thead>
        <tbody>
          {enrollments.map((enrollment) => (
            <tr key={enrollment.enrollmentId}>
              <td className="mono">{enrollment.courseCode}</td>
              <td>{enrollment.courseName}</td>
              <td>{formatDate(enrollment.enrolledAt)}</td>
              <td className="num"><GradeValue score={enrollment.score} /></td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

function summarize(enrollments: StudentEnrollment[]): string {
  const graded = enrollments.filter((enrollment) => enrollment.score !== null).length;
  const courses = enrollments.length === 1 ? '1 course' : `${enrollments.length} courses`;
  return `${courses} · ${graded} graded`;
}
