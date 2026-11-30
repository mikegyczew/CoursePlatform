import type { Course } from "../types/course";
import { MathIllustration } from "./MathIllustration";

interface CourseCardProps {
  course: Course;
  onClick: () => void;
}

export function CourseCard({
  course,
  onClick,
}: CourseCardProps) {
  const mathGrade = Number(
    course.title.match(/^Matematyka – Klasa ([1-8])$/)?.[1]
  );

  return (
    <article
      className={`course-card${mathGrade ? " math-course-card" : ""}`}
      onClick={onClick}
      role="button"
      tabIndex={0}
      onKeyDown={(event) => {
        if (event.key === "Enter" || event.key === " ") {
          event.preventDefault();
          onClick();
        }
      }}
    >
      {mathGrade ? (
        <MathIllustration grade={mathGrade} />
      ) : course.imageUrl ? (
        <img
          src={course.imageUrl}
          alt={course.title}
          className="course-card-image"
        />
      ) : null}

      <div className="course-card-content">
        <span className="course-card-category">
          {mathGrade ? `Klasa ${mathGrade}` : course.category}
        </span>

        <h2>{course.title}</h2>

        {course.description && (
          <p>{course.description}</p>
        )}
      </div>

      <div className="course-card-arrow">
        →
      </div>
    </article>
  );
}
