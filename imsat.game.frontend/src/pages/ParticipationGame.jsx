import Card from 'react-bootstrap/Card';
import 'bootstrap/dist/css/bootstrap.min.css';
import { useState, useEffect, useRef } from 'react'
import { useAuth } from "react-oidc-context";
import Button from 'react-bootstrap/Button';
import React from 'react';
import { formatDateToReadable, translatePhase } from '../scripts.js';
import { getAccessToken } from '../scripts.js';

const ParticipationGame = (props) => {
    const [data, setData] = useState(null);
    // const memberId = useRef("");
    const fileId = useRef("");
    const auth = useAuth(); 


    const launchGameInUngred = () => {
        const launchLink = document.createElement("a");
        launchLink.setAttribute('href', `ru.sintez-at.czt://?fileId=${fileId.current}`);
        launchLink.click();
        launchLink.remove();
    }


    useEffect(() => {
        const token = getAccessToken(auth); 
        fetch(`${props.host}/api/editor/get-game?gameId=${props.id}`, { headers: { "Authorization": token } })
            .then(resp => {
                if (!resp.ok)
                    throw new Error(`${resp.statusText}`);
                return resp.json();
            })
            .then(body => {
                setData(body);
                // memberId.current = body.members.find(x => x.user.userId === auth.user.profile.sub).id;
                fileId.current = body.members.find(x => x.user.userId === auth.user.profile.sub).file.id;
            })
            .catch(err => {
                console.log(err.toString());
            })
    }, [props.vtdId])

    return <>
        {data ?
            <Card style={{ width: '18rem' }}>
                <Card.Body>
                    <Card.Title>{data.name}</Card.Title>
                    <Card.Subtitle className="mb-2 text-muted"><b>Время:</b> {formatDateToReadable(data.creationTime)}</Card.Subtitle>
                    <Card.Subtitle className="mb-2 text-muted"><b>Этап:</b> {translatePhase(data.phase)}</Card.Subtitle>
                    <Card.Subtitle className="mb-2 text-muted"><b>Статус:</b> {data.active ? "Открыто" : "Закрыто"}</Card.Subtitle>
                    <Button onClick={launchGameInUngred} disabled={!data.active}>Начать игру</Button>
                </Card.Body>
            </Card >
            : null}
    </>
}

export default ParticipationGame;
