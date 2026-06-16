import SideBar from './Sidebar.jsx';
import { useState, useEffect, useRef } from 'react'
import 'bootstrap/dist/css/bootstrap.min.css';
import { GameCreation } from "./GameCreation.jsx";
import { Game } from "./Game.jsx";
import { useAuth } from "react-oidc-context";
import React from 'react';
import Spinner from 'react-bootstrap/Spinner';
import { getAccessToken } from '../scripts.js';

const Games = (props) => {
    const auth = useAuth(); 
    const [games, setGames] = useState([])
    const [archive, setArchive] = useState(false)
    const [gameId, setGameId] = useState("");
    const [gameCreation, setGameCreation] = useState(false);
    const [gameCopy, setGameCopy] = useState(false);
    const [gamePage, setGamePage] = useState(false);
    const [loading, setLoading] = useState(false);


    useEffect(() => {
        getGames();

    }, [auth.isAuthenticated, archive]); 


    async function getGames() {
        if (!auth.isAuthenticated) return;  
        setLoading(true);
        try {
            const userId = auth.user.profile.sub; 
            const token = getAccessToken(auth);  
            const resp = await fetch(`${props.host}/api/editor/get-games-info?userId=${userId}&archiveInclude=${!archive}`, {
                method: 'GET',
                headers: {
                    "Authorization": token
                },
            });

            if (!resp.ok) {
                var message = await resp.text();
                throw new Error(`${resp.statusText}: ${message}`);
            }

            const data = await resp.json();
            const pages = data.map((x) => ({
                path: `/game${x.id}`,
                id: x.id,
                //element: <Game name={x.name} phase={x.phase} host={props.host} id={x.vtdId} members={x.members} users={users} />,
                name: x.name
            }));
            console.log('getGames')
            setGames(pages);
        }
        catch (err) {
            console.log(err.toString());
        }
        finally {
            setLoading(false);
        }
    }


    function componentVisbleControl(game, creation, copy) {
        setGamePage(game);
        setGameCreation(creation);
        setGameCopy(copy);
    }


    function openGameCallback(gameId) {
        componentVisbleControl(true, false, false)
        setGameId(gameId);
    }

    async function openGameAfterCreationCallback(gameId) {
        await getGames()
        componentVisbleControl(true, false, false)
        setGameId(gameId);
    }

    async function deleteGameCallback() {
        await getGames()
        componentVisbleControl(false, false, false)
    }


    return (
        <>
            <div>
                <div style={{ display: 'flex' }}>
                    <SideBar pages={games} createGameHandler={() => componentVisbleControl(false, true, false)}
                        openGameCallback={openGameCallback}
                        isBtn={true}
                        archiveCallback={setArchive} />
                    <div style={{ marginLeft: '20px' }}>
                        {gameCreation ? < GameCreation host={props.host} openGameCallback={openGameAfterCreationCallback} /> : null}
                        {gameCopy ? < GameCreation host={props.host} id={gameId} openGameCallback={openGameAfterCreationCallback} /> : null}
                        {gamePage ? < Game id={gameId} host={props.host}
                            copyGameCallback={() => componentVisbleControl(false, false, true)}
                            deleteGameCallback={deleteGameCallback}
                            loadingCallBack={setLoading}
                        />: null}
                    </div>
                    {loading && (
                        <div className="mt-3">
                            <Spinner animation="border" role="status">
                                <span className="visually-hidden">Loading...</span>
                            </Spinner>
                        </div>
                    )}
                </div>
            </div>

         
        </>
    );
}

export default Games;
