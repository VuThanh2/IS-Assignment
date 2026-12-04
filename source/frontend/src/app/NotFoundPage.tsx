import { Link } from 'react-router';

export function NotFoundPage() {
  return (
    <div className="page-message">
      <h1>Page not found</h1>
      <p>The page you're looking for doesn't exist.</p>
      <Link to="/" className="button button-secondary">Go to start page</Link>
    </div>
  );
}
