using System;
using Godot;

namespace Game.Scripts;

public partial class Mob : Node2D
{
    /// <summary>
    /// Speed of mob
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Speed can't be less than zero</exception>
    [Export]
    public int Speed
    {
        get => field;
        set
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, 0, nameof(Speed));
            field = value;
        }
    } = 250;
}