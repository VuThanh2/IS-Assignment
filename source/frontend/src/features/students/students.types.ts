import type { ContactInfo } from '../../shared/lib/student-records.types';

export type { ContactInfo, StudentEnrollment, StudentProfile } from '../../shared/lib/student-records.types';

export interface StudentSummary {
  id: string;
  studentCode: string;
  fullName: string;
}

export interface CreateStudentRequest {
  username: string;
  studentCode: string;
  fullName: string;
  contactInfo: ContactInfo;
}

export type UpdateStudentRequest = Omit<CreateStudentRequest, 'username'>;

export interface CourseOption {
  id: string;
  code: string;
  name: string;
}
