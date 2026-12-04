using Arch.Samples.Simulation;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Arch.Samples.Rendering;

/// <summary>
///     The <see cref="Hud"/> class
///     shows how the simulation performs and what the user can do. The text is drawn into a texture that is only updated a few times per second.
/// </summary>
public sealed class Hud
{
    private const int TextScale = 2;
    private const float RefreshSeconds = 0.25f;

    private static readonly Color Background = new(0, 0, 0, 170);
    private static readonly Color Title = new(255, 200, 90);
    private static readonly Color Heading = new(120, 170, 255);
    private static readonly Color Text = new(235, 235, 235);
    private static readonly Color Dim = new(150, 150, 160);

    private static readonly string[] Controls =
    {
        "LEFT MOUSE   ATTRACT",
        "RIGHT MOUSE  REPEL",
        "SPACE        EMIT A BURST",
        "F / G        FREEZE / THAW",
        "UP / DOWN    +/- 50000 PARTICLES",
        "1 2 3 4      MOVEMENT MODE",
        "R            RESET   H  HIDE THIS",
    };

    private readonly GraphicsDevice _device;
    private Texture2D? _texture;
    private float _secondsSinceRefresh = RefreshSeconds;

    /// <summary>
    ///     Initializes a new instance of the <see cref="Hud"/> class.
    /// </summary>
    /// <param name="device">The <see cref="GraphicsDevice"/> the texture is created on.</param>
    public Hud(GraphicsDevice device)
    {
        _device = device;
    }

    /// <summary>
    ///     If the display is shown.
    /// </summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>
    ///     Redraws the text if it is time to, which is a few times per second.
    /// </summary>
    /// <param name="deltaSeconds">The seconds since the last frame.</param>
    /// <param name="simulation">The simulation to report.</param>
    /// <param name="frames">The measurements of the frames.</param>
    public void Update(float deltaSeconds, ParticleSimulation simulation, FrameStatistics frames)
    {
        _secondsSinceRefresh += deltaSeconds;
        if (_secondsSinceRefresh < RefreshSeconds)
        {
            return;
        }

        _secondsSinceRefresh = 0f;
        UpdateTexture(PixelFont.Render(BuildLines(simulation, frames), TextScale, Background));
    }

    /// <summary>
    ///     Draws the display into the corner of the screen.
    /// </summary>
    /// <param name="batch">The <see cref="SpriteBatch"/> to draw with.</param>
    public void Draw(SpriteBatch batch)
    {
        if (!IsVisible || _texture is null)
        {
            return;
        }

        batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp);
        batch.Draw(_texture, new Vector2(12, 12), Color.White);
        batch.End();
    }

    private static List<HudLine> BuildLines(ParticleSimulation simulation, FrameStatistics frames)
    {
        var lines = new List<HudLine>
        {
            new("ARCH PARTICLE SHOWCASE", Title),
            new($"PARTICLES {simulation.ParticleCount}   FROZEN {simulation.FrozenCount}   BURST {simulation.BurstCount}", Text),
            new($"{frames.FramesPerSecond:0} FPS   UPDATE {frames.UpdateMilliseconds:0.00} MS   DRAW {frames.DrawMilliseconds:0.00} MS", Text),
            new(string.Empty, Text),
            new("SYSTEMS", Heading)
        };

        lines.AddRange(simulation.Timings.Select(timing => new HudLine($"{timing.System.Name,-40}{timing.Milliseconds,6:0.00} MS", Text)));

        lines.Add(new HudLine(string.Empty, Text));
        lines.Add(new HudLine("CONTROLS", Heading));
        lines.AddRange(Controls.Select(control => new HudLine(control, Dim)));
        return lines;
    }

    private void UpdateTexture(TextBitmap bitmap)
    {
        if (_texture is null || _texture.Width != bitmap.Width || _texture.Height != bitmap.Height)
        {
            _texture?.Dispose();
            _texture = new Texture2D(_device, bitmap.Width, bitmap.Height);
        }

        _texture.SetData(bitmap.Pixels);
    }
}
