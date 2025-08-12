import * as React from 'react';
import { RouteComponentProps } from 'react-router';
import { Link, NavLink } from 'react-router-dom';

interface FetchProductDataState {
    prodList: ProductData[];
    loading: boolean;
    searchTerm: string;
}

export class FetchProduct extends React.Component<RouteComponentProps<{}>, FetchProductDataState> {
    constructor() {
        super();
      this.state = { prodList: [], loading: true, searchTerm: "" };
         const token = localStorage.getItem('jwtToken');

     //   fetch('api/Product/Index')
       //     .then(response => response.json() as Promise<ProductData[]>)
         //   .then(data => {
              //  this.setState({ prodList: data, loading: false });
           /// });

     

fetch('api/Product/Index', {
    headers: {
        'Authorization': `Bearer ${localStorage.getItem('jwtToken')}` // Add Authorization header with token
    }
})
    .then(response => {
        if (response.status === 401) {
            // Handle Unauthorized response here
           // alert('Unauthorized access. Please log in.');
            // Optionally, redirect to login page or handle logout
            //window.location.href = 'Account/login';  // For example
             this.props.history.push("/login");
            return Promise.reject('Unauthorized'); // Manually reject the promise
        }
        return response.json(); // If not 401, proceed with parsing JSON
    })
    .then((data: ProductData[]) => {
        this.setState({ prodList: data, loading: false });
    })
    .catch(error => {
        if (error !== 'Unauthorized') {
            console.error('An error occurred:', error);
        }
    });

       // This binding is necessary to make "this" work in the callback
        this.handleDelete = this.handleDelete.bind(this);
        this.handleEdit = this.handleEdit.bind(this);

    }

    public render() {
        let filteredList = this.state.prodList.filter(prod =>
    prod.name.toLowerCase().includes(this.state.searchTerm.toLowerCase())
);
        let contents = this.state.loading
            ? <p><em>Loading...</em></p>
            : this.renderProductTable(filteredList);

        return <div>
            <h1>Product Data</h1>
            <p>This component demonstrates fetching Product data from the server.</p>
            <p>
                <Link to="/addProduct">Create New</Link>
                 <input
        type="text"
        placeholder="Search by name"
        value={this.state.searchTerm}
        onChange={this.handleSearchChange}
        className="form-control"
        style={{ width: "300px", marginBottom: "10px" }}
    />
            </p>
            {contents}
        </div>;
    }

    // Handle Delete request for an Product
    private handleDelete(id: number) {
        if (!confirm("Do you want to delete Product with Id: " + id))
            return;
        else {
            fetch('api/Product/Delete/' + id, {
                headers: {
        'Authorization': `Bearer ${localStorage.getItem('jwtToken')}` // Add Authorization header with token
    },
                method: 'delete'
            }).then(data => {
                this.setState(
                    {
                        prodList: this.state.prodList.filter((rec) => {
                            return (rec.productId != id);
                        })
                    });
            });
        }
    }

    private handleEdit(id: number) {
        this.props.history.push("/Product/edit/" + id);
    }

          private handleSearchChange = (event: React.ChangeEvent<HTMLInputElement>) => {
    this.setState({ searchTerm: event.target.value });
};

    // Returns the HTML table to the render() method.
    private renderProductTable(prodList: ProductData[]) {
        return <table className='table'>
            <thead>
                <tr>
                    <th></th>
                    <th>ProductId</th>
                    <th>Name</th>
                    <th>Price</th>
                    <th>Quantity</th>
                </tr>
            </thead>
            <tbody>
                {prodList.map(prod =>
                    <tr key={prod.productId}>
                        <td></td>
                        <td>{prod.productId}</td>
                        <td>{prod.name}</td>
                        <td>{prod.price}</td>
                        <td>{prod.quantity}</td>
                        <td>
                            <a className="action" onClick={(id) => this.handleEdit(prod.productId)}>Edit</a>  |
                            <a className="action" onClick={(id) => this.handleDelete(prod.productId)}>Delete</a>
                        </td>
                    </tr>
                )}
            </tbody>
        </table>;
    }
}

export class ProductData {
    productId: number = 0;
    name: string = "";
    price: string = "";
    quantity: string = "";
} 