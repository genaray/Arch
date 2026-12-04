using Arch.Core;
using Arch.Samples.Simulation;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Arch.Samples.Rendering;

/// <summary>
///     The <see cref="ParticleRenderer"/> class
///     draws every particle as a small square.
/// </summary>
/// <remarks>
///     <para>
///         It does not send one sprite per particle to the graphics card. That costs more than simulating the particles, hundreds of thousands of <see cref="SpriteBatch"/> calls take longer than the whole update.
///         Instead it draws into an array of pixels on the CPU, reading the positions and colors straight out of the chunks of the world as spans, and uploads the finished image as a single texture.
///     </para>
///     <para>
///         That also makes the frame rate independent of the graphics driver, which matters where OpenGL is emulated.
///     </para>
/// </remarks>
public sealed class ParticleRenderer : IDisposable
{
    private static readonly Color Background = new(8, 8, 16);
    private static readonly QueryDescription DrawnParticles = new QueryDescription().WithAll<Position, Tint>();

    private readonly SpriteBatch _batch;
    private readonly Texture2D _frame;
    private readonly Color[] _pixels;
    private readonly int _width;
    private readonly int _height;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ParticleRenderer"/> class.
    /// </summary>
    /// <param name="device">The <see cref="GraphicsDevice"/> the image is uploaded to.</param>
    /// <param name="batch">The <see cref="SpriteBatch"/> that puts the image on the screen.</param>
    public ParticleRenderer(GraphicsDevice device, SpriteBatch batch)
    {
        _batch = batch;
        _width = device.Viewport.Width;
        _height = device.Viewport.Height;
        _pixels = new Color[_width * _height];
        _frame = new Texture2D(device, _width, _height);
    }

    /// <summary>
    ///     Draws all particles of a world.
    /// </summary>
    /// <param name="world">The <see cref="World"/> holding the particles.</param>
    public void Draw(World world)
    {
        Rasterize(world);
        _frame.SetData(_pixels);

        _batch.Begin(SpriteSortMode.Deferred, BlendState.Opaque, SamplerState.PointClamp);
        _batch.Draw(_frame, Vector2.Zero, Color.White);
        _batch.End();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _frame.Dispose();
    }

    private void Rasterize(World world)
    {
        Array.Fill(_pixels, Background);

        foreach (ref var chunk in world.Query(in DrawnParticles))
        {
            chunk.GetSpan<Position, Tint>(out var positions, out var tints);
            for (var index = 0; index < positions.Length; index++)
            {
                Plot(positions[index].Value, tints[index].Value);
            }
        }
    }

    /// <summary>
    ///     Draws a particle as a square of two by two pixels, particles outside of the image are skipped.
    /// </summary>
    private void Plot(Vector2 position, Color color)
    {
        var x = (int)position.X;
        var y = (int)position.Y;
        if ((uint)x >= (uint)(_width - 1) || (uint)y >= (uint)(_height - 1))
        {
            return;
        }

        var pixel = (y * _width) + x;
        _pixels[pixel] = color;
        _pixels[pixel + 1] = color;
        _pixels[pixel + _width] = color;
        _pixels[pixel + _width + 1] = color;
    }
}
