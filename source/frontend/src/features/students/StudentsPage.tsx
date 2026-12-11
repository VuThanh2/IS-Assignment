import { useCallback, useEffect, useState } from 'react';
import { Link, useNavigate, useSearchParams } from 'react-router';
import { EmptyState, LoadError, Loading } from '../../shared/components/DataStates';
import { Modal } from '../../shared/components/Modal';
import { PageHeader } from '../../shared/components/PageHeader';
import { useToast } from '../../shared/components/Toast';
import { useAsyncData } from '../../shared/lib/use-async-data';
import { CreateStudentForm } from './CreateStudentForm';
import { searchStudents } from './students.api';
import type { StudentProfile } from './students.types';

const SEARCH_DELAY_MS = 300;
const SEARCH_MAX_LENGTH = 50;
const MAX_RESULTS = 50;

export function StudentsPage() {
  const navigate = useNavigate();
  const { notify } = useToast();
  const [searchParams, setSearchParams] = useSearchParams();
  const search = searchParams.get('q') ?? '';
  const [term, setTerm] = useState(search);
  const [syncedSearch, setSyncedSearch] = useState(search);
  const [creating, setCreating] = useState(false);

  // Follow URL changes made elsewhere (menu link, back button) without clobbering what is being typed.
  if (search !== syncedSearch) {
    setSyncedSearch(search);
    if (search !== term.trim()) {
      setTerm(search);
    }
  }

  // The URL holds the search, so going back from a student keeps the results.
  useEffect(() => {
    const timer = window.setTimeout(() => {
      const next = term.trim();
      if (next !== search) {
        setSearchParams(next ? { q: next } : {}, { replace: true });
      }
    }, SEARCH_DELAY_MS);
    return () => window.clearTimeout(timer);
  }, [term, search, setSearchParams]);

  const results = useAsyncData(useCallback(() => searchStudents(search), [search]));

  const handleCreated = (profile: StudentProfile) => {
    setCreating(false);
    notify(`Profile created for ${profile.fullName}`);
    navigate(`/students/${profile.id}`);
  };

  return (
    <>
      <PageHeader
        title="Students"
        subtitle="Find a student by name or student code."
        actions={
          <button type="button" className="button button-primary" onClick={() => setCreating(true)}>
            <svg viewBox="0 0 16 16" aria-hidden="true"><path d="M8 3.5v9M3.5 8h9" /></svg>
            New student profile
          </button>
        }
      />

      <div className="search-bar">
        <svg className="search-icon" viewBox="0 0 16 16" aria-hidden="true"><circle cx="7" cy="7" r="4.5" /><path d="M10.5 10.5 14 14" /></svg>
        <input
          type="search"
          className="search-input"
          value={term}
          onChange={(event) => setTerm(event.target.value)}
          placeholder="Search by name or student code"
          aria-label="Search students"
          maxLength={SEARCH_MAX_LENGTH}
        />
        {results.loading && results.data && <span className="spinner spinner-inline" aria-hidden="true" />}
      </div>

      <section className="card card-flush">
        {results.error ? (
          <LoadError error={results.error} onRetry={results.reload} />
        ) : !results.data ? (
          <Loading />
        ) : results.data.length === 0 ? (
          <EmptyState>{search ? `No students match “${search}”.` : 'No student profiles yet.'}</EmptyState>
        ) : (
          <div className="table-wrap">
            <table className="table table-interactive">
              <thead>
                <tr>
                  <th scope="col">Student code</th>
                  <th scope="col">Full name</th>
                  <th scope="col"><span className="visually-hidden">Open</span></th>
                </tr>
              </thead>
              <tbody>
                {results.data.map((student) => (
                  <tr key={student.id}>
                    <td className="mono">
                      <Link to={`/students/${student.id}`} className="row-link">{student.studentCode}</Link>
                    </td>
                    <td>{student.fullName}</td>
                    <td className="row-chevron" aria-hidden="true">
                      <svg viewBox="0 0 16 16"><path d="M6 3.5 10.5 8 6 12.5" /></svg>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </section>
      {results.data?.length === MAX_RESULTS && (
        <p className="table-footnote">Showing the first {MAX_RESULTS} matches. Refine the search to narrow it down.</p>
      )}

      <Modal title="New student profile" open={creating} onClose={() => setCreating(false)}>
        <CreateStudentForm onCreated={handleCreated} onCancel={() => setCreating(false)} />
      </Modal>
    </>
  );
}
