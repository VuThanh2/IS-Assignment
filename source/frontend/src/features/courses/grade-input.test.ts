import { describe, expect, it } from 'vitest';
import { parseScore } from './grade-input';

describe('parseScore', () => {
  it.each([
    ['0', 0],
    ['10', 10],
    ['8.5', 8.5],
    ['8,5', 8.5],
    [' 7.25 ', 7.25],
  ])('accepts %j', (input, score) => {
    expect(parseScore(input)).toEqual({ score });
  });

  // T26 values plus the edges just outside the allowed range.
  it.each(['11', '-1', 'abc', '10.01', '7.555', '1e1', ''])('rejects %j', (input) => {
    expect(parseScore(input)).toHaveProperty('error');
  });
});
