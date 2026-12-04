import { api } from '../../shared/lib/api-client';
import type { Course, Grade, Roster } from './courses.types';

export const getCourses = () => api.get<Course[]>('/api/courses');

export const getRoster = (courseId: string) =>
  api.get<Roster>(`/api/courses/${encodeURIComponent(courseId)}/roster`);

export const recordGrade = (enrollmentId: string, score: number) =>
  api.put<Grade>(`/api/enrollments/${encodeURIComponent(enrollmentId)}/grade`, { score });
