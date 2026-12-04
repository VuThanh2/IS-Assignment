import { createBrowserRouter, RouterProvider } from 'react-router';
import { AuthProvider } from '../shared/lib/auth-context';
import { ToastProvider } from '../shared/components/Toast';
import { LoginPage } from '../features/login/LoginPage';
import { MyRecordsPage } from '../features/my-records/MyRecordsPage';
import { CoursesPage } from '../features/courses/CoursesPage';
import { StudentsPage } from '../features/students/StudentsPage';
import { StudentDetailPage } from '../features/students/StudentDetailPage';
import { UsersRolesPage } from '../features/users-roles/UsersRolesPage';
import { AuditLogPage } from '../features/audit-log/AuditLogPage';
import { AppLayout } from './AppLayout';
import { HomeRedirect } from './HomeRedirect';
import { NotFoundPage } from './NotFoundPage';
import { ProtectedRoute } from './ProtectedRoute';
import { rolesFor } from './navigation';

const router = createBrowserRouter([
  { path: '/login', element: <LoginPage /> },
  {
    element: (
      <ProtectedRoute>
        <AppLayout />
      </ProtectedRoute>
    ),
    children: [
      { index: true, element: <HomeRedirect /> },
      {
        path: 'my-records',
        element: <ProtectedRoute allowedRoles={rolesFor('/my-records')}><MyRecordsPage /></ProtectedRoute>,
      },
      {
        path: 'courses/:courseId?',
        element: <ProtectedRoute allowedRoles={rolesFor('/courses')}><CoursesPage /></ProtectedRoute>,
      },
      {
        path: 'students',
        element: <ProtectedRoute allowedRoles={rolesFor('/students')}><StudentsPage /></ProtectedRoute>,
      },
      {
        path: 'students/:studentId',
        element: <ProtectedRoute allowedRoles={rolesFor('/students')}><StudentDetailPage /></ProtectedRoute>,
      },
      {
        path: 'users',
        element: <ProtectedRoute allowedRoles={rolesFor('/users')}><UsersRolesPage /></ProtectedRoute>,
      },
      {
        path: 'audit-log',
        element: <ProtectedRoute allowedRoles={rolesFor('/audit-log')}><AuditLogPage /></ProtectedRoute>,
      },
      { path: '*', element: <NotFoundPage /> },
    ],
  },
]);

export function App() {
  return (
    <AuthProvider>
      <ToastProvider>
        <RouterProvider router={router} />
      </ToastProvider>
    </AuthProvider>
  );
}
