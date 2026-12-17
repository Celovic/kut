using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Kut.Input
{
    /// <summary>
    /// Oyuncu girişleri (03_OYNANIS §2). Gamepad + klavye/fare bağlamaları kodda tanımlıdır.
    /// Dokunmatik kontroller Input System "On-Screen" bileşenleriyle sanal gamepad'e yazar (aynı eylemler çalışır).
    /// Kamera kontrolü yoktur (yönetmen kamerası).
    /// </summary>
    public sealed class KutInput : IDisposable
    {
        readonly InputActionMap _map;
        public readonly InputAction Move, Light, Heavy, Jump, Dodge, Block, Grab, Magic;

        public KutInput()
        {
            _map = new InputActionMap("Oyuncu");

            Move = _map.AddAction("Hareket", InputActionType.Value);
            Move.AddBinding("<Gamepad>/leftStick");
            Move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");

            Light = Button("Hafif",   "<Gamepad>/buttonWest",  "<Keyboard>/j", "<Mouse>/leftButton");
            Heavy = Button("Agir",    "<Gamepad>/buttonNorth", "<Keyboard>/k", "<Mouse>/rightButton");
            Jump  = Button("Zipla",   "<Gamepad>/buttonSouth", "<Keyboard>/space");
            Dodge = Button("Kacis",   "<Gamepad>/buttonEast",  "<Keyboard>/leftShift");
            Block = Button("Blok",    "<Gamepad>/leftShoulder","<Keyboard>/q");
            Grab  = Button("Yakala",  "<Gamepad>/rightShoulder","<Keyboard>/e");
            Magic = Button("Buyu",    "<Gamepad>/rightTrigger","<Keyboard>/r");

            _map.Enable();
        }

        InputAction Button(string name, params string[] paths)
        {
            var a = _map.AddAction(name, InputActionType.Button);
            foreach (var p in paths) a.AddBinding(p);
            return a;
        }

        /// <summary>Ölü bölge uygulanmış hareket (büyüklük 0..1).</summary>
        public Vector2 MoveVector
        {
            get
            {
                var v = Move.ReadValue<Vector2>();
                float m = v.magnitude;
                if (m < 0.15f) return Vector2.zero;
                return v / m * Mathf.InverseLerp(0.15f, 1f, Mathf.Min(m, 1f));
            }
        }

        public void SetEnabled(bool on) { if (on) _map.Enable(); else _map.Disable(); }

        public void Dispose() { _map.Disable(); _map.Dispose(); }
    }
}
