export interface Member {
  id: number;
  memberCode: string;
  fullName: string;
  fatherName: string;
  motherName: string;
  nationalId: string;
  phone: string;
  address: string;
  upazila: string;
  district: string;
  dateOfBirth: string;
  gender: 'Male' | 'Female' | 'Other';
  status: 'Active' | 'Inactive' | 'Blacklisted';
  groupId: number | null;
  centerId: number | null;
  joinDate: string;
}

export interface RegisterMemberRequest {
  fullName: string;
  fatherName: string;
  motherName: string;
  nationalId: string;
  phone: string;
  address: string;
  upazila: string;
  district: string;
  dateOfBirth: string;
  gender: string;
  groupId: number | null;
  centerId: number | null;
}

export const DISTRICTS_BD = [
  'Dhaka', 'Chittagong', 'Sylhet', 'Rajshahi', 'Khulna',
  'Barisal', 'Rangpur', 'Mymensingh', 'Comilla', 'Noakhali',
  'Gazipur', 'Narayanganj', 'Tangail', 'Faridpur', 'Jessore',
  'Bogra', 'Dinajpur', 'Pabna', 'Sirajganj', 'Narsingdi',
];
