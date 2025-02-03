import {inject, Injectable} from '@angular/core';
import {HttpClient} from '@angular/common/http';
import {MyConfig} from '../my-config';


export interface RegisterVolunteerResponse {
  Id:number;
  Email:string;
  Token:string;
}

export interface RegisterVolunteerRequest{
  Email:string;
  Password:string;
  PhoneNumber:string;
  RoleId:number;
  ProfilePicture?:string;
  FirstName:string;
  LastName:string;
  City:string;
  Country:string;
  DateOfBirth:string;
  Gender:string;
}

export interface LoginVolunteerRequest{
  Email:string;
  Password:string;
}

export interface LoginVolunteerResponse{
  Id:number;
  Email:string;
  Token:string;
}



@Injectable({
  providedIn: 'root'
})
export class AccountService {
  private http=inject(HttpClient);
  baseUrl=`${MyConfig.api_address}/api/Account/`;




  login(model:any){
    return this.http.post(this.baseUrl+"login", model);
  }

  register(model:any){
    return this.http.post(this.baseUrl+"register/volunteer", model);
  }



}
