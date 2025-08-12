import * as React from 'react';
import { RouteComponentProps } from 'react-router';
import { ProductData } from './FetchProduct';

interface HomeState {
    selectedFile: File | null;
      prodList: ProductData[];
}

export class Home extends React.Component<RouteComponentProps<{}>, HomeState> {
    constructor(props: RouteComponentProps<{}>) {
        super(props);
        this.state = {
            selectedFile: null,prodList: []
        };
        this.handleFileChange = this.handleFileChange.bind(this);
        this.handleUpload = this.handleUpload.bind(this);
    }

    private handleFileChange(event: React.ChangeEvent<HTMLInputElement>) {
        if (event.target.files && event.target.files.length > 0) {
            this.setState({ selectedFile: event.target.files[0] });
        }
    }

    private handleUpload() {
        const { selectedFile } = this.state;
        if (!selectedFile) {
            alert('Please select a CSV file first.');
            return;
        }

        const formData = new FormData();
        formData.append('csvFile', selectedFile);

        fetch('api/Home/uploadcsv', {
            method: 'POST',
            headers: {
                'Authorization': `Bearer ${localStorage.getItem('jwtToken')!}`
            },
            body: formData
        })
            .then(response => {
                if (response.status === 401) {
                    this.props.history.push("/login");
                    return Promise.reject('Unauthorized');
                }
                return response.json(); // Or response.json() depending on server response
            })
            .then((data: ProductData[]) => {
        this.setState({ prodList: data });
       
    }
                //result => {
                //alert('File uploaded and parsed successfully.');
                //console.log(result);
                //this.renderProductTable(filteredList);
            //}
            )
            .catch(error => {
                if (error !== 'Unauthorized') {
                    console.error('Upload error:', error);
                }
            });
    }

    public render() {
        let contents = this.state.prodList.length==0?<p></p>: this.renderProductTable(this.state.prodList);
        return ( 
            <div>
                <h1>Hello, world!</h1>

                <div className="form-group">
                    <input type="file" accept=".csv" onChange={this.handleFileChange} />
                    <button className="btn btn-primary" onClick={this.handleUpload}>Upload CSV</button>
                </div>
                        {contents}
            </div>
        );
    }

   private renderProductTable(prodList: ProductData[]) {
    return (
        <table className='table'>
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
                {prodList.map(product => (
                    <tr key={product.productId}>
                        <td></td>
                        <td>{product.productId}</td>
                        <td>{product.name}</td>
                        <td>{product.price}</td>
                        <td>{product.quantity}</td>
                        
                    </tr>
                ))}
            </tbody>
        </table>
    );
}

}
