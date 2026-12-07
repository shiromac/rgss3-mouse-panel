using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        if (args.Contains("--self-test"))
        {
            if (Overlay.Direction(3, 3) != 0 || Overlay.Direction(20, 5) != 0x27 ||
                Overlay.Direction(-20, 5) != 0x25 || Overlay.Direction(5, -20) != 0x26 ||
                Overlay.Direction(5, 20) != 0x28)
                throw new InvalidOperationException("Drag direction test failed.");
            var start = new Point(500, 300);
            Overlay.SteeringState steering = default;
            ushort direction = 0;
            foreach (var (dx, dy, expected) in new (int X, int Y, Keys Direction)[]
            {
                (8, 0, Keys.None),
                (12, 0, Keys.Right),
                (100, 0, Keys.Right),
                (100, -49, Keys.Right),
                (100, -51, Keys.Up),
                (101, -52, Keys.Up),
                (100, -50, Keys.Up),
                (100, -49, Keys.Up),
                (100, -39, Keys.Right),
                (100, 0, Keys.Right)
            })
            {
                direction = Overlay.Steer(start, ref steering, new Point(start.X + dx, start.Y + dy));
                if (direction != (ushort)expected)
                    throw new InvalidOperationException($"Drag to ({dx}, {dy}): expected {expected}, got {(Keys)direction}.");
            }

            steering = default;
            direction = 0;
            for (int i = 1; i <= 5; i++)
                direction = Overlay.Steer(start, ref steering, new Point(start.X + i, start.Y - 10 * i));
            for (int i = 1; i <= 5; i++)
            {
                var cursor = new Point(start.X + 5 + 5 * i, start.Y - 50 - 5 * i);
                direction = Overlay.Steer(start, ref steering, cursor);
                if (direction != (ushort)Keys.Up)
                    throw new InvalidOperationException("The vertical midpoint should preserve Up on this trajectory.");
            }
            foreach (int distance in new[] { 20, 100, 300 })
            foreach (bool horizontal in new[] { true, false })
            {
                var peak = horizontal ? new Point(start.X + distance, start.Y) : new Point(start.X, start.Y - distance);
                int half = distance / 2;
                var before = horizontal ? new Point(peak.X - half + 1, peak.Y) : new Point(peak.X, peak.Y + half - 1);
                var at = horizontal ? new Point(peak.X - half, peak.Y) : new Point(peak.X, peak.Y + half);
                var forward = horizontal ? Keys.Right : Keys.Up;
                var reverse = horizontal ? Keys.Left : Keys.Down;
                steering = default;
                if (Overlay.Steer(start, ref steering, peak) != (ushort)forward ||
                    Overlay.Steer(start, ref steering, before) != (ushort)forward ||
                    Overlay.Steer(start, ref steering, at) != (ushort)reverse ||
                    Overlay.Steer(start, ref steering, at) != (ushort)reverse)
                    throw new InvalidOperationException($"Reversal at half travel failed for {forward} over {distance}px.");

                int travelAfterReversal = Math.Max(half, 12);
                var oppositePeak = horizontal ? new Point(at.X - travelAfterReversal, at.Y) : new Point(at.X, at.Y + travelAfterReversal);
                if (Overlay.Steer(start, ref steering, oppositePeak) != (ushort)reverse ||
                    Overlay.Steer(start, ref steering, at) != (ushort)forward)
                    throw new InvalidOperationException("Reversing again must measure from the last extremum.");
            }
            steering = default;
            foreach (var (dx, dy, expected) in new (int X, int Y, Keys Direction)[]
            {
                (100, 0, Keys.Right),
                (100, -60, Keys.Up),
                (51, -60, Keys.Up),
                (50, -60, Keys.Left),
                (49, -60, Keys.Left),
                (30, -60, Keys.Left),
                (30, -80, Keys.Up)
            })
            {
                direction = Overlay.Steer(start, ref steering, new Point(start.X + dx, start.Y + dy));
                Console.WriteLine($"Turn then reverse ({dx}, {dy}): {(Keys)direction}");
                if (direction != (ushort)expected)
                    throw new InvalidOperationException($"Expected {expected} after turning, got {(Keys)direction}.");
            }

            steering = default;
            foreach (var (dx, dy, expected) in new (int X, int Y, Keys Direction)[]
            {
                (0, -100, Keys.Up),
                (60, -100, Keys.Right),
                (60, -51, Keys.Right),
                (60, -50, Keys.Down),
                (60, -49, Keys.Down)
            })
            {
                direction = Overlay.Steer(start, ref steering, new Point(start.X + dx, start.Y + dy));
                if (direction != (ushort)expected)
                    throw new InvalidOperationException($"Vertical turn then reverse: expected {expected}, got {(Keys)direction}.");
            }

            steering = default;
            foreach (var (dx, dy, expected) in new (int X, int Y, Keys Direction)[]
            {
                (100, 0, Keys.Right),
                (50, 0, Keys.Left),
                (-20, 0, Keys.Left),
                (0, 0, Keys.Left),
                (-1, 0, Keys.Left),
                (1, 0, Keys.Right),
                (2, 0, Keys.Right)
            })
            {
                direction = Overlay.Steer(start, ref steering, new Point(start.X + dx, start.Y + dy));
                if (direction != (ushort)expected)
                    throw new InvalidOperationException($"Crossing the drag origin: expected {expected}, got {(Keys)direction}.");
            }
            steering = default;
            foreach (var (dx, dy, expected) in new (int X, int Y, Keys Direction)[]
            {
                (100, 0, Keys.Right),
                (100, -60, Keys.Up),
                (50, -60, Keys.Left),
                (-20, -60, Keys.Left),
                (-20, -100, Keys.Up),
                (1, -100, Keys.Right),
                (2, -100, Keys.Right)
            })
            {
                direction = Overlay.Steer(start, ref steering, new Point(start.X + dx, start.Y + dy));
                if (direction != (ushort)expected)
                    throw new InvalidOperationException($"Crossing the original axis after a turn: expected {expected}, got {(Keys)direction}.");
            }
            Console.WriteLine("Drag origin crossing: direct and after a turn passed.");
            steering = default;
            foreach (var (dx, dy, expected) in new (int X, int Y, Keys Direction)[]
            {
                (100, 0, Keys.Right),
                (101, -1, Keys.Right),
                (102, 1, Keys.Right),
                (102, -20, Keys.Right),
                (102, 0, Keys.Right),
                (102, 1, Keys.Down),
                (102, 2, Keys.Down)
            })
            {
                direction = Overlay.Steer(start, ref steering, new Point(start.X + dx, start.Y + dy));
                if (direction != (ushort)expected)
                    throw new InvalidOperationException($"Perpendicular origin crossing at ({dx}, {dy}): expected {expected}, got {(Keys)direction}.");
            }
            steering = default;
            foreach (var (dx, dy, expected) in new (int X, int Y, Keys Direction)[]
            {
                (0, -100, Keys.Up),
                (-20, -100, Keys.Up),
                (1, -100, Keys.Right),
                (2, -100, Keys.Right)
            })
            {
                direction = Overlay.Steer(start, ref steering, new Point(start.X + dx, start.Y + dy));
                if (direction != (ushort)expected)
                    throw new InvalidOperationException($"Vertical perpendicular crossing: expected {expected}, got {(Keys)direction}.");
            }
            Console.WriteLine("Perpendicular origin crossing: both axes and small drift passed.");
            steering = default;
            foreach (var (dx, dy, expected) in new (int X, int Y, Keys Direction)[]
            {
                (100, 0, Keys.Right),
                (100, -20, Keys.Right),
                (100, 1, Keys.Down),
                (100, 2, Keys.Down),
                (100, 1, Keys.Down),
                (100, -1, Keys.Down),
                (100, 1, Keys.Down),
                (100, -10, Keys.Down),
                (100, -11, Keys.Up),
                (100, 0, Keys.Up),
                (100, 1, Keys.Down)
            })
            {
                direction = Overlay.Steer(start, ref steering, new Point(start.X + dx, start.Y + dy));
                if (direction != (ushort)expected)
                    throw new InvalidOperationException($"Turn dead zone at ({dx}, {dy}): expected {expected}, got {(Keys)direction}.");
            }
            Console.WriteLine("Turn dead zone: 1px drift, 11px hold, and 12px reverse passed.");



            foreach (bool horizontal in new[] { true, false })
            foreach (int sign in new[] { -1, 1 })
            {
                steering = default;
                var dominant = horizontal
                    ? (sign < 0 ? Keys.Left : Keys.Right)
                    : (sign < 0 ? Keys.Up : Keys.Down);
                var turn = horizontal ? Keys.Down : Keys.Right;
                for (int step = 1; step <= 16; step++)
                {
                    var cursor = horizontal
                        ? new Point(start.X + sign * 10 * step, start.Y + 8 * step)
                        : new Point(start.X + 8 * step, start.Y + sign * 10 * step);
                    if (step >= 3)
                    {
                        var partial = horizontal
                            ? new Point(cursor.X - sign * 10, cursor.Y)
                            : new Point(cursor.X, cursor.Y - sign * 10);
                        if (Overlay.Steer(start, ref steering, partial) != (ushort)dominant)
                            throw new InvalidOperationException($"A partial diagonal event must preserve {dominant}.");
                    }
                    direction = Overlay.Steer(start, ref steering, cursor);
                    if (step >= 2 && direction != (ushort)dominant)
                        throw new InvalidOperationException($"Steady 10:8 drag, step {step}: expected {dominant}, got {(Keys)direction}.");
                }
                var corner = horizontal
                    ? new Point(start.X + sign * 160, start.Y + 148)
                    : new Point(start.X + 148, start.Y + sign * 160);
                if (Overlay.Steer(start, ref steering, corner) != (ushort)turn)
                    throw new InvalidOperationException($"Turning after a steady 10:8 drag must select {turn}.");
            }
            Console.WriteLine("Steady 10:8 diagonal drags preserve the dominant direction, and a later turn works.");

            foreach (var (correction, expectedTurn) in new (float Correction, int Turn)[]
            {
                (0, 4), (0.5f, 6), (1, 0)
            })
            {
                steering = default;
                int turn = 0;
                var options = new Overlay.SteeringOptions(DriftPercent: (int)(correction * 100));
                for (int step = 1; step <= 10; step++)
                {
                    var cursor = new Point(start.X - 10 * step, start.Y + 8 * step);
                    if (Overlay.Steer(start, ref steering, cursor, options) != (ushort)Keys.Down) continue;
                    turn = step;
                    break;
                }
                if (turn != expectedTurn)
                    throw new InvalidOperationException($"Correction {correction}: expected turn at {expectedTurn}, got {turn}.");
            }
            void CheckTuning(Overlay.SteeringOptions options, params (int X, int Y, Keys Direction)[] points)
            {
                Overlay.SteeringState input = default;
                foreach (var (dx, dy, expected) in points)
                {
                    var actual = (Keys)Overlay.Steer(start, ref input, new Point(start.X + dx, start.Y + dy), options);
                    if (actual != expected)
                        throw new InvalidOperationException($"Tuning {options}: ({dx}, {dy}) expected {expected}, got {actual}.");
                }
            }

            CheckTuning(new(StartDistance: 30), (29, 0, Keys.None), (30, 0, Keys.Right));
            CheckTuning(new(PostTurnDistance: 32), (100, 0, Keys.Right), (100, -60, Keys.Up),
                (100, -30, Keys.Up), (100, -28, Keys.Right));
            CheckTuning(new(TurnMotionDistance: 65), (100, 0, Keys.Right), (100, -64, Keys.Right), (100, -65, Keys.Up));
            CheckTuning(new(MidpointPercent: 80), (100, 0, Keys.Right), (100, -70, Keys.Right), (100, -81, Keys.Up));
            CheckTuning(new(ReversePercent: 70), (100, 0, Keys.Right), (31, 0, Keys.Right), (30, 0, Keys.Left));
            CheckTuning(new(PreviousAxisReversePercent: 70), (100, 0, Keys.Right), (100, -60, Keys.Up),
                (31, -60, Keys.Up), (30, -60, Keys.Left));
            CheckTuning(new(RestoreDistance: 25), (100, 0, Keys.Right), (100, -60, Keys.Up),
                (100, -40, Keys.Up), (100, -35, Keys.Right));
            CheckTuning(new(OriginTurnMinDistance: 40), (100, 0, Keys.Right), (100, -20, Keys.Right),
                (100, 1, Keys.Right), (100, -40, Keys.Right), (100, 1, Keys.Down));
            CheckTuning(new(TurnAtOrigin: false), (100, 0, Keys.Right), (100, -20, Keys.Right), (100, 1, Keys.Right));
            CheckTuning(new(ReverseAtOrigin: false), (100, 0, Keys.Right), (50, 0, Keys.Left),
                (-20, 0, Keys.Left), (1, 0, Keys.Left));
            var custom = new Overlay.SteeringOptions(27, 9, 17, 23, 66, 62, 41, 18, 21, false, false);
            string[] saved = [.. new[] { "16", "65", "33", "34", "90" }, .. custom.ToSettings()];
            if (Overlay.SteeringOptions.FromSettings(saved) != custom ||
                Overlay.SteeringOptions.FromSettings(["16", "65"]) != Overlay.SteeringOptions.Default ||
                Overlay.SteeringOptions.FromSettings(["16", "65", "33", "34", "90", "37"]) !=
                    new Overlay.SteeringOptions(DriftPercent: 37))
                throw new InvalidOperationException("Steering settings round-trip or legacy compatibility failed.");
            Console.WriteLine("All steering options affect the gesture, round-trip, and preserve older settings.");

            Console.WriteLine("Midpoint turns and half-distance reversals passed.");
            var legacyMouseKeys = Overlay.ParseMouseKeys(["16", "65"]);
            if (!legacyMouseKeys.SequenceEqual(new ushort[] { 16, 65, 0, 0, 0 }))
                throw new InvalidOperationException("Existing side button settings must be preserved.");
            var wheelKeys = Overlay.ParseMouseKeys(["16", "65", "33", "34", "90"]);
            if (!wheelKeys.SequenceEqual(new ushort[] { 16, 65, 33, 34, 90 }) ||
                Overlay.ScrollKey(wheelKeys, 0x00780000) != (ushort)Keys.PageUp ||
                Overlay.ScrollKey(wheelKeys, 0xFF880000) != (ushort)Keys.PageDown ||
                Overlay.ScrollKey(legacyMouseKeys, 0x00780000) != 0)
                throw new InvalidOperationException("Mouse wheel binding test failed.");
            Console.WriteLine("Mouse bindings: legacy settings, scroll up/down, and middle-click setting passed.");


            return;
        }
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.EnableVisualStyles();
        using var identity = System.Security.Principal.WindowsIdentity.GetCurrent();
        var principal = new System.Security.Principal.WindowsPrincipal(identity);
        if (!principal.IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator))
        {
            var choice = MessageBox.Show(
                "管理者権限で起動していません。ゲームが管理者権限で動いている場合、操作は届きません。\n\n開き直すには［キャンセル］を押し、起動ショートカットを右クリックして［管理者として実行］を選んでください。通常権限のゲームで使う場合は［OK］を押してください。",
                "RGSS3 マウス操作", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (choice != DialogResult.OK) return;
        }
        Application.Run(new Overlay());
    }
}

sealed class Overlay : Form
{
    private const int MovementThreshold = 12;
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 25 };
    private readonly NotifyIcon tray;
    private ushort[] mouseKeys;
    private SteeringOptions steeringOptions;
    private readonly MouseHook scrollCallback;
    private IntPtr scrollHook;
    private bool scrollHookRequested;
    private readonly ushort[] heldSideKeys = new ushort[2];
    private IntPtr target;
    private Point dragStart;
    private SteeringState steering;
    private bool dragging, moved, paused;
    private ushort heldKey, tapKey;
    private long tapUntil;
    private long nextSearch;

    public Overlay()
    {
        (mouseKeys, steeringOptions) = LoadMouseSettings();
        scrollCallback = OnScrollInput;
        Text = "RGSS3 マウス操作";
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        BackColor = Color.White;
        Opacity = 0.01; // A nonzero alpha keeps the layered window mouse-interactive.
        DoubleBuffered = true;

        var menu = new ContextMenuStrip();
        var pause = new ToolStripMenuItem("一時停止");
        pause.Click += (_, _) =>
        {
            paused = !paused;
            pause.Text = paused ? "操作を再開" : "一時停止";
            FollowGame();
        };
        menu.Items.Add(pause);
        menu.Items.Add("設定", null, (_, _) => ShowSettings());
        menu.Items.Add("終了", null, (_, _) => Close());
        tray = new NotifyIcon { Icon = SystemIcons.Application, Text = "RGSS3 マウス操作", ContextMenuStrip = menu, Visible = true };
        Shown += (_, _) => FollowGame();
        timer.Tick += (_, _) => FollowGame();
        timer.Start();
        FormClosed += (_, _) => { SetScrollHook(false); timer.Dispose(); StopGesture(); ReleaseTap(); ReleaseSide(0); ReleaseSide(1); tray.Dispose(); menu.Dispose(); };
    }

    protected override bool ShowWithoutActivation => true;
    protected override CreateParams CreateParams
    {
        get
        {
            var parameters = base.CreateParams;
            parameters.ExStyle |= 0x08000000 | 0x80; // WS_EX_NOACTIVATE and WS_EX_TOOLWINDOW
            return parameters;
        }
    }

    protected override void WndProc(ref Message message)
    {
        if (message.Msg == 0x21)
        {
            message.Result = 3; // MA_NOACTIVATE still delivers the mouse event.
            return;
        }
        base.WndProc(ref message);
    }

    private void FollowGame()
    {
        for (int i = 0; i < heldSideKeys.Length; i++)
            if (paused || GetForegroundWindow() != target || GetAsyncKeyState(5 + i) >= 0) ReleaseSide(i);
        if (tapKey != 0 && (paused || GetForegroundWindow() != target || Environment.TickCount64 >= tapUntil)) ReleaseTap();
        if ((target == IntPtr.Zero || !IsWindow(target)) && Environment.TickCount64 >= nextSearch)
        {
            nextSearch = Environment.TickCount64 + 750;
            target = FindPlayer();
        }

        if (paused || target == IntPtr.Zero || GetForegroundWindow() != target || IsIconic(target) ||
            !GetClientRect(target, out var client))
        {
            StopGesture();
            SetScrollHook(false);
            if (Visible) Hide();
            return;
        }

        var topLeft = new NativePoint();
        if (!ClientToScreen(target, ref topLeft) || client.Right < 1 || client.Bottom < 1)
        {
            StopGesture();
            SetScrollHook(false);
            if (Visible) Hide();
            return;
        }

        var desired = new Rectangle(topLeft.X, topLeft.Y, client.Right, client.Bottom);
        if (Bounds != desired) Bounds = desired;
        if (!Visible)
        {
            Show();
        }
        SetScrollHook(mouseKeys[2] != 0 || mouseKeys[3] != 0);
    }

    private static IntPtr FindPlayer()
    {
        var foreground = GetForegroundWindow();
        if (foreground == IntPtr.Zero) return IntPtr.Zero;
        var className = new StringBuilder(256);
        GetClassName(foreground, className, className.Capacity);
        if (!className.ToString().Contains("RGSS", StringComparison.OrdinalIgnoreCase)) return IntPtr.Zero;
        return foreground;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (paused || target == IntPtr.Zero || GetForegroundWindow() != target) return;
        if (e.Button is MouseButtons.XButton1 or MouseButtons.XButton2)
        {
            int index = e.Button == MouseButtons.XButton1 ? 0 : 1;
            if (heldSideKeys[index] == 0 && mouseKeys[index] != 0 && HoldKey(mouseKeys[index]))
                heldSideKeys[index] = mouseKeys[index];
            return;
        }
        if (e.Button == MouseButtons.Left)
        {
            dragStart = e.Location;
            steering = default;
            dragging = true;
            moved = false;
            Capture = true;
        }
        else if (e.Button == MouseButtons.Right)
        {
            Tap(0x58);
        }
        else if (e.Button == MouseButtons.Middle && mouseKeys[4] != 0)
        {
            Tap(mouseKeys[4]);
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (!dragging) return;
        if (GetForegroundWindow() != target)
        {
            StopGesture();
            return;
        }

        var direction = Steer(dragStart, ref steering, e.Location, steeringOptions);
        moved |= direction != 0;
        if (direction == heldKey) return;
        ReleaseDirection();
        if (direction != 0 && HoldKey(direction)) heldKey = direction;
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button is MouseButtons.XButton1 or MouseButtons.XButton2)
        {
            ReleaseSide(e.Button == MouseButtons.XButton1 ? 0 : 1);
            return;
        }
        if (e.Button != MouseButtons.Left || !dragging) return;
        bool confirm = !moved && Direction(e.X - dragStart.X, e.Y - dragStart.Y, steeringOptions.StartDistance) == 0;
        StopGesture();
        if (confirm) Tap(0x5A);
    }

    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        if (dragging && !Capture) StopGesture();
    }

    public sealed record SteeringOptions(
        int DriftPercent = 100,
        int StartDistance = MovementThreshold,
        int PostTurnDistance = MovementThreshold,
        int TurnMotionDistance = MovementThreshold,
        int MidpointPercent = 50,
        int ReversePercent = 50,
        int PreviousAxisReversePercent = 50,
        int RestoreDistance = 0,
        int OriginTurnMinDistance = MovementThreshold,
        bool ReverseAtOrigin = true,
        bool TurnAtOrigin = true)
    {
        public static SteeringOptions Default { get; } = new();

        public static SteeringOptions FromSettings(string[] lines)
        {
            int Read(int index, int min, int max, int fallback) =>
                index < lines.Length && int.TryParse(lines[index], out int value) && value >= min && value <= max
                    ? value : fallback;

            return new SteeringOptions(
                DriftPercent: Read(5, 0, 100, Default.DriftPercent),
                StartDistance: Read(6, 1, 100, Default.StartDistance),
                PostTurnDistance: Read(7, 0, 100, Default.PostTurnDistance),
                TurnMotionDistance: Read(8, 0, 100, Default.TurnMotionDistance),
                MidpointPercent: Read(9, 0, 100, Default.MidpointPercent),
                ReversePercent: Read(10, 0, 100, Default.ReversePercent),
                PreviousAxisReversePercent: Read(11, 0, 100, Default.PreviousAxisReversePercent),
                RestoreDistance: Read(12, 0, 100, Default.RestoreDistance),
                OriginTurnMinDistance: Read(13, 0, 100, Default.OriginTurnMinDistance),
                ReverseAtOrigin: Read(14, 0, 1, 1) == 1,
                TurnAtOrigin: Read(15, 0, 1, 1) == 1);
        }

        public IEnumerable<string> ToSettings()
        {
            int[] values = [DriftPercent, StartDistance, PostTurnDistance, TurnMotionDistance,
                MidpointPercent, ReversePercent, PreviousAxisReversePercent, RestoreDistance,
                OriginTurnMinDistance, ReverseAtOrigin ? 1 : 0, TurnAtOrigin ? 1 : 0];
            return values.Select(value => value.ToString());
        }
    }


    public struct SteeringState
    {
        public ushort InitialDirection;
        public Point MidpointOrigin;
        public Point? LastTurn;
        public Point SidePeak;
        public DirectionTravel Current;
        public DirectionTravel Previous;
    }

    public struct DirectionTravel
    {
        public ushort Key;
        public int Start;
        public int Furthest;
        private float crossAnchor;

        public DirectionTravel(ushort key, Point start, Point cursor)
        {
            Key = key;
            Start = IsHorizontal(key) ? start.X : start.Y;
            Furthest = IsHorizontal(key) ? cursor.X : cursor.Y;
            crossAnchor = IsHorizontal(key) ? cursor.Y : cursor.X;
        }

        private readonly int Sign => Key is 0x27 or 0x28 ? 1 : -1;
        private readonly int Position(Point cursor) => IsHorizontal(Key) ? cursor.X : cursor.Y;
        private readonly int CrossPosition(Point cursor) => IsHorizontal(Key) ? cursor.Y : cursor.X;

        public readonly bool HasTurnMotion(Point cursor, ushort direction, int minimumDistance)
        {
            int sign = direction is 0x27 or 0x28 ? 1 : -1;
            return minimumDistance == 0 || (CrossPosition(cursor) - crossAnchor) * sign >= minimumDistance;
        }

        public readonly bool IsRetreating(Point cursor, int minimumDistance)
        {
            int distance = (Furthest - Position(cursor)) * Sign;
            return distance > 0 && distance >= minimumDistance;
        }

        public void ObserveAdvance(Point cursor, float driftCorrection)
        {
            int position = Position(cursor);
            int advance = (position - Furthest) * Sign;
            if (advance <= 0) return;
            Furthest = position;

            float correctionDistance = advance * driftCorrection;
            float crossOffset = CrossPosition(cursor) - crossAnchor;
            crossAnchor += Math.Clamp(crossOffset, -correctionDistance, correctionDistance);
        }

        public readonly bool TryReverse(Point cursor, int percent, out DirectionTravel reverse)
        {
            reverse = default;
            if (Key == 0) return false;

            int position = Position(cursor);
            int maximumTravel = (Furthest - Start) * Sign;
            int returnDistance = (Furthest - position) * Sign;
            if (maximumTravel <= 0 || returnDistance <= 0 || returnDistance < maximumTravel * (percent / 100f)) return false;

            reverse = ReverseAt(cursor);
            return true;
        }

        public readonly bool TryReverseAtOrigin(Point cursor, Point lastSide, Point side, out DirectionTravel reverse)
        {
            reverse = default;
            if (Key == 0 || Position(lastSide) != Sign || Position(side) != -Sign) return false;
            reverse = ReverseAt(cursor);
            return true;
        }

        private readonly DirectionTravel ReverseAt(Point cursor)
        {
            int opposite = -Sign;
            bool horizontal = IsHorizontal(Key);
            return new DirectionTravel
            {
                Key = Direction(horizontal ? opposite : 0, horizontal ? 0 : opposite, minimumDistance: 0),
                Start = Furthest,
                Furthest = Position(cursor),
                crossAnchor = CrossPosition(cursor)
            };
        }

    }

    public static ushort Steer(Point start, ref SteeringState state, Point cursor) =>
        Steer(start, ref state, cursor, SteeringOptions.Default);

    public static ushort Steer(Point start, ref SteeringState state, Point cursor, SteeringOptions options)
    {
        if (state.LastTurn is Point turn)
        {
            if (options.PostTurnDistance > 0 && Direction(cursor.X - turn.X, cursor.Y - turn.Y, options.PostTurnDistance) == 0)
            {
                state.Current.ObserveAdvance(cursor, options.DriftPercent / 100f);
                return state.Current.Key;
            }
            state.LastTurn = null;
        }

        ushort previous = state.Current.Key;
        ushort next = EvaluateDirection(start, ref state, cursor, options);
        if (previous != 0 && next != previous) state.LastTurn = cursor;
        return next;
    }

    private static ushort EvaluateDirection(Point start, ref SteeringState state, Point cursor, SteeringOptions options)
    {
        var offset = new Point(cursor.X - start.X, cursor.Y - start.Y);
        var precedingPeak = state.SidePeak;
        state.SidePeak = new Point(TrackSidePeak(precedingPeak.X, offset.X), TrackSidePeak(precedingPeak.Y, offset.Y));
        var side = new Point(Math.Sign(offset.X), Math.Sign(offset.Y));
        var precedingSide = new Point(Math.Sign(precedingPeak.X), Math.Sign(precedingPeak.Y));

        if (state.Current.Key == 0)
        {
            ushort first = Direction(cursor.X - start.X, cursor.Y - start.Y, options.StartDistance);
            if (first == 0) return 0;
            state.InitialDirection = first;
            state.MidpointOrigin = start;
            state.Current = new DirectionTravel(first, start, cursor);
            return first;
        }

        if (options.ReverseAtOrigin && state.Current.TryReverseAtOrigin(cursor, precedingSide, side, out var acrossOrigin))
        {
            state.Current = acrossOrigin;
            state.Previous = default;
            state.MidpointOrigin = cursor;
            return acrossOrigin.Key;
        }

        if ((options.ReverseAtOrigin && state.Previous.TryReverseAtOrigin(cursor, precedingSide, side, out var acrossTurn)) ||
            state.Previous.TryReverse(cursor, options.PreviousAxisReversePercent, out acrossTurn))
        {
            state.Current = acrossTurn;
            state.Previous = default;
            // Start a new midpoint after the reversal so the earlier turn does not immediately fire again.
            state.MidpointOrigin = cursor;
            return acrossTurn.Key;
        }

        state.Current.ObserveAdvance(cursor, options.DriftPercent / 100f);
        bool horizontal = IsHorizontal(state.Current.Key);
        int previousCross = horizontal ? precedingPeak.Y : precedingPeak.X;
        int cross = horizontal ? offset.Y : offset.X;
        if (options.TurnAtOrigin && previousCross != 0 && cross != 0 &&
            Math.Abs(previousCross) >= options.OriginTurnMinDistance && Math.Sign(previousCross) != Math.Sign(cross))
        {
            ushort turn = Direction(horizontal ? 0 : cross, horizontal ? cross : 0, minimumDistance: 0);
            state.Previous = state.Current;
            state.Current = new DirectionTravel(turn, start, cursor);
            state.MidpointOrigin = cursor;
            return turn;
        }


        float dx = cursor.X - state.MidpointOrigin.X;
        float dy = cursor.Y - state.MidpointOrigin.Y;
        if (Direction(dx, dy, options.TurnMotionDistance) != 0)
        {
            float midpointFactor = options.MidpointPercent / 100f;
            if (IsHorizontal(state.InitialDirection)) dx *= midpointFactor;
            else dy *= midpointFactor;

            if (Math.Abs(dx) != Math.Abs(dy))
            {
                ushort midpointDirection = Direction(dx, dy, minimumDistance: 0);
                if (IsHorizontal(midpointDirection) != IsHorizontal(state.Current.Key))
                {
                    if (midpointDirection == state.Previous.Key && state.Current.IsRetreating(cursor, options.RestoreDistance))
                    {
                        state.Current = state.Previous;
                        state.Current.ObserveAdvance(cursor, options.DriftPercent / 100f);
                        state.Previous = default;
                        return midpointDirection;
                    }
                    if (state.Current.HasTurnMotion(cursor, midpointDirection, options.TurnMotionDistance))
                    {
                        state.Previous = state.Current;
                        state.Current = new DirectionTravel(midpointDirection, state.MidpointOrigin, cursor);
                        return midpointDirection;
                    }
                }
            }
        }

        if (state.Current.TryReverse(cursor, options.ReversePercent, out var reverse)) state.Current = reverse;
        return state.Current.Key;
    }


    private static int TrackSidePeak(int peak, int position)
    {
        if (position == 0) return peak;
        if (Math.Sign(peak) != Math.Sign(position) || Math.Abs(position) > Math.Abs(peak)) return position;
        return peak;
    }

    private static bool IsHorizontal(ushort direction) => direction is 0x25 or 0x27;

    public static ushort Direction(float dx, float dy, float minimumDistance = MovementThreshold)
    {
        float distance = Math.Max(Math.Abs(dx), Math.Abs(dy));
        if (distance == 0 || distance < minimumDistance) return 0;
        if (Math.Abs(dx) > Math.Abs(dy)) return dx < 0 ? (ushort)0x25 : (ushort)0x27;
        return dy < 0 ? (ushort)0x26 : (ushort)0x28;
    }

    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "RGSS3MousePanel", "side-buttons.txt");

    private static readonly (string Label, ushort Key)[] SideChoices =
    [
        ("割り当てなし", 0), ("Shift", 0x10), ("Ctrl", 0x11), ("Alt", 0x12),
        ("Space", 0x20), ("Enter", 0x0D), ("Esc", 0x1B), ("Tab", 0x09),
        ("A", 0x41), ("C", 0x43), ("D", 0x44), ("Q", 0x51), ("S", 0x53), ("W", 0x57)
    ];

    private static readonly (string Label, ushort Key)[] WheelChoices =
    [
        .. SideChoices, ("決定 (Z)", 0x5A), ("キャンセル (X)", 0x58),
        ("←", 0x25), ("↑", 0x26), ("→", 0x27), ("↓", 0x28),
        ("Page Up", 0x21), ("Page Down", 0x22)
    ];

    private static (ushort[] Keys, SteeringOptions Steering) LoadMouseSettings()
    {
        string[] lines = [];
        try { lines = File.ReadAllLines(SettingsPath); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        return (ParseMouseKeys(lines), SteeringOptions.FromSettings(lines));
    }

    public static ushort[] ParseMouseKeys(string[] lines)
    {
        ushort[] keys = [0x10, 0x11, 0, 0, 0];
        if (lines.Length >= 2 && ushort.TryParse(lines[0], out var front) &&
            ushort.TryParse(lines[1], out var back) && ValidSideKeys(front, back))
        {
            keys[0] = front;
            keys[1] = back;
        }

        for (int i = 2; i < Math.Min(lines.Length, keys.Length); i++)
            if (ushort.TryParse(lines[i], out var key) && WheelChoices.Any(choice => choice.Key == key))
                keys[i] = key;

        return keys;
    }

    public static ushort ScrollKey(ushort[] keys, uint mouseData)
    {
        int delta = unchecked((short)(mouseData >> 16));
        return delta > 0 ? keys[2] : delta < 0 ? keys[3] : (ushort)0;
    }

    private void SetScrollHook(bool enabled)
    {
        if (enabled == scrollHookRequested) return;
        scrollHookRequested = enabled;
        if (enabled)
        {
            scrollHook = SetWindowsHookEx(14, scrollCallback, GetModuleHandle(null), 0);
            if (scrollHook == IntPtr.Zero)
                tray.ShowBalloonTip(3000, Text, "ホイール入力を登録できませんでした。", ToolTipIcon.Warning);
        }
        else if (scrollHook != IntPtr.Zero)
        {
            UnhookWindowsHookEx(scrollHook);
            scrollHook = IntPtr.Zero;
        }
    }

    private IntPtr OnScrollInput(int code, IntPtr message, IntPtr data)
    {
        if (code == 0 && message == (IntPtr)0x020A &&
            !paused && Visible && target != IntPtr.Zero && GetForegroundWindow() == target)
        {
            var wheel = Marshal.PtrToStructure<LowLevelMouseInput>(data);
            if (Bounds.Contains(wheel.Position.X, wheel.Position.Y))
            {
                ushort key = ScrollKey(mouseKeys, wheel.MouseData);
                if (key != 0 && Tap(key)) return (IntPtr)1;
            }
        }
        return CallNextHookEx(IntPtr.Zero, code, message, data);
    }


    private static bool ValidSideKeys(ushort front, ushort back) =>
        (front == 0 || front != back) &&
        SideChoices.Any(choice => choice.Key == front) &&
        SideChoices.Any(choice => choice.Key == back);

    private void ShowSettings()
    {
        using var dialog = new Form
        {
            Text = "マウス操作の設定", ClientSize = new Size(568, 470),
            FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false,
            MinimizeBox = false, StartPosition = FormStartPosition.CenterScreen
        };
        var tabs = new TabControl { Bounds = new Rectangle(12, 12, 544, 414) };
        var mouseTab = new TabPage("ボタン割り当て");
        var directionTab = new TabPage("方向調整");
        tabs.TabPages.AddRange([mouseTab, directionTab]);
        tabs.SelectedTab = directionTab;
        dialog.Controls.Add(tabs);

        string[] labels = ["手前のボタン", "奥のボタン", "ホイール上", "ホイール下", "ホイールクリック"];
        var selectors = new ComboBox[labels.Length];
        for (int i = 0; i < selectors.Length; i++)
        {
            mouseTab.Controls.Add(new Label
            {
                Text = labels[i],
                Bounds = new Rectangle(16, 21 + i * 38, 120, 24)
            });
            var selector = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Bounds = new Rectangle(145, 17 + i * 38, 167, 26)
            };
            var choices = i < 2 ? SideChoices : WheelChoices;
            selector.Items.AddRange(choices.Select(choice => choice.Label).ToArray());
            selector.SelectedIndex = Array.FindIndex(choices, choice => choice.Key == mouseKeys[i]);
            selectors[i] = selector;
            mouseTab.Controls.Add(selector);
        }
        using var descriptions = new ToolTip();
        int row = 0;
        TrackBar AddSlider(string title, int value, string unit, string description, int minimum = 0)
        {
            int y = 8 + row++ * 35;
            var label = new Label { Text = title, Bounds = new Rectangle(12, y + 7, 193, 24) };
            var valueLabel = new Label
            {
                Text = $"{value}{unit}", TextAlign = ContentAlignment.MiddleRight,
                Bounds = new Rectangle(464, y, 58, 30)
            };
            var slider = new TrackBar
            {
                Minimum = minimum, Maximum = 100, Value = value, SmallChange = 1, LargeChange = 10,
                TickFrequency = 10, AutoSize = false, Bounds = new Rectangle(210, y, 251, 35),
                AccessibleName = title, AccessibleDescription = description
            };
            slider.ValueChanged += (_, _) => valueLabel.Text = $"{slider.Value}{unit}";
            descriptions.SetToolTip(label, description);
            descriptions.SetToolTip(slider, description);
            directionTab.Controls.AddRange([label, slider, valueLabel]);
            return slider;
        }

        var drift = AddSlider("斜め補正", steeringOptions.DriftPercent, "%", "進行方向へ動くときに横ずれを吸収する強さです。");
        var startDistance = AddSlider("移動を始める距離", steeringOptions.StartDistance, " px", "左ボタンを押した位置から、移動として認識するまでの距離です。", minimum: 1);
        var postTurn = AddSlider("切り替え後の遊び", steeringOptions.PostTurnDistance, " px", "方向が切り替わってから次の切り替えを許すまでの距離です。");
        var turnMotion = AddSlider("直角に曲がる横ずれ", steeringOptions.TurnMotionDistance, " px", "斜め補正後に残った横ずれがこの距離に達すると、直角に曲がれます。");
        var midpoint = AddSlider("直角判定の進行軸の割合", steeringOptions.MidpointPercent, "%", "小さくすると直角に曲がりやすくなります。50%は開始点と現在位置の中点です。");
        var reverse = AddSlider("直進中の反転距離", steeringOptions.ReversePercent, "%", "今の方向に進んだ最大距離を基準に、逆方向へ引き戻す割合です。");
        var previousReverse = AddSlider("曲がる前の方向への反転距離", steeringOptions.PreviousAxisReversePercent, "%", "右から上へ曲がったあと、左へ反転するときなどに使う割合です。");
        var restore = AddSlider("曲がる前の方向に戻る距離", steeringOptions.RestoreDistance, " px", "右から上へ曲がったあと、下へ引いて右に戻るときなどの追加条件です。");
        var originTurnDistance = AddSlider("開始線を越えて曲がる前の距離", steeringOptions.OriginTurnMinDistance, " px", "ドラッグ開始線を越えて直角に曲がる前に、元の側で必要な移動量です。");
        var originReverse = new CheckBox
        {
            Text = "開始線を越えたら反転", Checked = steeringOptions.ReverseAtOrigin,
            Bounds = new Rectangle(12, 330, 250, 24)
        };
        var originTurn = new CheckBox
        {
            Text = "開始線を越えたら90度曲がる", Checked = steeringOptions.TurnAtOrigin,
            Bounds = new Rectangle(12, 357, 280, 24)
        };
        originTurnDistance.Enabled = originTurn.Checked;
        originTurn.CheckedChanged += (_, _) => originTurnDistance.Enabled = originTurn.Checked;
        directionTab.Controls.AddRange([originReverse, originTurn]);


        var save = new Button { Text = "保存", Bounds = new Rectangle(382, 432, 80, 29) };
        var cancel = new Button { Text = "閉じる", Bounds = new Rectangle(476, 432, 80, 29), DialogResult = DialogResult.Cancel };
        dialog.Controls.AddRange([save, cancel]);
        dialog.AcceptButton = save;
        dialog.CancelButton = cancel;
        save.Click += (_, _) =>
        {
            ushort front = SideChoices[selectors[0].SelectedIndex].Key;
            ushort back = SideChoices[selectors[1].SelectedIndex].Key;
            if (!ValidSideKeys(front, back))
            {
                MessageBox.Show(dialog, "手前と奥には別々のキーを選んでください。");
                return;
            }
            ushort[] keys = [front, back,
                WheelChoices[selectors[2].SelectedIndex].Key,
                WheelChoices[selectors[3].SelectedIndex].Key,
                WheelChoices[selectors[4].SelectedIndex].Key];
            var options = new SteeringOptions(
                DriftPercent: drift.Value, StartDistance: startDistance.Value,
                PostTurnDistance: postTurn.Value, TurnMotionDistance: turnMotion.Value,
                MidpointPercent: midpoint.Value, ReversePercent: reverse.Value,
                PreviousAxisReversePercent: previousReverse.Value, RestoreDistance: restore.Value,
                OriginTurnMinDistance: originTurnDistance.Value, ReverseAtOrigin: originReverse.Checked,
                TurnAtOrigin: originTurn.Checked);

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
                File.WriteAllLines(SettingsPath + ".tmp", keys.Select(key => key.ToString()).Concat(options.ToSettings()));
                File.Move(SettingsPath + ".tmp", SettingsPath, overwrite: true);
                mouseKeys = keys;
                steeringOptions = options;
                dialog.Close();
            }
            catch (IOException error) { MessageBox.Show(dialog, "保存できませんでした。\n" + error.Message); }
            catch (UnauthorizedAccessException error) { MessageBox.Show(dialog, "保存できませんでした。\n" + error.Message); }
        };
        ReleaseSide(0);
        ReleaseSide(1);
        dialog.ShowDialog();
    }

    private void ReleaseSide(int index)
    {
        if (heldSideKeys[index] == 0) return;
        SendKey(heldSideKeys[index], true);
        heldSideKeys[index] = 0;
    }

    private void StopGesture()
    {
        dragging = false;
        if (Capture) Capture = false;
        ReleaseDirection();
    }

    private void ReleaseDirection()
    {
        if (heldKey != 0)
        {
            SendKey(heldKey, true);
            heldKey = 0;
        }
    }

    private bool HoldKey(ushort key)
    {
        if (key != tapKey) return SendKey(key, false);
        tapKey = 0;
        return true;
    }

    private bool Tap(ushort key)
    {
        if (target == IntPtr.Zero || GetForegroundWindow() != target) return false;
        if (key == heldKey || heldSideKeys.Contains(key)) return true;
        ReleaseTap();
        if (!SendKey(key, false)) return false;
        tapKey = key;
        tapUntil = Environment.TickCount64 + 75;
        return true;
    }


    private void ReleaseTap()
    {
        if (tapKey == 0) return;
        SendKey(tapKey, true);
        tapKey = 0;
    }

    private bool SendKey(ushort key, bool up)
    {
        if (!up && (target == IntPtr.Zero || GetForegroundWindow() != target)) return false;
        return SendInput(1, [KeyboardInput(key, up)], Marshal.SizeOf<Input>()) == 1;
    }
    private static Input KeyboardInput(ushort key, bool up) => new()
    {
        Type = 1,
        Data = new InputData { Keyboard = new KeyInput
        {
            ScanCode = (ushort)(MapVirtualKey(key, 0) & 0xff),
            Flags = 8u | (up ? 2u : 0u) | (key is >= 0x21 and <= 0x28 ? 1u : 0u)
        }}
    };

    [StructLayout(LayoutKind.Sequential)]
    private struct Input { public uint Type; public InputData Data; }
    [StructLayout(LayoutKind.Explicit)]
    private struct InputData
    {
        [FieldOffset(0)] public KeyInput Keyboard;
        [FieldOffset(0)] public MouseInput Mouse;
    }
    [StructLayout(LayoutKind.Sequential)]
    private struct KeyInput { public ushort VirtualKey, ScanCode; public uint Flags, Time; public UIntPtr Extra; }
    [StructLayout(LayoutKind.Sequential)]
    private struct MouseInput { public int X, Y; public uint MouseData, Flags, Time; public UIntPtr Extra; }
    [StructLayout(LayoutKind.Sequential)]
    private struct NativePoint { public int X, Y; }
    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect { public int Left, Top, Right, Bottom; }

    private delegate IntPtr MouseHook(int code, IntPtr message, IntPtr data);
    [StructLayout(LayoutKind.Sequential)]
    private struct LowLevelMouseInput
    {
        public NativePoint Position;
        public uint MouseData, Flags, Time;
        public UIntPtr Extra;
    }

    [DllImport("user32.dll", EntryPoint = "SetWindowsHookExW", SetLastError = true)]
    private static extern IntPtr SetWindowsHookEx(int hook, MouseHook callback, IntPtr module, uint thread);
    [DllImport("user32.dll")] private static extern bool UnhookWindowsHookEx(IntPtr hook);
    [DllImport("user32.dll")] private static extern IntPtr CallNextHookEx(IntPtr hook, int code, IntPtr message, IntPtr data);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] private static extern IntPtr GetModuleHandle(string module);

    [DllImport("user32.dll")] private static extern short GetAsyncKeyState(int key);
    [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] private static extern bool IsWindow(IntPtr window);
    [DllImport("user32.dll")] private static extern bool IsIconic(IntPtr window);
    [DllImport("user32.dll")] private static extern bool GetClientRect(IntPtr window, out NativeRect rect);
    [DllImport("user32.dll")] private static extern bool ClientToScreen(IntPtr window, ref NativePoint point);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetClassName(IntPtr window, StringBuilder text, int capacity);
    [DllImport("user32.dll")] private static extern uint MapVirtualKey(uint code, uint mapping);
    [DllImport("user32.dll")] private static extern uint SendInput(uint count, Input[] inputs, int size);
}
