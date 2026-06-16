using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Imsat.Game.DTO
{
    public enum GameMode
    {
        [Description("Администраторская панель")]
        AdminPanel,
        [Description("Контроллер редактора")]
        UngredObserver,
        [Description("Коллбэк аунтификации")]
        SignIn,
        SignOut,
        Training

    }
}
