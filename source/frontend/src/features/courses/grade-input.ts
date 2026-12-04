const SCORE_PATTERN = /^\d{1,2}(\.\d{1,2})?$/;

/** Client-side check for quick feedback only; the API validates the score again. */
export function parseScore(input: string): { score: number } | { error: string } {
  const value = input.trim().replace(',', '.');
  if (value === '') {
    return { error: 'Enter a score.' };
  }
  const score = Number(value);
  if (!SCORE_PATTERN.test(value) || score < 0 || score > 10) {
    return { error: 'Use a number from 0 to 10, up to 2 decimals.' };
  }
  return { score };
}
