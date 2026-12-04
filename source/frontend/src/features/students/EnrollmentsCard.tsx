import { useCallback, useState, type FormEvent } from 'react';
import { ConfirmButton } from '../../shared/components/ConfirmButton';
import { EmptyState, InlineError, LoadError, Loading } from '../../shared/components/DataStates';
import { GradeValue } from '../../shared/components/GradeValue';
import { errorMessage } from '../../shared/lib/api-client';
import { formatDate } from '../../shared/lib/format';
import { useAsyncData } from '../../shared/lib/use-async-data';
import { enrollStudent, getStudentEnrollments, listCourses, removeEnrollment } from './students.api';
import type { CourseOption, StudentEnrollment } from './students.types';

export function EnrollmentsCard({ studentId }: { studentId: string }) {
  const enrollments = useAsyncData(useCallback(() => getStudentEnrollments(studentId), [studentId]));
  const courses = useAsyncData(useCallback(() => listCourses(), []));
  const [removingId, setRemovingId] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);

  const handleRemove = async (enrollment: StudentEnrollment) => {
    setRemovingId(enrollment.enrollmentId);
    setActionError(null);
    try {
      await removeEnrollment(enrollment.enrollmentId);
      enrollments.update((current) => current.filter((item) => item.enrollmentId !== enrollment.enrollmentId));
    } catch (error) {
      setActionError(errorMessage(error));
      // A grade may have been recorded meanwhile; show the current state.
      enrollments.reload();
    } finally {
      setRemovingId(null);
    }
  };

  const enrolledCourseIds = new Set(enrollments.data?.map((enrollment) => enrollment.courseId));
  const availableCourses = courses.data?.filter((course) => !enrolledCourseIds.has(course.id)) ?? [];

  return (
    <section className="card">
      <div className="card-header">
        <h2>Courses and grades</h2>
      </div>

      {enrollments.error ? (
        <LoadError error={enrollments.error} onRetry={enrollments.reload} />
      ) : !enrollments.data ? (
        <Loading />
      ) : enrollments.data.length === 0 ? (
        <EmptyState>Not enrolled in any courses.</EmptyState>
      ) : (
        <div className="table-wrap">
          <table className="table">
            <thead>
              <tr>
                <th scope="col">Code</th>
                <th scope="col">Course</th>
                <th scope="col">Enrolled</th>
                <th scope="col" className="num">Grade</th>
                <th scope="col"><span className="visually-hidden">Actions</span></th>
              </tr>
            </thead>
            <tbody>
              {enrollments.data.map((enrollment) => (
                <tr key={enrollment.enrollmentId}>
                  <td className="mono">{enrollment.courseCode}</td>
                  <td>{enrollment.courseName}</td>
                  <td>{formatDate(enrollment.enrolledAt)}</td>
                  <td className="num"><GradeValue score={enrollment.score} /></td>
                  <td className="actions">
                    <ConfirmButton
                      label="Remove"
                      confirmLabel="Confirm removal"
                      onConfirm={() => handleRemove(enrollment)}
                      busy={removingId === enrollment.enrollmentId}
                      disabled={enrollment.score !== null}
                      title={enrollment.score !== null ? 'Graded enrollments cannot be removed' : undefined}
                    />
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      <InlineError message={actionError} />

      {enrollments.data && courses.data && (
        <EnrollForm
          studentId={studentId}
          courses={availableCourses}
          onEnrolled={() => {
            setActionError(null);
            enrollments.reload();
          }}
        />
      )}
    </section>
  );
}

interface EnrollFormProps {
  studentId: string;
  courses: CourseOption[];
  onEnrolled: () => void;
}

function EnrollForm({ studentId, courses, onEnrolled }: EnrollFormProps) {
  const [courseId, setCourseId] = useState('');
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  if (courses.length === 0) {
    return <p className="card-footer muted">Enrolled in every available course.</p>;
  }

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setSaving(true);
    setError(null);
    try {
      await enrollStudent(studentId, courseId);
      setCourseId('');
      onEnrolled();
    } catch (caught) {
      setError(errorMessage(caught));
    } finally {
      setSaving(false);
    }
  };

  return (
    <form className="card-footer enroll-form" onSubmit={handleSubmit}>
      <label className="field-label" htmlFor="enroll-course">Enroll in</label>
      <div className="inline-controls">
        <select id="enroll-course" value={courseId} onChange={(event) => setCourseId(event.target.value)} disabled={saving}>
          <option value="">Choose a course…</option>
          {courses.map((course) => (
            <option key={course.id} value={course.id}>{course.code} · {course.name}</option>
          ))}
        </select>
        <button type="submit" className="button button-primary" disabled={!courseId || saving}>
          {saving ? 'Enrolling…' : 'Enroll'}
        </button>
      </div>
      <InlineError message={error} />
    </form>
  );
}
