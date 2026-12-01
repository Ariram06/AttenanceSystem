// Student response from backend
export interface Student {
  studentId: number;
  studentName: string;
  email: string;
  phone: string | null;
  departmentId: number;
  departmentName: string | null;
}

// Data sent when creating a student
export interface CreateStudent {
  studentName: string;
  email: string;
  phone: string | null;
  departmentId: number;
}

// Data sent when updating a student
export interface UpdateStudent {
  studentName: string;
  email: string;
  phone: string | null;
  departmentId: number;
}