/** Shapes shared by the student's own view and the registrar's view of a student. */
export interface ContactInfo {
  email: string;
  phone: string | null;
  address: string | null;
}

export interface StudentProfile {
  id: string;
  username: string;
  studentCode: string;
  fullName: string;
  contactInfo: ContactInfo;
}

export interface StudentEnrollment {
  enrollmentId: string;
  courseId: string;
  courseCode: string;
  courseName: string;
  enrolledAt: string;
  score: number | null;
  gradedAt: string | null;
}
