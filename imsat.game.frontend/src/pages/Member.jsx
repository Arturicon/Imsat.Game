import { useEffect, useState } from 'react';
import InputGroup from 'react-bootstrap/InputGroup';
import Form from 'react-bootstrap/Form';
import ListGroup from 'react-bootstrap/ListGroup';
import Button from 'react-bootstrap/Button';
import Offcanvas from 'react-bootstrap/Offcanvas';
import 'bootstrap/dist/css/bootstrap.min.css';
import React from 'react';


function Member(props) {
    const [name, setName] = useState("");
    const [index, setIndex] = useState(0);
    const [user, setUser] = useState(null);
    const [allUsers, setAllUsers] = useState(null);
    const [show, setShow] = useState(false);

    const handleClose = () => setShow(false);
    const handleShow = async () => {
        if (!allUsers || allUsers.length === 0) {
            let resp = await props.onGetAllUsers();
            if (!resp.ok) return;
            var users =await resp.json();
            setAllUsers(users);
        }
        setShow(true)
    };

    useEffect(() => {
        setUser(props.user);
        setName(props.name);
        setIndex(props.index);
    }, [])

    const handleNameChange = (event) => {
        const value = event.target.value;
        setName(value);
        props.onNameUpdate(index, value);

    };

    const handleUserChange = (user) => {
        setUser(user);
        props.onUserUpdate(index, user);
    }



    return <>
        <ListGroup.Item as="li" href={"#item" + index}  action>
            <InputGroup className="mb-3">
                <Form.Control
                    required
                    placeholder="Название команды"
                    aria-describedby="basic-addon1"
                    defaultValue={name}
                    onChange={handleNameChange} 
                />
                <Button variant="primary" onClick={handleShow} className="me-2">
                    {user && user.username ? user.username : `Пользователь не выбран`}
                </Button>
                <Offcanvas show={show} onHide={handleClose} placement='end' {...props}>
                    <Offcanvas.Header closeButton>
                        <Offcanvas.Title>Выбор пользователя</Offcanvas.Title>
                    </Offcanvas.Header>
                    <Offcanvas.Body>
                        <ListGroup as="ol">
                            {allUsers ? allUsers.map((x, i) => (
                                <ListGroup.Item key={"#user" + i} as="li" href={"#user" + i} active={user && x.id === user.id} onClick={()=>handleUserChange(x)}>
                                    <p >{x.username}</p>
                                </ListGroup.Item >
                            )):""}
                        </ListGroup>

                    </Offcanvas.Body>
                </Offcanvas>            
            </InputGroup>
        </ListGroup.Item >
    </>
}

export default Member;
