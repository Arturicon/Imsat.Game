import { createRoot } from 'react-dom/client'
import App from './App.jsx'
import './index.css'
import { AuthProvider } from "react-oidc-context";
import React from 'react';
import {ProSidebarProvider} from "react-pro-sidebar";
import ReactDOM from 'react-dom';
import Games from './pages/Games.jsx';
import Participation from './pages/Participation.jsx';
import { createBrowserRouter, RouterProvider} from "react-router-dom";


const oidcConfig = {
    //authority: "https://keycloak.rd.cloud.blackreign.io/auth/realms/asubim",
    authority: "http://localhost:8080/realms/asubim",
    client_id: "frontend-ekptd",
    audience:"frontend-ekptd",
    redirect_uri: window.location.origin,
    automaticSilentRenew: true, //this for access token auto updating
    silent_redirect_uri: window.location.origin + "/silent-renew.html", //not entirely clear whether this is necessary for token updating
    onSigninCallback: (history) => {   //this for cleaning url from useless for user information after redirection 
        window.history.replaceState({}, document.title, window.location.pathname)
    },
};

const host_url = "http://localhost:5174";

const router = createBrowserRouter([
    {
        path: "/",
        element: <App />,
        children: [
            {
                path: "/",
                element: <Games host={host_url} />,
            },
            {
                path: "participation",
                element: <Participation host={host_url} />,
            },
        ],
    },
]);

createRoot(document.getElementById('root')).render(
    <AuthProvider {...oidcConfig}>
        <ProSidebarProvider>
            <RouterProvider router={router} />
        </ProSidebarProvider>
    </AuthProvider>,
)
