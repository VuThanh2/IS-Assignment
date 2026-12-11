/** Small line icons for the main menu, keyed by page path. Decorative only. */
const ICON_PATHS: Record<string, string> = {
  '/my-records': 'M4 2.5h6l2.5 2.5v8.5H4zM10 2.5V5h2.5M6.5 8h3.5M6.5 10.5h3.5',
  '/courses': 'M2.5 3.5h4A1.5 1.5 0 0 1 8 5v8a1.5 1.5 0 0 0-1.5-1.5h-4zM13.5 3.5h-4A1.5 1.5 0 0 0 8 5v8a1.5 1.5 0 0 1 1.5-1.5h4z',
  '/students': 'M6 7.5a2.25 2.25 0 1 0 0-4.5 2.25 2.25 0 0 0 0 4.5zM2 13c.4-2.2 2-3.5 4-3.5s3.6 1.3 4 3.5M10.5 3.2a2.2 2.2 0 0 1 0 4.1M11.8 9.7c1.2.4 2 1.6 2.2 3.3',
  '/users': 'M8 1.8l5 2v3.6c0 3-2.1 5.4-5 6.4-2.9-1-5-3.4-5-6.4V3.8zM6 8l1.5 1.5L10.5 6.5',
  '/audit-log': 'M5.5 2.5h5v2h-5zM4.5 3.5h-1v10h9v-10h-1M5.5 7.5h5M5.5 10h5',
};

export function NavIcon({ path }: { path: string }) {
  const d = ICON_PATHS[path];
  if (!d) {
    return null;
  }
  return (
    <svg className="nav-icon" viewBox="0 0 16 16" aria-hidden="true">
      <path d={d} />
    </svg>
  );
}
