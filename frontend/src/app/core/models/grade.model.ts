export interface Grade {
  id: number;
  studentId: number;
  studentName: string;
  subjectId: number;
  subjectName: string;
  examType: string;
  score: number; // TotalScore from backend
}
