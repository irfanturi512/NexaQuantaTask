import * as React from 'react';
import { RouteComponentProps } from 'react-router';
import { Link, NavLink } from 'react-router-dom';
import { ProductData } from './FetchProduct';

interface AddProductDataState {
    title: string;
    loading: boolean;
    prodListData: ProductData;
}

export class AddProduct extends React.Component<RouteComponentProps<{}>, AddProductDataState> {
    constructor(props) {
        super(props);

        this.state = { title: "", loading: true, prodListData: new ProductData };



        var prodid = this.props.match.params["prodid"];

        // This will set state for Edit Product
        if (prodid > 0) {
            fetch('api/Product/Details/' + prodid, {
    headers: {
        'Authorization': `Bearer ${localStorage.getItem('jwtToken')}` // Add Authorization header with token
    }
})
                .then(response => response.json() as Promise<ProductData>)
                .then(data => {
                    this.setState({ title: "Edit", loading: false, prodListData: data });
                });
        }

        // This will set state for Add Product
        else {
            this.state = { title: "Create", loading: false, prodListData: new ProductData };
        }

        // This binding is necessary to make "this" work in the callback
        this.handleSave = this.handleSave.bind(this);
        this.handleCancel = this.handleCancel.bind(this);
    }

    public render() {
        let contents = this.state.loading
            ? <p><em>Loading...</em></p>
            : this.renderCreateForm();

        return <div>
            <h1>{this.state.title}</h1>
            <h3>Product</h3>
            <hr />
            {contents}
        </div>;
    }

    // This will handle the submit form event.
    private handleSave(event) {
        event.preventDefault();
        const data = new FormData(event.target);

        // PUT request for Edit Product.
        if (this.state.prodListData.productId) {
            fetch('api/Product/Edit', {
                headers: {
        'Authorization': `Bearer ${localStorage.getItem('jwtToken')}` // Add Authorization header with token
    },
                method: 'PUT',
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
          // Extract and return JSON error from ModelState
        return response.json().then(errors => {
            const messages = Object.values(errors)
                .reduce((acc, val) => acc.concat(val), [])
                .join("\n");

            alert("Validation failed:\n" + messages);

            return Promise.reject('Validation error');
        });
        }

        })
                .then((responseJson) => {
                    this.props.history.push("/fetchProduct");
                })
        }

        // POST request for Add Product.
        else {
            fetch('api/Product/Create', {
                headers: {
        'Authorization': `Bearer ${localStorage.getItem('jwtToken')}` // Add Authorization header with token
    },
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
          // Extract and return JSON error from ModelState
        return response.json().then(errors => {
            const messages = Object.values(errors)
                .reduce((acc, val) => acc.concat(val), [])
                .join("\n");

            alert("Validation failed:\n" + messages);

            return Promise.reject('Validation error');
        });
        }

        })
                .then((responseJson) => {
                    this.props.history.push("/fetchProduct");
                })
        }

    }

    // This will handle Cancel button click event.
    private handleCancel(e) {
        e.preventDefault();
        this.props.history.push("/fetchProduct");
    }

    // Returns the HTML Form to the render() method.
    private renderCreateForm() {
        return (
            <form onSubmit={this.handleSave} >
                <div className="form-group row" >
                    <input type="hidden" name="ProductId" value={this.state.prodListData.productId} />
                </div>
                <div className="form-group row" >
                    <label className=" control-label col-md-12" htmlFor="Name">Name</label>
                    <div className="col-md-4">
                        <input className="form-control" type="text" name="name" defaultValue={this.state.prodListData.name} required />
                    </div>
                </div >
                <div className="form-group row">
                    <label className="control-label col-md-12" htmlFor="Price">Price</label>
                    <div className="col-md-4">
                        <input className="form-control" type="text" name="Price" defaultValue={this.state.prodListData.price} required />
                    </div>
                </div >
                <div className="form-group row">
                    <label className="control-label col-md-12" htmlFor="Quantity">Quantity</label>
                    <div className="col-md-4">
                        <input className="form-control" type="text" name="Quantity" defaultValue={this.state.prodListData.quantity} required />
                    </div>
                </div>
       
                <div className="form-group">
                    <button type="submit" className="btn btn-default">Save</button>
                    <button className="btn" onClick={this.handleCancel}>Cancel</button>
                </div >
            </form >
        )
    }
}