export interface RegisterVolunteerRequest {
  email: string;
  password: string;
  phoneNumber: string;
  roleId:number;
  profilePicture?:string;
  firstName:string;
  lastName:string;
  city:string;
  country:string;
  dateOfBirth:string;
  gender:string;

}
