import { useCallback, useEffect, useMemo, useState } from 'react';

interface Settled {
  request: object;
  error?: unknown;
}

interface AsyncData<T> {
  data: T | undefined;
  error: unknown;
  /** True while the latest request is in flight; earlier data stays available meanwhile. */
  loading: boolean;
  reload: () => void;
  /** Applies a local change after a successful write, without refetching. */
  update: (change: (current: T) => T) => void;
}

/** Runs `load` whenever its identity changes; wrap it in useCallback with the inputs it depends on. */
export function useAsyncData<T>(load: () => Promise<T>): AsyncData<T> {
  const [reloads, setReloads] = useState(0);
  const [settled, setSettled] = useState<Settled | null>(null);
  const [data, setData] = useState<T | undefined>(undefined);

  const request = useMemo(() => ({ load, reloads }), [load, reloads]);

  useEffect(() => {
    let active = true;
    request.load().then(
      (result) => {
        if (active) {
          setData(result);
          setSettled({ request });
        }
      },
      (error: unknown) => {
        if (active) {
          setSettled({ request, error });
        }
      },
    );
    return () => {
      active = false;
    };
  }, [request]);

  const reload = useCallback(() => setReloads((count) => count + 1), []);
  const update = useCallback((change: (current: T) => T) => {
    setData((current) => (current === undefined ? current : change(current)));
  }, []);

  const isCurrent = settled?.request === request;
  return {
    data,
    error: isCurrent ? settled.error : undefined,
    loading: !isCurrent,
    reload,
    update,
  };
}
