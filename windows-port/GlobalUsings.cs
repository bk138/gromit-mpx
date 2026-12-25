// Keep the implicit namespace surface explicit for a WPF + WinForms application.
// In particular, do not globally import System.Drawing or System.Windows.Forms:
// their Point/Color/Brush/Pen names collide with WPF types.
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Threading;
global using System.Threading.Tasks;
