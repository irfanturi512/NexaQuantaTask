import * as React from 'react';
import { Route } from 'react-router-dom';
import { Layout } from './components/Layout';
import { Home } from './components/Home';
import { FetchProduct } from './components/FetchProduct';
import { AddProduct } from './components/AddProduct';
import { Login } from './components/login';

export const routes =
<Layout>

    <Route exact path='/' component={Home} />
    <Route  path='/fetchProduct' component={FetchProduct} />
    <Route path='/addProduct' component={AddProduct} />
    <Route path='/Product/edit/:prodid' component={AddProduct} />
    <Route exact path='/login' component={Login} />
</Layout>