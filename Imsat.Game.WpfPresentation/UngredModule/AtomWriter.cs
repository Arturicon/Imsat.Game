using Imsat.Game.WpfPresentation.Settings;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Imsat.Game.WpfPresentation.UngredModule
{
    /// <summary>
    /// We need to write down some values to atom system table to ungred can work without екптд
    /// </summary>
    public class AtomWriter
    {
        private readonly StartupSettings _settings;
        private readonly List<ushort> _atoms = new List<ushort>();
        public AtomWriter(StartupSettings settings)
        {
            _settings = settings;
        }

        public void Write()
        {
            foreach (var flag in _settings.AppSettings.AtomFlags)
            {
                var atom = GlobalAddAtom(flag);
                _atoms.Add(atom);
                CreateMutex(IntPtr.Zero, false, flag);
            }
        }

        public void Clear()
        {
            foreach (var atom in _atoms)
            {
                GlobalDeleteAtom(atom);
            }
        }



        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        static extern ushort GlobalAddAtom(string lpString);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        static extern ushort GlobalFindAtom(string lpString);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        static extern ushort GlobalDeleteAtom(ushort atom);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr CreateMutex(IntPtr lpMutexAttributes, bool bInitialOwner, string lpName);
    }
}
