import { api } from '../../shared/lib/api-client';
import type { ContactInfo, StudentEnrollment, StudentProfile } from './my-records.types';

export const getMyProfile = () => api.get<StudentProfile>('/api/me/profile');

export const getMyEnrollments = () => api.get<StudentEnrollment[]>('/api/me/enrollments');

export const updateMyContact = (contact: ContactInfo) => api.put<ContactInfo>('/api/me/contact', contact);
