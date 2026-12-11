import { useCallback } from 'react';
import { EmptyState, LoadError, Loading } from '../../shared/components/DataStates';
import { GradeValue } from '../../shared/components/GradeValue';
import { useCurrentUser } from '../../shared/lib/auth-context';
import { formatDate } from '../../shared/lib/format';
import { useAsyncData } from '../../shared/lib/use-async-data';
import { getRoster } from './courses.api';
import type { Grade, RosterEntry } from './courses.types';
import { GradeCell } from './GradeCell';

export function RosterPanel({ courseId }: { courseId: string }) {
  const user = useCurrentUser();
  const roster = useAsyncData(useCallback(() => getRoster(courseId), [courseId]));
  // Registrars only read grades; whether a lecturer may grade this course is decided by the API.
  const canGrade = user.roles.includes('Lecturer');

  if (roster.error) {
    return <section className="card"><LoadError error={roster.error} onRetry={roster.reload} /></section>;
  }
  if (!roster.data) {
    return <section className="card"><Loading label="Loading students…" /></section>;
  }

  const { course, students } = roster.data;
  const graded = students.filter((student) => student.score !== null).length;

  const applyGrade = (grade: Grade) =>
    roster.update((current) => ({
      ...current,
      students: current.students.map((student) =>
        student.enrollmentId === grade.enrollmentId
          ? { ...student, score: grade.score, gradedAt: grade.recordedAt }
          : student,
      ),
    }));

  return (
    <section className="card">
      <div className="card-header roster-header">
        <div>
          <p className="eyebrow mono">{course.code}</p>
          <h2 className="roster-title">{course.name}</h2>
        </div>
        {students.length > 0 && (
          <div className="roster-progress">
            <span className="muted tabular">{graded} of {students.length} graded</span>
            <progress value={graded} max={students.length} aria-label="Students graded" />
          </div>
        )}
      </div>

      {students.length === 0 ? (
        <EmptyState>No students are enrolled in this course yet.</EmptyState>
      ) : (
        <div className="table-wrap">
          <table className="table">
            <thead>
              <tr>
                <th scope="col">Student code</th>
                <th scope="col">Name</th>
                <th scope="col" className={canGrade ? undefined : 'num'}>Grade</th>
                <th scope="col">Last graded</th>
              </tr>
            </thead>
            <tbody>
              {students.map((student) => (
                <tr key={student.enrollmentId}>
                  <td className="mono">{student.studentCode}</td>
                  <td>{student.fullName}</td>
                  <td className={canGrade ? 'cell-input' : 'num'}>
                    <GradeColumn student={student} canGrade={canGrade} isSelf={student.studentId === user.id} onSaved={applyGrade} />
                  </td>
                  <td className="muted">{student.gradedAt ? formatDate(student.gradedAt) : '—'}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      {canGrade && students.length > 0 && (
        <p className="table-footnote">Press Enter to save a grade, Esc to undo your change.</p>
      )}
    </section>
  );
}

interface GradeColumnProps {
  student: RosterEntry;
  canGrade: boolean;
  isSelf: boolean;
  onSaved: (grade: Grade) => void;
}

function GradeColumn({ student, canGrade, isSelf, onSaved }: GradeColumnProps) {
  if (!canGrade) {
    return <GradeValue score={student.score} />;
  }
  if (isSelf) {
    return (
      <span className="self-note">
        <GradeValue score={student.score} />
        <span className="muted">Your own enrollment</span>
      </span>
    );
  }
  return <GradeCell entry={student} onSaved={onSaved} />;
}
