
export interface Subject {
  subjectId: number;
  subjectName: string;
  subjectCode: string;
  departmentId: number;
  departmentName: string | null;
}

export interface CreateSubject {
  subjectName: string;
  subjectCode: string;
  departmentId: number;
}

export interface UpdateSubject {
  subjectName: string;
  subjectCode: string;
  departmentId: number;
}
