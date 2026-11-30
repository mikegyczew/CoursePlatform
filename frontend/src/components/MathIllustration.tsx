const gradeSymbols: Record<number, string> = {
  1: "+",
  2: "×",
  3: "÷",
  4: "△",
  5: "½",
  6: "%",
  7: "π",
  8: "x²",
};

interface MathIllustrationProps {
  grade: number;
  variant?: "card" | "lesson";
}

export function MathIllustration({
  grade,
  variant = "card",
}: MathIllustrationProps) {
  const symbol = gradeSymbols[grade] ?? "∑";

  return (
    <div
      className={`math-illustration math-illustration-${grade} math-illustration-${variant}`}
      aria-hidden="true"
    >
      <svg viewBox="0 0 640 220" focusable="false">
        <path className="math-illustration-orbit" d="M92 174c35-91 127-145 223-133" />
        <circle className="math-illustration-dot" cx="98" cy="68" r="7" />
        <circle className="math-illustration-dot math-illustration-dot-small" cx="194" cy="178" r="4" />
        <rect className="math-illustration-shape" x="462" y="52" width="72" height="72" rx="18" transform="rotate(12 498 88)" />
        <path className="math-illustration-line" d="M468 150h105M520 136v28" />
        <text className="math-illustration-symbol" x="310" y="142" textAnchor="middle">
          {symbol}
        </text>
        <text className="math-illustration-equation" x="92" y="125">
          {grade} × {grade + 1}
        </text>
      </svg>
    </div>
  );
}
