export interface Course {
  id: string;
  code: string;
  name: string;
}

export interface RosterEntry {
  enrollmentId: string;
  studentId: string;
  studentCode: string;
  fullName: string;
  score: number | null;
  gradedAt: string | null;
}

export interface Roster {
  course: Course;
  students: RosterEntry[];
}

export interface Grade {
  enrollmentId: string;
  score: number;
  recordedAt: string;
}
