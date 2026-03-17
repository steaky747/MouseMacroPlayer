using System;

namespace MouseMacroPlayer
{
    public enum EventType
    {
        MouseClick,
        MouseMove,
        KeyPress,
        KeyRelease,
        Delay
    }

    public enum MouseButton
    {
        Left,
        Right,
        Middle
    }

    public class MacroEvent
    {
        public EventType EventType { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int KeyCode { get; set; }
        public MouseButton Button { get; set; }
        public long Timestamp { get; set; }
        public int Delay { get; set; }

        public MacroEvent()
        {
        }

        public MacroEvent(EventType eventType, int x, int y, MouseButton button, long timestamp)
        {
            EventType = eventType;
            X = x;
            Y = y;
            Button = button;
            Timestamp = timestamp;
        }

        public MacroEvent(EventType eventType, int keyCode, long timestamp)
        {
            EventType = eventType;
            KeyCode = keyCode;
            Timestamp = timestamp;
        }

        public override string ToString()
        {
            switch (EventType)
            {
                case EventType.MouseClick:
                    return $"[{Timestamp}ms] Mouse Click ({Button}) at ({X}, {Y})";
                case EventType.MouseMove:
                    return $"[{Timestamp}ms] Mouse Move to ({X}, {Y})";
                case EventType.KeyPress:
                    return $"[{Timestamp}ms] Key Press: {KeyCode}";
                case EventType.KeyRelease:
                    return $"[{Timestamp}ms] Key Release: {KeyCode}";
                case EventType.Delay:
                    return $"[{Timestamp}ms] Delay: {Delay}ms";
                default:
                    return base.ToString();
            }
        }
    }
}
