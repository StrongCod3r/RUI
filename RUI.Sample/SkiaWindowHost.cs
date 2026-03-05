using RUI.Core;
using RUI.Reactivity;
using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;
using SkiaSharp;

namespace RUI.Sample;

internal sealed class SkiaWindowHost : IDisposable
{
    private readonly UIRoot _ui;
    private readonly IWindow _window;

    private GL? _gl;
    private uint _vao;
    private uint _program;
    private uint _texture;
    private IInputContext? _input;
    private IDisposable? _renderSubscription;
    private SKBitmap? _surfaceBitmap;
    private SKCanvas? _surfaceCanvas;
    private int _surfaceWidth;
    private int _surfaceHeight;
    private int _framebufferWidth;
    private int _framebufferHeight;
    private bool _textureAllocated;
    private bool _isDirty = true;
    private bool _isRunning = true;
    private bool _isDisposed;

    public SkiaWindowHost(UIRoot ui, string title, Vector2D<int> size)
    {
        _ui = ui;

        var options = WindowOptions.Default;
        options.Title = title;
        options.Size = size;
        options.API = new GraphicsAPI(ContextAPI.OpenGL, ContextProfile.Core, ContextFlags.Default, new APIVersion(3, 3));
        options.ShouldSwapAutomatically = false;

        _window = Window.Create(options);
        _window.Load += OnLoad;
        _window.FramebufferResize += OnFramebufferResize;
        _window.Render += OnRender;
        _window.Closing += OnClosing;
    }

    public void Run()
    {
        _window.Initialize();
        _window.DoEvents();

        while (_isRunning)
        {
            _window.DoEvents();

            if (_isDirty)
                _window.DoRender();
            else
                Thread.Sleep(1);
        }
    }

    public void Dispose()
    {
        if (_isDisposed)
            return;

        _isDisposed = true;

        if (_gl is not null)
        {
            _gl.DeleteTexture(_texture);
            _gl.DeleteVertexArray(_vao);
            _gl.DeleteProgram(_program);
        }

        _input?.Dispose();
        _renderSubscription?.Dispose();
        _surfaceCanvas?.Dispose();
        _surfaceBitmap?.Dispose();
        _window.Dispose();
    }

    private void OnLoad()
    {
        _gl = GL.GetApi(_window);

        _vao = _gl.GenVertexArray();
        _gl.BindVertexArray(_vao);

        _program = CreateProgram(_gl);

        _texture = _gl.GenTexture();
        _gl.BindTexture(TextureTarget.Texture2D, _texture);
        _gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)GLEnum.Linear);
        _gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)GLEnum.Linear);
        _gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)GLEnum.ClampToEdge);
        _gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)GLEnum.ClampToEdge);

        _gl.UseProgram(_program);
        var samplerLocation = _gl.GetUniformLocation(_program, "uTexture");
        _gl.Uniform1(samplerLocation, 0);

        _input = _window.CreateInput();
        var initialFramebufferSize = _window.FramebufferSize;
        _framebufferWidth = initialFramebufferSize.X;
        _framebufferHeight = initialFramebufferSize.Y;

        if (_input.Mice.Count > 0)
        {
            _input.Mice[0].MouseDown += (_, button) =>
            {
                if (button != MouseButton.Left)
                    return;

                var position = _input.Mice[0].Position;
                _ui.PointerDown(position.X, position.Y);
            };
        }

        _renderSubscription = _ui.RenderRequested.Subscribe(_ => _isDirty = true);
    }

    private void OnFramebufferResize(Vector2D<int> size)
    {
        _gl?.Viewport(size);
        _framebufferWidth = size.X;
        _framebufferHeight = size.Y;
        _isDirty = true;
    }

    private void OnRender(double _)
    {
        if (_gl is null)
            return;

        if (!_isDirty)
            return;

        if (_framebufferWidth <= 0 || _framebufferHeight <= 0)
            return;

        if (_surfaceBitmap is null || _surfaceWidth != _framebufferWidth || _surfaceHeight != _framebufferHeight)
        {
            _surfaceCanvas?.Dispose();
            _surfaceBitmap?.Dispose();

            _surfaceBitmap = new SKBitmap(_framebufferWidth, _framebufferHeight, SKColorType.Bgra8888, SKAlphaType.Premul);
            _surfaceCanvas = new SKCanvas(_surfaceBitmap);
            _surfaceWidth = _framebufferWidth;
            _surfaceHeight = _framebufferHeight;
            _textureAllocated = false;
            _isDirty = true;
        }

        _ui.Root.Size(_framebufferWidth, _framebufferHeight);
        _surfaceCanvas!.Clear(SKColors.Transparent);
        _ui.Render(_surfaceCanvas, _framebufferWidth, _framebufferHeight);

        _gl.ActiveTexture(TextureUnit.Texture0);
        _gl.BindTexture(TextureTarget.Texture2D, _texture);

        unsafe
        {
            var pixels = _surfaceBitmap!.GetPixels().ToPointer();
            if (!_textureAllocated)
            {
                _gl.TexImage2D(TextureTarget.Texture2D, 0, InternalFormat.Rgba8, (uint)_framebufferWidth, (uint)_framebufferHeight, 0, PixelFormat.Bgra, PixelType.UnsignedByte, pixels);
                _textureAllocated = true;
            }
            else
            {
                _gl.TexSubImage2D(TextureTarget.Texture2D, 0, 0, 0, (uint)_framebufferWidth, (uint)_framebufferHeight, PixelFormat.Bgra, PixelType.UnsignedByte, pixels);
            }
        }

        _gl.Clear(ClearBufferMask.ColorBufferBit);
        _gl.UseProgram(_program);
        _gl.BindVertexArray(_vao);
        _gl.DrawArrays(PrimitiveType.Triangles, 0, 3);
        _window.SwapBuffers();
        _isDirty = false;
    }

    private void OnClosing()
    {
        _isRunning = false;
    }

    private static uint CreateProgram(GL gl)
    {
        const string vertexShaderSource = """
            #version 330 core
            out vec2 vUv;

            void main()
            {
                vec2 positions[3] = vec2[](
                    vec2(-1.0, -1.0),
                    vec2( 3.0, -1.0),
                    vec2(-1.0,  3.0)
                );

                vec2 p = positions[gl_VertexID];
                vUv = vec2((p.x + 1.0) * 0.5, 1.0 - ((p.y + 1.0) * 0.5));
                gl_Position = vec4(p, 0.0, 1.0);
            }
            """;

        const string fragmentShaderSource = """
            #version 330 core
            in vec2 vUv;
            out vec4 fragColor;

            uniform sampler2D uTexture;

            void main()
            {
                fragColor = texture(uTexture, vUv);
            }
            """;

        var vertex = Compile(gl, ShaderType.VertexShader, vertexShaderSource);
        var fragment = Compile(gl, ShaderType.FragmentShader, fragmentShaderSource);

        var program = gl.CreateProgram();
        gl.AttachShader(program, vertex);
        gl.AttachShader(program, fragment);
        gl.LinkProgram(program);

        gl.GetProgram(program, ProgramPropertyARB.LinkStatus, out var status);
        if (status == 0)
            throw new InvalidOperationException(gl.GetProgramInfoLog(program));

        gl.DeleteShader(vertex);
        gl.DeleteShader(fragment);

        return program;
    }

    private static uint Compile(GL gl, ShaderType type, string source)
    {
        var shader = gl.CreateShader(type);
        gl.ShaderSource(shader, source);
        gl.CompileShader(shader);
        gl.GetShader(shader, ShaderParameterName.CompileStatus, out var status);

        if (status == 0)
            throw new InvalidOperationException(gl.GetShaderInfoLog(shader));

        return shader;
    }
}
