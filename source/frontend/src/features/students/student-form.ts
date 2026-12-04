import { EMPTY_CONTACT, toContactDraft, toContactInfo, type ContactDraft } from '../../shared/components/ContactInfoForm';
import type { StudentProfile, UpdateStudentRequest } from './students.types';

export interface StudentRecordDraft {
  studentCode: string;
  fullName: string;
  contact: ContactDraft;
}

export const EMPTY_STUDENT_RECORD: StudentRecordDraft = { studentCode: '', fullName: '', contact: EMPTY_CONTACT };

export function toStudentRecordDraft(profile: StudentProfile): StudentRecordDraft {
  return { studentCode: profile.studentCode, fullName: profile.fullName, contact: toContactDraft(profile.contactInfo) };
}

export function toStudentRecordRequest(draft: StudentRecordDraft): UpdateStudentRequest {
  return {
    studentCode: draft.studentCode.trim().toUpperCase(),
    fullName: draft.fullName.trim(),
    contactInfo: toContactInfo(draft.contact),
  };
}

export function isStudentRecordComplete(draft: StudentRecordDraft): boolean {
  return draft.studentCode.trim() !== '' && draft.fullName.trim() !== '' && draft.contact.email.trim() !== '';
}
