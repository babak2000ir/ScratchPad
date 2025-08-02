using System.Runtime.InteropServices;
using System.Net.NetworkInformation;

class Program
{
    const uint INPUT_MOUSE = 0;
    const uint INPUT_KEYBOARD = 1;
    const uint MOUSEEVENTF_MOVE = 0x0001;
    const uint KEYEVENTF_KEYUP = 0x0002;

    [StructLayout(LayoutKind.Sequential)]
    struct INPUT
    {
        public uint type;
        public InputUnion u;
    }

    [StructLayout(LayoutKind.Explicit)]
    struct InputUnion
    {
        [FieldOffset(0)] public MOUSEINPUT mi;
        [FieldOffset(0)] public KEYBDINPUT ki;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct MOUSEINPUT
    {
        public int dx;
        public int dy;
        public uint mouseData;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct KEYBDINPUT
    {
        public ushort wVk;
        public ushort wScan;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    [DllImport("user32.dll", SetLastError = true)]
    static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

    static void Main(string[] args)
    {
        if (args.Length < 1)
        {
            Console.WriteLine("Usage: ScratchPad <IP_or_Hostname>");
            return;
        }

        string ipAddress = args[0];
        Thread pingThread = new Thread(() => PingLoop(ipAddress));
        Thread inputThread = new Thread(MouseKeyboardLoop);

        pingThread.IsBackground = true;
        inputThread.IsBackground = true;

        pingThread.Start();
        inputThread.Start();

        // Keep the main thread alive
        Console.WriteLine("Press Enter to exit...");
        Console.ReadLine();
    }

        static void PingLoop(string ipAddress)
    {
        Ping pingSender = new Ping();
        PingOptions options = new PingOptions
        {
            DontFragment = true,
            Ttl = 128
        };

        string data = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
        byte[] buffer = System.Text.Encoding.ASCII.GetBytes(data);
        int timeout = 4000;

        while (true)
        {
            try
            {
                PingReply reply = pingSender.Send(ipAddress, timeout, buffer, options);

                if (reply.Status == IPStatus.Success)
                {
                    Console.WriteLine($"Ping {reply.Address} | {reply.Status} | {reply.RoundtripTime}ms | TTL:{reply.Options?.Ttl} | DF:{reply.Options?.DontFragment} | Buf:{reply.Buffer.Length} | {DateTime.Now:HH:mm:ss}");
                }
                else
                {
                    Console.WriteLine($"Ping failed: {reply.Status}\n");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ping error: {ex.Message}\n");
            }

            Thread.Sleep(TimeSpan.FromSeconds(10));
        }
    }

    static void MouseKeyboardLoop()
    {
        Random rand = new Random();
        int steps = 25;
        int radius = 25;

        while (true)
        {
            for (int i = 0; i < steps; i++)
            {
                double angle = 2 * Math.PI * i / steps;

                int dx = (int)(radius * Math.Cos(angle)) + rand.Next(-2, 3);
                int dy = (int)(radius * Math.Sin(angle)) + rand.Next(-2, 3);

                SimulateMouseMove(dx, dy);
                Thread.Sleep(100);
            }

            SimulateKeyPress(0x10); // SHIFT
            Thread.Sleep(100);

            Thread.Sleep(TimeSpan.FromMinutes(5));
        }
    }

    static void SimulateMouseMove(int dx, int dy)
    {
        INPUT[] inputs = new INPUT[1];
        inputs[0].type = INPUT_MOUSE;
        inputs[0].u.mi.dx = dx;
        inputs[0].u.mi.dy = dy;
        inputs[0].u.mi.mouseData = 0;
        inputs[0].u.mi.dwFlags = MOUSEEVENTF_MOVE;
        inputs[0].u.mi.time = 0;
        inputs[0].u.mi.dwExtraInfo = IntPtr.Zero;

        SendInput(1, inputs, Marshal.SizeOf(typeof(INPUT)));
    }

    static void SimulateKeyPress(ushort keyCode)
    {
        INPUT[] inputs = new INPUT[2];

        // Key down
        inputs[0].type = INPUT_KEYBOARD;
        inputs[0].u.ki.wVk = keyCode;
        inputs[0].u.ki.wScan = 0;
        inputs[0].u.ki.dwFlags = 0;
        inputs[0].u.ki.time = 0;
        inputs[0].u.ki.dwExtraInfo = IntPtr.Zero;

        // Key up
        inputs[1].type = INPUT_KEYBOARD;
        inputs[1].u.ki.wVk = keyCode;
        inputs[1].u.ki.wScan = 0;
        inputs[1].u.ki.dwFlags = KEYEVENTF_KEYUP;
        inputs[1].u.ki.time = 0;
        inputs[1].u.ki.dwExtraInfo = IntPtr.Zero;

        SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT)));
    }
}

