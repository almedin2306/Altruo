import {Component, inject} from '@angular/core';
import {FormBuilder, FormGroup, Validators}from '@angular/forms';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  private _formBuilder=inject(FormBuilder);

  loginForm=this._formBuilder.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]],
  })

  submit()
  {
    if(this.loginForm.valid) {
      console.log(this.loginForm.value);
    }

  }




}
