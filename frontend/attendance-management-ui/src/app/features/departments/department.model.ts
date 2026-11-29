export interface Department {
  departmentId: number;
  departmentName: string;
  description: string | null;
}

export interface CreateDepartment {
  departmentName: string;
  description: string | null;
}

export interface UpdateDepartment {
  departmentName: string;
  description: string | null;
}