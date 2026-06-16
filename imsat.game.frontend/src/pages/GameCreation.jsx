import { useState, useEffect, useRef } from 'react'
import React from 'react';
import Form from 'react-bootstrap/Form';
import Row from 'react-bootstrap/Row';
import ButtonGroup from 'react-bootstrap/ButtonGroup';
import ListGroup from 'react-bootstrap/ListGroup';
import Button from 'react-bootstrap/Button';
import { useAuth } from "react-oidc-context";
import Member from './Member';
import {  getAccessToken } from '../scripts.js';

export const GameCreation = (props) => {
    const auth = useAuth();

    const [name, setName] = useState("");
    const [members, setMembers] = useState([]);
    const [chosenMember, setChosenMember] = useState(null)
    const indexRef = useRef(0);
    const fileRef = useRef();

    const [phase, setPhase] = useState("First");



    useEffect(() => {
        loadGameFromServer();
    }, [props.id])


    const loadGameFromServer = () => {
        if (!props.vtdId) return;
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

    function showGame(body) {
        indexRef.current = 0;
        body.value.members.forEach((x) => {
            indexRef.current = indexRef.current + 1;
            x.index = indexRef.current;
        });
        setName(body.value.name);
        setMembers(body.value.members);
        setPhase(body.value.phase);
    }

    async function getUsers() {
        try{
        if (!auth.isAuthenticated) return; 
        const groups = '/ЦНИИ "Подвал"'; //auth.user.profile.userGroup.join('|');  !!!!!!!!!!!!!
        const token = getAccessToken(auth);  
        let path = `${props.host}/api/editor/get-users?groups=${encodeURIComponent(groups)}`
        var resp = await fetch(path, { method: "GET", headers: { "Authorization": token } });
        return resp;
        }catch(error){
            console.assert(error);
        }

    }



    const createMember = () => {
        indexRef.current = indexRef.current + 1;
        setMembers([...members, { index: indexRef.current, user: {} }]);
    }

    function deleteMember() {
        setMembers(members.filter(a => a.index != chosenMember));
    }

    const chooseMember = (index) => {
        setChosenMember(index);
    };



    const saveGame = async() => {
        event.preventDefault()
        var id = await sendGameToServer();
        props.openGameCallback(id);
    }

    const sendGameToServer = async() => {
        try{
        const membersJson = JSON.stringify(members)
        const formData = new FormData();
        formData.append("Name", name);
        formData.append("File", fileRef.current.files[0]);
        formData.append("Phase", phase);
        formData.append("MembersJson", membersJson);
        formData.append("OwnerId", auth.user.profile.sub);
        const token = getAccessToken(auth);  
        let resp = await fetch(`${props.host}/api/editor/create-game`, {
            method: 'POST',
            headers: {
                "Authorization": token,
            },
            body: formData
        });
        if (!resp.ok)
            throw new Error(`${resp.statusText}`);
        return resp.json();
        }
        catch(e){
            console.log(e)
        }
        
    }



    function handleMemberNameUpdate(index, name) {
        let item = members.find(x => x.index == index);
        if (!item) return;
        item.name = name;
    }

    function handleMemberUserUpdate(index, user) {
        let item = members.find(x => x.index == index);
        item.user.userName = user.username;
        item.user.userId = user.id;
    }
    function handleChangePhase(event) {
        setPhase(event.target.value);
    }

    function handleChangeName(event) {
        setName(event.target.value);
    }


    return <>
        <Form id="creationForm" onSubmit={saveGame}>
            <Form.Group as={Row} className="mb-3" >
                <Form.Label>Название: </Form.Label>
                <Form.Control required type="text" placeholder="Название игры" defaultValue={name} onChange={handleChangeName} />
            </Form.Group>
            <Form.Group as={Row} className="mb-3">
                <Form.Label>Этап: </Form.Label>
                <Form.Select onChange={handleChangePhase} value={phase}>
                    <option value='First'>Первый</option>
                    <option value='Second'>Второй</option>
                    <option value='Third'>Третий</option>
                </Form.Select>
            </Form.Group>
            <Form.Group as={Row} className="mb-3">
                <Form.Label>Шаблон: </Form.Label>
                <Form.Control required type="file" ref={fileRef} />
            </Form.Group>
            <Form.Group as={Row} className="mb-3">
                <ButtonGroup aria-label="Basic example">
                    <Button variant="success" onClick={createMember}>+</Button>
                    <Button variant="danger" onClick={deleteMember}>-</Button>
                </ButtonGroup>
                  {/* Сообщение об ошибке, если список пуст */}
    {members.length === 0 && (
        <div className="text-danger mt-2 mb-2">
            ⚠️ Добавьте хотя бы одного участника
        </div>
    )}
                <ListGroup as="ol" numbered>
                    {members.map(member => (
                        <ListGroup.Item key={member.index} onClick={() => chooseMember(member.index)} >
                            <Member name={member.name} index={member.index} user={member.user}
                                onUserUpdate={handleMemberUserUpdate} onNameUpdate={handleMemberNameUpdate} onGetAllUsers={getUsers}>
                            </Member>
                        </ListGroup.Item>
                    ))}
                </ListGroup>
            </Form.Group>
            <Button type="submit" variant="primary">Сохранить игру</Button>
            {/* <Button onClick={saveGame}>Сохранить игру</Button> */}
        </Form>
    </>

}
export default GameCreation;




