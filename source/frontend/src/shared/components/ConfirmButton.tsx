import { useEffect, useState } from 'react';

interface ConfirmButtonProps {
  label: string;
  confirmLabel: string;
  onConfirm: () => void;
  busy?: boolean;
  disabled?: boolean;
  title?: string;
}

const RESET_AFTER_MS = 4000;

/** Two-step button for destructive actions: the first click arms it, the second one runs it. */
export function ConfirmButton({ label, confirmLabel, onConfirm, busy, disabled, title }: ConfirmButtonProps) {
  const [armed, setArmed] = useState(false);

  useEffect(() => {
    if (!armed) {
      return;
    }
    const timer = window.setTimeout(() => setArmed(false), RESET_AFTER_MS);
    return () => window.clearTimeout(timer);
  }, [armed]);

  const handleClick = () => {
    if (armed) {
      setArmed(false);
      onConfirm();
    } else {
      setArmed(true);
    }
  };

  return (
    <button
      type="button"
      className={armed ? 'button button-danger button-small' : 'button button-ghost-danger button-small'}
      onClick={handleClick}
      onBlur={() => setArmed(false)}
      disabled={disabled || busy}
      title={title}
    >
      {busy ? 'Working…' : armed ? confirmLabel : label}
    </button>
  );
}
