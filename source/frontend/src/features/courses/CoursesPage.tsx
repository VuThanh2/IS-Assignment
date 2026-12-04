import { useCallback } from 'react';
import { Navigate, NavLink, useParams } from 'react-router';
import { EmptyState, LoadError, Loading } from '../../shared/components/DataStates';
import { PageHeader } from '../../shared/components/PageHeader';
import { useCurrentUser } from '../../shared/lib/auth-context';
import { useAsyncData } from '../../shared/lib/use-async-data';
import { getCourses } from './courses.api';
import { RosterPanel } from './RosterPanel';

export function CoursesPage() {
  const { courseId } = useParams();
  const user = useCurrentUser();
  const courses = useAsyncData(useCallback(() => getCourses(), []));
  const isRegistrar = user.roles.includes('Registrar');

  const header = (
    <PageHeader
      title="Courses"
      subtitle={isRegistrar ? 'All courses offered this term.' : 'Courses you are assigned to teach.'}
    />
  );

  if (courses.error) {
    return <>{header}<LoadError error={courses.error} onRetry={courses.reload} /></>;
  }
  if (!courses.data) {
    return <>{header}<Loading /></>;
  }
  if (courses.data.length === 0) {
    return (
      <>
        {header}
        <EmptyState>
          {isRegistrar ? 'No courses have been set up yet.' : "You aren't assigned to any courses yet."}
        </EmptyState>
      </>
    );
  }
  if (!courseId) {
    return <Navigate to={`/courses/${courses.data[0].id}`} replace />;
  }

  return (
    <>
      {header}
      <div className="split">
        <nav className="course-list" aria-label="Courses">
          {courses.data.map((course) => (
            <NavLink key={course.id} to={`/courses/${course.id}`} className="course-link">
              <span className="course-link-code mono">{course.code}</span>
              <span className="course-link-name">{course.name}</span>
            </NavLink>
          ))}
        </nav>
        <RosterPanel key={courseId} courseId={courseId} />
      </div>
    </>
  );
}
