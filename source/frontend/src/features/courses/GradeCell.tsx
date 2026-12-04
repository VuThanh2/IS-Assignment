import { useEffect, useState, type FormEvent, type KeyboardEvent } from 'react';
import { errorMessage } from '../../shared/lib/api-client';
import { formatScore } from '../../shared/lib/format';
import { recordGrade } from './courses.api';
import type { Grade, RosterEntry } from './courses.types';
import { parseScore } from './grade-input';

interface GradeCellProps {
  entry: RosterEntry;
  onSaved: (grade: Grade) => void;
}

type SaveState = 'idle' | 'saving' | 'saved';
const SAVED_VISIBLE_MS = 2000;

export function GradeCell({ entry, onSaved }: GradeCellProps) {
  const original = entry.score === null ? '' : formatScore(entry.score);
  const [value, setValue] = useState(original);
  const [state, setState] = useState<SaveState>('idle');
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (state !== 'saved') {
      return;
    }
    const timer = window.setTimeout(() => setState('idle'), SAVED_VISIBLE_MS);
    return () => window.clearTimeout(timer);
  }, [state]);

  const dirty = value.trim() !== original;

  const save = async () => {
    const parsed = parseScore(value);
    if ('error' in parsed) {
      setError(parsed.error);
      return;
    }
    setState('saving');
    setError(null);
    try {
      const grade = await recordGrade(entry.enrollmentId, parsed.score);
      setValue(formatScore(grade.score));
      onSaved(grade);
      setState('saved');
    } catch (caught) {
      setError(errorMessage(caught));
      setState('idle');
    }
  };

  const handleSubmit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    if (dirty) {
      void save();
    }
  };

  const handleKeyDown = (event: KeyboardEvent<HTMLInputElement>) => {
    if (event.key === 'Escape') {
      setValue(original);
      setError(null);
    }
  };

  return (
    <form className="grade-cell" onSubmit={handleSubmit} noValidate>
      <div className="grade-cell-row">
        <input
          className="grade-input"
          inputMode="decimal"
          value={value}
          placeholder="—"
          onChange={(event) => {
            setValue(event.target.value);
            setError(null);
          }}
          onKeyDown={handleKeyDown}
          disabled={state === 'saving'}
          aria-label={`Grade for ${entry.fullName}`}
          aria-invalid={error ? true : undefined}
        />
        {dirty ? (
          <button type="submit" className="button button-primary button-small" disabled={state === 'saving'}>
            {state === 'saving' ? 'Saving…' : 'Save'}
          </button>
        ) : (
          state === 'saved' && <span className="saved-mark">Saved</span>
        )}
      </div>
      {error && <p className="field-error" role="alert">{error}</p>}
    </form>
  );
}
