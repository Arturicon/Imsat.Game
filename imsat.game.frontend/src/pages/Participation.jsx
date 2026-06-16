import { useAuth } from "react-oidc-context";
import React from 'react';
import { useState, useEffect } from 'react'
import SideBar from './Sidebar.jsx';
import  ParticipationGame  from "./ParticipationGame.jsx";
import Spinner from 'react-bootstrap/Spinner';
import { getAccessToken } from '../scripts.js';

const Participation = (props) => {
    const auth = useAuth(); 
    const [games, setGames] = useState([])
    const [gameId, setGameId] = useState("");
    const [gamePage, setGamePage] = useState(false);
    const [loading, setLoading] = useState(false);

    useEffect(() => {
        getGamesParticipation();
    }, [auth.isAuthenticated]);


    function openGameCallback(gameId) {
        setGamePage(true);
        setGameId(gameId);
    }


    async function getGamesParticipation() {
        if (!auth.isAuthenticated) return;

        setLoading(true);
        try {
            const userId = auth.user.profile.sub; 
            const token = getAccessToken(auth); 
            const resp = await fetch(`${props.host}/api/editor/get-participations?userId=${userId}`, {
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
            const games = data.map((x) => ({
                path: `/game${x.id}`,
                id: x.id,
                //element: <Game name={x.name} phase={x.phase} host={props.host} id={x.vtdId} members={x.members} users={users} />,
                name: x.name
            }));
            setGames(games);
        }
        catch (err) {
            console.log(err.toString());
        }
        finally {
            setLoading(false);
        }
    }


    return (
        <>
            <div style={{ display: 'flex' }}>
                <SideBar pages={games} openGameCallback={openGameCallback} isBtn={false} />
                <div style={{ marginLeft: '20px' }}>
                    {gamePage ? < ParticipationGame id={gameId} host={props.host} /> : null}  
                </div>
                {loading && (
                    <div className="mt-3">
                        <Spinner animation="border" role="status">
                            <span className="visually-hidden">Loading...</span>
                        </Spinner>
                    </div>
                )}
            </div>
        </>
    )
}

export default Participation;
