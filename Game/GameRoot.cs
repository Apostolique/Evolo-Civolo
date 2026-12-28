using System;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Apos.Input;
using Apos.Shapes;
using System.Text.Json.Serialization.Metadata;

namespace GameProject {
    public class GameRoot : Game {
        public GameRoot() {
            _graphics = new GraphicsDeviceManager(this) {
                GraphicsProfile = GraphicsProfile.HiDef,
                SupportedOrientations = DisplayOrientation.Portrait
            };
            IsMouseVisible = true;
            Content.RootDirectory = "Content";

            _settings = EnsureJson("Settings.json", SettingsContext.Default.Settings);
        }

        protected override void Initialize() {
            IsFixedTimeStep = true;
            _graphics.SynchronizeWithVerticalRetrace = _settings.IsVSync;

            if (_isPhone) {
                _graphics.IsFullScreen = true;
                _graphics.ApplyChanges();
            } else {
                Window.AllowUserResizing = true;
                _settings.IsFullscreen = _settings.IsFullscreen || _settings.IsBorderless;

                RestoreWindow();
                if (_settings.IsFullscreen) {
                    ApplyFullscreenChange(false);
                }
            }

            base.Initialize();
        }

        protected override void LoadContent() {
            _sb = new ShapeBatch(GraphicsDevice, ShapeFeatures.Text | ShapeFeatures.Gradients | ShapeFeatures.EllipsesAndPaths | ShapeFeatures.Clips | ShapeFeatures.Dashes);
            using (Stream ttf = TitleContainer.OpenStream($"{Content.RootDirectory}/lilita-one.ttf")) {
                _font = new ShapeFont(ttf);
            }
            _scene = new Scene(_sb, _font, new Sounds(), Save.Read());

            // What was on the graphics card can be gone after the game was in the background.
            Activated += (_, _) => Wake();
            GraphicsDevice.DeviceReset += (_, _) => Wake();

            InputHelper.Setup(this);
        }

        protected override void UnloadContent() {
            if (!_isPhone && !_settings.IsFullscreen) {
                SaveWindow();
            }

            _sky?.Dispose();
            SaveJson("Settings.json", _settings, SettingsContext.Default.Settings);

            base.UnloadContent();
        }

        protected override void Update(GameTime gameTime) {
            InputHelper.UpdateSetup(gameTime);

            if (_quit.Pressed())
                Exit();

            if (!_isPhone) {
                if (_toggleFullscreen.Pressed()) {
                    ToggleFullscreen();
                }
                if (_toggleBorderless.Pressed()) {
                    ToggleBorderless();
                }
            }

            Layout();
            _scene.Hand = (Pointer.Position - _offset) / _scale;
            _scene.Update((float)gameTime.ElapsedGameTime.TotalSeconds);
            Pace(gameTime);

            InputHelper.UpdateCleanup();
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime) {
            Matrix view = Matrix.CreateScale(_scale) * Matrix.CreateTranslation(_offset.X, _offset.Y, 0f);

            if (_skyIsLost || _scene.SkyIsOld) {
                _skyIsLost = false;
                GraphicsDevice.SetRenderTarget(_sky);
                GraphicsDevice.Clear(Color.Black);
                _scene.DrawSky(view);
                GraphicsDevice.SetRenderTarget(null);
            }

            GraphicsDevice.Clear(Color.Black);
            _sb.Begin(blendState: BlendState.Opaque);
            _sb.Draw(_sky, Vector2.Zero);
            _sb.End();
            _scene.Draw(view);

            base.Draw(gameTime);
        }

        // The scene is always as wide as a phone. Anything wider gets more sky on the sides.
        private void Layout() {
            int width = GraphicsDevice.PresentationParameters.BackBufferWidth;
            int height = GraphicsDevice.PresentationParameters.BackBufferHeight;
            if (_sky != null && _sky.Width == width && _sky.Height == height) return;

            _scale = MathF.Min(width / Scene.Width, height / Scene.MinHeight);
            _offset = new Vector2((width - Scene.Width * _scale) / 2f, 0f);
            _scene.Resize(height / _scale);

            _sky?.Dispose();
            _sky = new RenderTarget2D(GraphicsDevice, width, height);
            _skyIsLost = true;
        }

        /// <summary>
        /// Saves the battery. The game runs at 60 fps while something is happening, slower when nobody touches it,
        /// and stops drawing when it's been left alone.
        /// </summary>
        private void Pace(GameTime gameTime) {
            _idle = _scene.Busy ? 0f : _idle + (float)gameTime.ElapsedGameTime.TotalSeconds;

            int rate = _idle == 0f ? 60 : _idle < 20f ? 30 : _idle < _sleepAfter ? 15 : 10;
            TimeSpan time = TimeSpan.FromSeconds(1.0 / rate);
            if (TargetElapsedTime != time) TargetElapsedTime = time;

            if (_idle >= _sleepAfter && !_skyIsLost) SuppressDraw();
        }
        private void Wake() {
            _idle = 0f;
            _skyIsLost = true;
        }

        private void ToggleFullscreen() {
            bool oldIsFullscreen = _settings.IsFullscreen;

            if (_settings.IsBorderless) {
                _settings.IsBorderless = false;
            } else {
                _settings.IsFullscreen = !_settings.IsFullscreen;
            }

            ApplyFullscreenChange(oldIsFullscreen);
        }
        private void ToggleBorderless() {
            bool oldIsFullscreen = _settings.IsFullscreen;

            _settings.IsBorderless = !_settings.IsBorderless;
            _settings.IsFullscreen = _settings.IsBorderless;

            ApplyFullscreenChange(oldIsFullscreen);
        }

        public static string GetPath(string name) => Path.Combine(_isPhone ? Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) : AppDomain.CurrentDomain.BaseDirectory, name);
        public static T LoadJson<T>(string name, JsonTypeInfo<T> typeInfo) where T : new() {
            T json;
            string jsonPath = GetPath(name);

            if (File.Exists(jsonPath)) {
                json = JsonSerializer.Deserialize<T>(File.ReadAllText(jsonPath), typeInfo);
            } else {
                json = new T();
            }

            return json;
        }
        public static void SaveJson<T>(string name, T json, JsonTypeInfo<T> typeInfo) {
            string jsonPath = GetPath(name);
            string jsonString = JsonSerializer.Serialize(json, typeInfo);
            File.WriteAllText(jsonPath, jsonString);
        }
        public static T EnsureJson<T>(string name, JsonTypeInfo<T> typeInfo) where T : new() {
            T json;
            string jsonPath = GetPath(name);

            if (File.Exists(jsonPath)) {
                json = JsonSerializer.Deserialize<T>(File.ReadAllText(jsonPath), typeInfo);
            } else {
                json = new T();
                string jsonString = JsonSerializer.Serialize(json, typeInfo);
                File.WriteAllText(jsonPath, jsonString);
            }

            return json;
        }

        private void ApplyFullscreenChange(bool oldIsFullscreen) {
            if (_settings.IsFullscreen) {
                if (oldIsFullscreen) {
                    ApplyHardwareMode();
                } else {
                    SetFullscreen();
                }
            } else {
                UnsetFullscreen();
            }
        }
        private void ApplyHardwareMode() {
            _graphics.HardwareModeSwitch = !_settings.IsBorderless;
            _graphics.ApplyChanges();
        }
        private void SetFullscreen() {
            SaveWindow();

            _graphics.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
            _graphics.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;
            _graphics.HardwareModeSwitch = !_settings.IsBorderless;

            _graphics.IsFullScreen = true;
            _graphics.ApplyChanges();
        }
        private void UnsetFullscreen() {
            _graphics.IsFullScreen = false;
            RestoreWindow();
        }
        private void SaveWindow() {
            _settings.X = Window.ClientBounds.X;
            _settings.Y = Window.ClientBounds.Y;
            _settings.Width = Window.ClientBounds.Width;
            _settings.Height = Window.ClientBounds.Height;
        }
        private void RestoreWindow() {
            Window.Position = new Point(_settings.X, _settings.Y);
            _graphics.PreferredBackBufferWidth = _settings.Width;
            _graphics.PreferredBackBufferHeight = _settings.Height;
            _graphics.ApplyChanges();
        }

        static readonly bool _isPhone = OperatingSystem.IsAndroid();
        const float _sleepAfter = 90f;

        readonly GraphicsDeviceManager _graphics;
        ShapeBatch _sb;
        ShapeFont _font;
        Scene _scene;
        RenderTarget2D _sky;
        bool _skyIsLost;

        float _scale;
        Vector2 _offset;
        float _idle;

        readonly Settings _settings;

        ICondition _quit =
            new AnyCondition(
                new KeyboardCondition(Keys.Escape),
                new GamePadCondition(GamePadButton.Back, 0)
            );
        ICondition _toggleFullscreen =
            new AllCondition(
                new KeyboardCondition(Keys.LeftAlt),
                new KeyboardCondition(Keys.Enter)
            );
        ICondition _toggleBorderless = new KeyboardCondition(Keys.F11);
    }
}
