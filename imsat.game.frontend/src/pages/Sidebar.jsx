import React from 'react';
import { Link } from 'react-router-dom';
import { Sidebar, Menu, MenuItem, SubMenu, useProSidebar } from "react-pro-sidebar";
import { FaBars } from "react-icons/fa";
import InputGroup from 'react-bootstrap/InputGroup';
import Form from 'react-bootstrap/Form';

const SideBar = ({ pages, createGameHandler, openGameCallback, isBtn, archiveCallback }) => {
    const { collapseSidebar } = useProSidebar()
    const sidebarStyle = {
        border: "none",
        height: "100vh",
    }

    const [isChecked, setIsChecked] = React.useState(false);

    const handleCheckboxChange = () => {
        setIsChecked(!isChecked);
        archiveCallback(isChecked);
    };

    return (
        <Sidebar style={sidebarStyle} backgroundColor={"#1F2A40"}>
            <Menu
                menuItemStyles={{
                    button: {
                        backgroundColor: '#1F2A40',
                        color: 'white',
                        '&:hover': {
                            backgroundColor: '#334569',
                        },
                        '&.active': {
                            color: '#997404'
                        }
                    },
                }}
                className="d-flex flex-column justify-content-between"
            >
                <div className="d-flex flex-column justify-content-between" style={{ height: '100vh' }}>
                    <div>
                        {isBtn ?
                            <InputGroup className="mb-3" style={{ backgroundColor: 'white' }}>
                                <InputGroup.Checkbox aria-label="Checkbox for following text input" checked={isChecked}
                                    onChange={handleCheckboxChange} />
                                <Form.Label>Архив </Form.Label>
                            </InputGroup>
                            : null}
                        <MenuItem icon={<FaBars />} onClick={() => { collapseSidebar(); }} style={{ textAlign: "center" }}>
                            <h2>ЦЗТ Игра</h2>
                        </MenuItem>
                        {pages.map(({ id, name }, i) =>
                            <MenuItem key={i} icon={`#${i + 1}`} onClick={() => openGameCallback(id)}>
                                {name}
                            </MenuItem>)}

                    </div>

                    {isBtn ? <button style={{ marginBottom: "1em", marginLeft: "0.5em", marginRight: "0.5em" }} onClick={createGameHandler}>Создать игру</button> : null}
                    <br />
                </div>
            </Menu>
        </Sidebar>
    );
};

export default SideBar;
