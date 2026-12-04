using Arch.Samples.Simulation;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Arch.Samples.Showcase;

/// <summary>
///     The <see cref="Controls"/> class
///     turns the keyboard and the mouse into the <see cref="FrameInput"/> of the simulation, and tells which keys were pressed since the last frame.
/// </summary>
public sealed class Controls
{
    private KeyboardState _keyboard;
    private KeyboardState _previousKeyboard;
    private MouseState _mouse;

    /// <summary>
    ///     Reads the state of the devices. Call it once per frame, before anything else asks about them.
    /// </summary>
    public void Poll()
    {
        _previousKeyboard = _keyboard;
        _keyboard = Keyboard.GetState();
        _mouse = Mouse.GetState();
    }

    /// <summary>
    ///     If the user wants to leave.
    /// </summary>
    public bool WantsToExit => _keyboard.IsKeyDown(Keys.Escape);

    /// <summary>
    ///     Checks if a key went down since the last frame, which is what a toggle or a one-time action needs.
    /// </summary>
    /// <param name="key">The key.</param>
    /// <returns>True if the key was just pressed.</returns>
    public bool WasPressed(Keys key)
    {
        return _keyboard.IsKeyDown(key) && _previousKeyboard.IsKeyUp(key);
    }

    /// <summary>
    ///     Describes what the user does in this frame.
    /// </summary>
    /// <param name="deltaSeconds">The seconds since the last frame.</param>
    /// <param name="bounds">The area of the screen.</param>
    /// <returns>The <see cref="FrameInput"/>.</returns>
    public FrameInput ToFrameInput(float deltaSeconds, Rectangle bounds)
    {
        return new FrameInput(
            deltaSeconds,
            bounds,
            _mouse.Position.ToVector2(),
            Attract: _mouse.LeftButton == ButtonState.Pressed,
            Repel: _mouse.RightButton == ButtonState.Pressed,
            Emit: _keyboard.IsKeyDown(Keys.Space),
            Freeze: _keyboard.IsKeyDown(Keys.F),
            Thaw: _keyboard.IsKeyDown(Keys.G),
            PopulationChange: GetPopulationChange());
    }

    private int GetPopulationChange()
    {
        if (WasPressed(Keys.Up))
        {
            return SimulationSettings.PopulationStep;
        }

        return WasPressed(Keys.Down) ? -SimulationSettings.PopulationStep : 0;
    }
}
