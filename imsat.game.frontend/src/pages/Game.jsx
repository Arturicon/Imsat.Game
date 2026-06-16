import { useState, useEffect, useRef } from 'react'
import React from 'react';
import ListGroup from 'react-bootstrap/ListGroup';
import Button from 'react-bootstrap/Button';
import { useAuth } from "react-oidc-context";
import Member from './Member';
import Card from 'react-bootstrap/Card';
import { formatDateToReadable, translatePhase, getAccessToken } from '../scripts.js';


export const Game = (props) => {
    const [data, setData] = useState(null);
    const [status, setStatus] = useState(null); //status и не должен испольоваться все ок
    const indexRef = useRef(0);

    const auth = useAuth();


    useEffect(() => {
         loadGameFromServer();
    }, [props.id])


    const loadGameFromServer = () => {
        const token = getAccessToken(auth);  
        fetch(`${props.host}/api/editor/get-game?gameId=${props.id}`, { headers: { "Authorization": token } })
            .then(resp => {
                if (!resp.ok)
                    throw new Error(`${resp.statusText}`);
                return resp.json();
            })
            .then(body => {
                showGame(body);
            })
            .catch(err => {
                console.log(err.toString());
            })
    }


    const launchAdminPanel = () => {
        const launchLink = document.createElement("a");
        launchLink.setAttribute('href', `ru.sintez-at.czt://panel?gameId=${props.id}&phase=${data.phase}`);
        launchLink.click();
        launchLink.remove();
    }

    const openAccessToGame = async () => {
        props.loadingCallBack(true);
        try {
            const token = getAccessToken(auth); 
            var resp = await fetch(`${props.host}/api/editor/set-game-access?gameId=${props.id}&active=${true}`,
                {
                    method: 'PUT',
                    headers: { "Authorization": token }
                });
            if (!resp.ok){
                console.log("openAccessToGame error");
                return;
            }
            data.active = true;
            setStatus(data.active);
        } catch(e) {
            console.log(e);
        }
        finally {
            props.loadingCallBack(false);
        }
        
        
    }

    const closeAccessToGame = async () => {
        props.loadingCallBack(true);
        try {
            const token = getAccessToken(auth); 
            var resp = await fetch(`${props.host}/api/editor/set-game-access?gameId=${props.id}&active=${false}`,
                {
                    method: 'PUT',
                    headers: { "Authorization": token }
                });
            if (!resp.ok){
                console.log("openAccessToGame error");
                return;    
            }
            data.active = false;
            setStatus(data.active);
        } catch (e) {
            console.log(e);
        }
        finally {
            props.loadingCallBack(false);
        }
    }

    async function deleteGameHandler() {
        const token = getAccessToken(auth); 
        var resp = await fetch(`${props.host}/api/editor/delete-game?gameId=${props.id}`,
            {
                method: 'POST',
                headers: { "Authorization": token }
            });
        if (!resp.ok) {
            console.log("deleteGameHandler error");
            return;
        }
        props.deleteGameCallback();
    }

    async function archiveGameHandler() {
        const token = getAccessToken(auth);
        var resp = await fetch(`${props.host}/api/editor/archive-game?gameId=${props.id}`,
            {
                method: 'PUT',
                headers: { "Authorization": token }
            });
        if (!resp.ok) {
            console.log("archiveGameHandler error");
            return;
        }
        props.deleteGameCallback();
    }

    async function downloadFile(){
        const token = getAccessToken(auth);
        const resp = await fetch(`${props.host}/api/editor/file-link?gameId=${props.id}`, {
                method: 'GET',
                headers: {
                    "Authorization": token
                },
            });

            if (!resp.ok) {
                var message = await resp.text();
                throw new Error(`${resp.statusText}: ${message}`);
            }

            const {name, url} = await resp.json();
            downloadFile_tempLink(url, name);
    }



    function downloadFile_tempLink(url, fileName){
        const link = document.createElement('a');
        link.href = url;
        link.download = fileName || 'file';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    }
    function showGame(body) {
        setData(body);
        indexRef.current = 0;
        body.members.forEach((x) => {
            indexRef.current = indexRef.current + 1;
            x.index = indexRef.current;
        });
    }
    return <>
        {data ?
            <Card>
                <Card.Header as="h5">{data.name}</Card.Header>
                <Card.Body>
                    <Card.Text> Дата: {formatDateToReadable(data.creationTime)}</Card.Text>
                    <Card.Text> Этап: {translatePhase(data.phase)}</Card.Text>
                    <Card.Text> Статус: {data.active? "Открыто": "Закрыто"}</Card.Text>
                    <fieldset className="border pt-0 pb-3 px-3 rounded">  
                        <legend className="float-none w-auto px-2 fs-6 fw-bold text-secondary text-uppercase mb-0">
                            Команды
                        </legend>
                        <div>
                            <ListGroup as="div" variant="flush" className="p-0 m-0">
                                {data.members.map((member, i) =>
                                (
                                    <ListGroup.Item key={member.index} className="border-0 px-0">
                                        <Card.Text ><b>{i+1}.</b>  <b>Команда:</b> {member.name}.   <b>Пользователь:</b> {member.user.username}</Card.Text>
                                    </ListGroup.Item>
                                ))}
                            </ListGroup>
                        </div>
                        
                    </fieldset>
                    <Button className="m-1" onClick={launchAdminPanel}>Запуск админ панели</Button>
                    <Button className="m-1" onClick={openAccessToGame} disabled={data.active}>Открыть доступ</Button>
                    <Button className="m-1" onClick={closeAccessToGame} disabled={!data.active}>Закрыть доступ</Button>
                    <Button className="m-1" onClick={props.copyGameCallback}>Копировать</Button>
                    <Button className="m-1" onClick={deleteGameHandler}>Удалить</Button>
                    <Button className="m-1" onClick={archiveGameHandler}>Архивировать</Button>
                    <Button className="m-1" onClick={downloadFile}>Скачать</Button>
                </Card.Body>
            </Card>
            : null}
    </>

}
export default Game;





