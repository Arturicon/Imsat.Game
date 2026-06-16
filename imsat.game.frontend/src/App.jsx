import React, { useEffect, useState } from "react";
import { useAuth } from "react-oidc-context";
import Games from "./pages/Games"
import { Link, Outlet } from "react-router-dom";
import ListGroup from 'react-bootstrap/ListGroup';
import {getAccessToken } from './scripts.js';


function App(props) {
    const auth = useAuth();
    useEffect(()=>{
        if(auth.isAuthenticated){
            const token = getAccessToken(auth); 
            console.log(token);
        }
    },[auth.isAuthenticated])

    switch (auth.activeNavigator) {
        case "signinSilent":
            return <div>Signing you in...</div>;
        case "signoutRedirect":
            return <div>Signing you out...</div>;
    }

    if (auth.isLoading) {
        return <div>Loading...</div>;
    }

    if (auth.error) {
        return <div>Oops... {auth.error.message}</div>;
    }


    if (auth.isAuthenticated) {
        return (
            <div>
                <ListGroup horizontal>
                    <ListGroup.Item><a href="ru.sintez-at.czt://">Test ru.sintez-at.czt://</a></ListGroup.Item>
                    <ListGroup.Item><Link to={`/`}>Администрирование</Link></ListGroup.Item>
                    <ListGroup.Item><Link to={`participation`}>Участие</Link></ListGroup.Item>
                </ListGroup>

                <div id="detail">
                    <Outlet />
                </div>

                <button onClick={() => void auth.removeUser()}>Log out</button>
            </div>
        );


    }
        return <button onClick={() => void auth.signinRedirect()}>Log in</button>;
}
export default App;


