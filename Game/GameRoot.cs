using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Threading;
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
            // With a fixed time step, MonoGame wakes a phone up every millisecond to check if it's time for the next
            // frame. Rest waits in one go instead.
            IsFixedTimeStep = !_isPhone;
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
            _kit = new Kit(_sb, _font, new Sounds(), Save.Read());
            GoTo(_kit.Save.Place);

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

        /// <summary>Something touched the screen, so the next frame shouldn't wait.</summary>
        public void Nudge() => _nudged = _idle > 0f;

        protected override void Update(GameTime gameTime) {
            if (_isPhone) Rest();
            InputHelper.UpdateSetup(gameTime);

            if (_quit.Pressed()) {
                if (_kit.Save.Place == Place.Map) Exit();
                else GoTo(Place.Map);
            }

            if (!_isPhone) {
                if (_toggleFullscreen.Pressed()) {
                    ToggleFullscreen();
                }
                if (_toggleBorderless.Pressed()) {
                    ToggleBorderless();
                }
            }

            Layout();
            _stage.Hand = (Pointer.Position - _offset) / _scale;
            float dt = MathF.Min(0.1f, (float)gameTime.ElapsedGameTime.TotalSeconds);
            if (dt > 0f) _stage.Update(dt);
            if (_stage.Next is Place next) GoTo(next);
            Pace(dt);

            InputHelper.UpdateCleanup();
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime) {
            Matrix view = Matrix.CreateScale(_scale) * Matrix.CreateTranslation(_offset.X, _offset.Y, 0f);

            if (_skyIsLost || _stage.SkyIsOld) {
                _skyIsLost = false;
                GraphicsDevice.SetRenderTarget(_sky);
                GraphicsDevice.Clear(Color.Black);
                _stage.DrawSky(view);
                GraphicsDevice.SetRenderTarget(null);
            }

            GraphicsDevice.Clear(Color.Black);
            _sb.Begin(blendState: BlendState.Opaque);
            _sb.Draw(_sky, Vector2.Zero);
            _sb.End();
            _stage.Draw(view);

            base.Draw(gameTime);
        }

        /// <summary>Levels stay around once they're loaded, so going back to one is instant.</summary>
        private void GoTo(Place place) {
            if (!_stages.TryGetValue(place, out _stage)) {
                _stages[place] = _stage = place switch {
                    Place.House => new HouseStage(_kit),
                    Place.Island => new IslandStage(_kit),
                    Place.Egg => new EggStage(_kit),
                    Place.Flight => new FlightStage(_kit),
                    Place.Bottle => new BottleStage(_kit),
                    Place.Fridge => new FridgeStage(_kit),
                    Place.Snore => new SnoreStage(_kit),
                    Place.Metro => new MetroStage(_kit),
                    Place.Hair => new HairStage(_kit),
                    Place.Pickle => new PickleStage(_kit),
                    Place.Supper => new SupperStage(_kit),
                    Place.Honeymoon => new HoneymoonStage(_kit),
                    Place.Party => new PartyStage(_kit),
                    Place.Vanity => new VanityStage(_kit),
                    Place.Rainbow => new RainbowStage(_kit),
                    Place.Zoo => new ZooStage(_kit),
                    Place.Prison => new PrisonStage(_kit),
                    Place.Parcel => new ParcelStage(_kit),
                    Place.Garden => new GardenStage(_kit),
                    Place.Jam => new JamStage(_kit),
                    Place.Maze => new MazeStage(_kit),
                    Place.Portrait => new PortraitStage(_kit),
                    Place.Shadow => new ShadowStage(_kit),
                    Place.Tooth => new ToothStage(_kit),
                    Place.Map => new MapStage(_kit),
                    _ => new Scene(_kit),
                };
            }
            if (_sky != null) _stage.Resize(_sky.Height / _scale);
            _stage.Enter();
            _idle = 0f;

            if (_kit.Save.Place == place) return;
            _kit.Save.Place = place;
            _kit.Save.Write();
        }

        // The stage is always as wide as a phone. Anything wider gets more sky on the sides.
        private void Layout() {
            int width = GraphicsDevice.PresentationParameters.BackBufferWidth;
            int height = GraphicsDevice.PresentationParameters.BackBufferHeight;
            if (_sky != null && _sky.Width == width && _sky.Height == height) return;

            _scale = MathF.Min(width / Stage.Width, height / Stage.MinHeight);
            _offset = new Vector2((width - Stage.Width * _scale) / 2f, 0f);
            _stage.Resize(height / _scale);

            _sky?.Dispose();
            _sky = new RenderTarget2D(GraphicsDevice, width, height);
            _skyIsLost = true;
        }

        /// <summary>
        /// Saves the battery. The game runs at 60 fps while something is happening, slower when nobody touches it,
        /// and stops drawing when it's been left alone.
        /// </summary>
        private void Pace(float dt) {
            _idle = _stage.Busy ? 0f : _idle + dt;

            int rate = _idle == 0f ? 60 : _idle < 20f ? 30 : _idle < _sleepAfter ? 15 : 10;
            _frame = TimeSpan.FromSeconds(1.0 / rate);
            if (!_isPhone && TargetElapsedTime != _frame) TargetElapsedTime = _frame;

            if (_idle >= _sleepAfter && !_skyIsLost) SuppressDraw();
        }
        private void Rest() {
            // The screen's refresh takes care of the rest of the wait.
            TimeSpan early = TimeSpan.FromMilliseconds(_idle == 0f ? 7 : 3);
            TimeSpan wait = _frame - _sinceFrame.Elapsed - early;
            if (!_nudged && wait > TimeSpan.Zero) Thread.Sleep(wait);
            _nudged = false;
            _sinceFrame.Restart();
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
        Kit _kit;
        Stage _stage;
        readonly Dictionary<Place, Stage> _stages = [];
        RenderTarget2D _sky;
        bool _skyIsLost;

        float _scale;
        Vector2 _offset;
        float _idle;
        bool _nudged;
        TimeSpan _frame;
        readonly Stopwatch _sinceFrame = Stopwatch.StartNew();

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
