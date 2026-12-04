import { formatScore } from '../lib/format';

export function GradeValue({ score }: { score: number | null }) {
  return score === null
    ? <span className="grade grade-pending">Not graded</span>
    : <span className="grade">{formatScore(score)}</span>;
}
