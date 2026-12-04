import { api, toQuery } from '../../shared/lib/api-client';
import type {
  CourseOption,
  CreateStudentRequest,
  StudentEnrollment,
  StudentProfile,
  StudentSummary,
  UpdateStudentRequest,
} from './students.types';

const studentPath = (id: string) => `/api/students/${encodeURIComponent(id)}`;

export const searchStudents = (search: string) =>
  api.get<StudentSummary[]>(`/api/students${toQuery({ search })}`);

export const getStudent = (id: string) => api.get<StudentProfile>(studentPath(id));

export const createStudent = (request: CreateStudentRequest) => api.post<StudentProfile>('/api/students', request);

export const updateStudent = (id: string, request: UpdateStudentRequest) =>
  api.put<StudentProfile>(studentPath(id), request);

export const getStudentEnrollments = (id: string) =>
  api.get<StudentEnrollment[]>(`${studentPath(id)}/enrollments`);

export const listCourses = () => api.get<CourseOption[]>('/api/courses');

export const enrollStudent = (studentId: string, courseId: string) =>
  api.post('/api/enrollments', { studentId, courseId });

export const removeEnrollment = (enrollmentId: string) =>
  api.delete(`/api/enrollments/${encodeURIComponent(enrollmentId)}`);
