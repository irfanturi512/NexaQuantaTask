import * as React from 'react';
import { RouteComponentProps } from 'react-router';
//import { Link, NavLink } from 'react-router-dom';
import { ProductData } from './FetchProduct';

interface LoginState {
    usrdata: UserData;
   
}


export class Login extends React.Component<RouteComponentProps<{}>, LoginState> {
    constructor(props) {
        super(props);

        this.state = {   usrdata: new UserData };

        // This will set state for Edit Product
     
           

        // This binding is necessary to make "this" work in the callback
        this.handleSave = this.handleSave.bind(this);
        //this.handleCancel = this.handleCancel.bind(this);
    }

    public render() {
        let contents = this.renderCreateForm();
        return <div>
           
            <h3>Product</h3>
            <hr />
            {contents}
        </div>;
    }

    // This will handle the submit form event.
    private handleSave(event) {
        event.preventDefault();
        const data = new FormData(event.target);

      
            fetch('api/Account/Authenticate', {
                method: 'POST',
                body: data,

            }).then(response => {
        if (response.status === 401) {
            // Handle Unauthorized response here
           // alert('Unauthorized access. Please log in.');
            // Optionally, redirect to login page or handle logout
            //window.location.href = 'Account/login';  // For example
             this.props.history.push("/login");
            return Promise.reject('Unauthorized'); // Manually reject the promise
        }
        if(response.ok){
        return response.json(); // If not 401, proceed with parsing JSON
        }
        else{
            alert("Invalid Username or password");

            return Promise.reject('Validation error');
        }

        })
                .then((responseJson) => {
                   
            localStorage.setItem('jwtToken', responseJson.jwtToken);
                    this.props.history.push("/fetchProduct");
                })
        }

        
    

   

    // Returns the HTML Form to the render() method.
    private renderCreateForm() {
        return (
            <form onSubmit={this.handleSave}>
              
                <div className="form-group row">
                    <label className=" control-label col-md-12" htmlFor="email">Email</label>
                    <div className="col-md-4">
                        <input className="form-control" type="text" name="email" defaultValue={this.state.usrdata.email} required />
                    </div>
                </div>

                 <div className="form-group row">
                    <label className=" control-label col-md-12" htmlFor="password">Password</label>
                    <div className="col-md-4">
                        <input className="form-control" type="password" name="password" defaultValue={this.state.usrdata.password} required />
                    </div>
                </div>
              
                  
                <div className="form-group">
                    <button type="submit" className="btn btn-default">Login</button>
                </div>
            </form>
        )
    }
}

export class  UserData {
    email: string="";
    password: string="";
    token:string="";
}