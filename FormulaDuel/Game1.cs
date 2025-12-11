using MGLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using System;
using System.Collections.Generic;

namespace FormulaDuel
{
    public class Game1 : Game
    {
        GraphicsDeviceManager _graphics;
        SpriteBatch _sb;

        /// Defines the different AI behavioral states for boss opponents
        public enum BossAIState
        {
            Racing,
            Aggressive,
            Defensive
        }

        /// Defines the different game states for the overall game flow
        public enum GameState
        {
            MainMenu,
            Countdown,
            Playing,
            GameOver
        }

        // Game state management
        private GameState _currentGameState = GameState.MainMenu;

        // Graphics and UI assets
        private Texture2D _logoSprite;
        private Texture2D _menuBackground;
        private Texture2D _trackBackground;
        private Texture2D _trackMask;
        private Color[] _trackMaskData;
        private Texture2D _pixel;
        private Texture2D _grassTexture;
        private Texture2D _playerCarSprite;
        private Texture2D _bossCarSprite;
        private Texture2D _bossCarSprite2;

        // Audio assets
        private Song _menuMusic;
        private Song _gameMusic;
        private SoundEffect _collisionSound;
        private SoundEffect _drsSound;
        private SoundEffect _lapSound;

        // Fonts
        private SpriteFont _uiFont;
        private SpriteFont _pixelFont;

        // Menu state
        private float _menuFlashTimer = 0f;
        private bool _menuTextVisible = true;

        // Race countdown
        private bool _raceStarted = false;
        private float _countdownTimer = 3f;
        private string _countdownText = "3";

        // Screen and track boundaries
        private Rectangle _screenRect;
        private Rectangle _trackRect;
        private Rectangle _startFinishRect;
        private Rectangle _drsZone;
        private Rectangle _drsZone2;

        // Car entities
        private Car _playerCar;
        private Car _bossCar;
        private Car _bossCar2;

        // DRS state (speed boost basically for non F1 fans)
        private bool _drsActive = false;
        private bool _drsAvailable = true;
        private float _drsTimeRemaining = 0f;
        private float _drsCooldownRemaining = 0f;
        private bool _drsKeyWasDownLastFrame = false;

        // Speed configuration
        private float _baseOnTrackSpeed = 100f;
        private float _baseOffTrackSpeed = 50f;

        // Lap tracking
        private int _playerLap = 0;
        private float _currentLapTime = 0f;
        private float _bestLapTime = float.MaxValue;
        private bool _wasOnStartLine = false;

        // Race timing
        private float _raceTimeRemaining = 180f;

        // Game control state
        private bool _isPaused = false;
        private bool _gameOver = false;
        private bool _escWasDownLastFrame = false;
        private bool _spaceWasDownLastFrame = false;

        // Collision effects
        private bool _screenShakeActive = false;
        private float _screenShakeTime = 0f;
        private float _screenShakeIntensity = 0f;
        private bool _collisionFlashActive = false;
        private float _collisionFlashTime = 0f;
        private Vector2 _collisionFlashPosition;
        private Random _random = new Random();

        // Collision slowdown effects
        private float _playerCollisionSlowdown = 1f;
        private float _bossCollisionSlowdown = 1f;
        private float _bossCollisionSlowdown2 = 1f;

        // Boss lap tracking
        private int _boss1Laps = 0;
        private int _boss2Laps = 0;
        private bool _boss1OnLine = false;
        private bool _boss2OnLine = false;
        private int _playerFinalLaps = 0;

        // Boss AI system
        private BossAIState _bossState = BossAIState.Racing;
        private BossAIState _bossState2 = BossAIState.Racing;
        private BossAIBehaviour _bossAIBehaviour;
        private BossAIBehaviour _bossAIBehaviour2;
        private float _behaviorCheckTimer = 0f;

        // AI agents and pathfinding
        private Agent _bossAgent;
        private Agent _bossAgent2;
        private List<ITargetable> _bossPath = new List<ITargetable>();
        private List<ICollidable> _avoidCollidables = new List<ICollidable>();
        private List<Vector2> _bossWhiskers = new List<Vector2>();

        // Obstacles
        private List<Rectangle> _obstacles = new List<Rectangle>();

        // Visual effects systems
        private ParticleSystem _particleSystem;
        private Minimap _minimap;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            _graphics.PreferredBackBufferWidth = 1280;
            _graphics.PreferredBackBufferHeight = 720;
        }

        protected override void Initialize()
        {
            base.Initialize();

            _screenRect = new Rectangle(0, 0,
                _graphics.PreferredBackBufferWidth,
                _graphics.PreferredBackBufferHeight);

            _trackRect = new Rectangle(0, 0, 1280, 720);

            BuildBossPathFromTrack();

            // Define DRS activation zones on track
            _drsZone = new Rectangle(670, 243, 199, 69);
            _drsZone2 = new Rectangle(554, 583, 181, 63);

            // Define start/finish line for lap detection
            _startFinishRect = new Rectangle(628, 228, 34, 110);

            _obstacles.Clear();

            // Load visual assets
            _grassTexture = Content.Load<Texture2D>("Grass");
            _menuBackground = Content.Load<Texture2D>("MenuBackground");
            _uiFont = Content.Load<SpriteFont>("font");
            _pixelFont = Content.Load<SpriteFont>("PixelFont");

            _playerCarSprite = Content.Load<Texture2D>("PlayerCar");
            _bossCarSprite = Content.Load<Texture2D>("BossCar");
            _bossCarSprite2 = Content.Load<Texture2D>("BossCar2");

            // Initialize particle system for visual effects
            _particleSystem = new ParticleSystem(_pixel);

            // Initialize minimap 
            _minimap = new Minimap(
                new Rectangle(1050, 550, 200, 150),
                new Rectangle(0, 0, 1280, 720),
                _pixel,
                _trackBackground
            );

            // Create player car at starting position
            _playerCar = new Car(
                new Vector2(584, 300),
                Color.Red
            );

            // Create boss cars at starting positions
            _bossCar = new Car(
                new Vector2(554, 260),
                Color.Blue
            );

            _bossCar2 = new Car(
                new Vector2(533, 291),
                Color.Green
            );

            // Initialize rotation for all cars
            _playerCar.Rotation = 0f;
            _bossCar.Rotation = 0f;
            _bossCar2.Rotation = 0f;

            _obstacles.Clear();
            _avoidCollidables.Clear();

            // Create collision objects for obstacles
            foreach (var obs in _obstacles)
            {
                _avoidCollidables.Add(new ObstacleCollider(obs));
            }

            CreateBossAgent();
        }




        private void StartGame()
        {
            _currentGameState = GameState.Countdown;

            // Switch to race music
            MediaPlayer.Stop();
            MediaPlayer.Volume = 0.1f;
            MediaPlayer.Play(_gameMusic);

            // Reset car positions and rotations
            _playerCar.Position = new Vector2(584, 300);
            _playerCar.Rotation = 0f;

            _bossCar.Position = new Vector2(554, 260);
            _bossCar.Rotation = 0f;

            _bossCar2.Position = new Vector2(533, 291);
            _bossCar2.Rotation = 0f;

            // Reset race state
            _raceTimeRemaining = 180f;
            _playerLap = 0;
            _boss1Laps = 0;
            _boss2Laps = 0;
            _currentLapTime = 0f;
            _bestLapTime = float.MaxValue;
            _gameOver = false;
            _isPaused = false;

            // Reset DRS state
            _drsActive = false;
            _drsAvailable = true;
            _drsTimeRemaining = 0f;
            _drsCooldownRemaining = 0f;

            // Reset countdown
            _raceStarted = false;
            _countdownTimer = 3f;
            _countdownText = "3";
        }

        private void CreateBossAgent()
        {
            // Create first boss agent
            _bossAIBehaviour = new BossAIBehaviour(_bossPath, new PlayerTarget(_playerCar), 35f);
            Vector2 startPos = new Vector2(554, 260);
            float heading = 0f;
            _bossAgent = new Agent(startPos, heading, _bossAIBehaviour, this);
            _bossAgent.MaxSpeed = 100f;

            // Create second boss agent
            _bossAIBehaviour2 = new BossAIBehaviour(_bossPath, new PlayerTarget(_playerCar), 35f);
            Vector2 startPos2 = new Vector2(533, 291);
            _bossAgent2 = new Agent(startPos2, heading, _bossAIBehaviour2, this);
            _bossAgent2.MaxSpeed = 80f;
        }

        private void ResolveCircleAabb(Car car, Rectangle rect)
        {
            Vector2 c = car.Position;
            float radius = 0.5f * System.MathF.Max(car.Size.X, car.Size.Y);

            // Find closest point on rectangle to circle
            float closestX = MathHelper.Clamp(c.X, rect.Left, rect.Right);
            float closestY = MathHelper.Clamp(c.Y, rect.Top, rect.Bottom);
            Vector2 closest = new Vector2(closestX, closestY);

            Vector2 diff = c - closest;
            float dist2 = diff.LengthSquared();

            // Check for collision
            if (dist2 < radius * radius && dist2 > 0f)
            {
                float dist = System.MathF.Sqrt(dist2);
                Vector2 n = diff / dist;
                float penetration = radius - dist;
                car.Position += n * penetration;
            }
        }

        private void BuildBossPathFromTrack()
        {
            _bossPath = new List<ITargetable>();

            // Define waypoints along the racing line
            _bossPath.Add(new Waypoint(new Vector2(701, 277)));
            _bossPath.Add(new Waypoint(new Vector2(782, 282)));
            _bossPath.Add(new Waypoint(new Vector2(857, 259)));
            _bossPath.Add(new Waypoint(new Vector2(910, 191)));
            _bossPath.Add(new Waypoint(new Vector2(988, 226)));
            _bossPath.Add(new Waypoint(new Vector2(988, 341)));
            _bossPath.Add(new Waypoint(new Vector2(988, 434)));
            _bossPath.Add(new Waypoint(new Vector2(977, 512)));
            _bossPath.Add(new Waypoint(new Vector2(915, 603)));
            _bossPath.Add(new Waypoint(new Vector2(787, 599)));
            _bossPath.Add(new Waypoint(new Vector2(669, 615)));  
            _bossPath.Add(new Waypoint(new Vector2(561, 609)));
            _bossPath.Add(new Waypoint(new Vector2(426, 583)));
            _bossPath.Add(new Waypoint(new Vector2(297, 530)));
            _bossPath.Add(new Waypoint(new Vector2(278, 416)));
            _bossPath.Add(new Waypoint(new Vector2(367, 312)));
            _bossPath.Add(new Waypoint(new Vector2(380, 210)));
            _bossPath.Add(new Waypoint(new Vector2(435, 118)));
            _bossPath.Add(new Waypoint(new Vector2(528, 154)));
            _bossPath.Add(new Waypoint(new Vector2(552, 248)));
        }


        private void ResolvePlayerBossCollision()
        {
            Vector2 p = _playerCar.Position;
            Vector2 b = _bossCar.Position;

            float rPlayer = 0.5f * System.MathF.Min(_playerCar.Size.X, _playerCar.Size.Y);
            float rBoss = 0.5f * System.MathF.Min(_bossCar.Size.X, _bossCar.Size.Y);
            float rSum = rPlayer + rBoss;

            Vector2 diff = p - b;
            float dist2 = diff.LengthSquared();

            if (dist2 <= 0f)
            {
                diff = new Vector2(0f, -1f);
                dist2 = 1f;
            }

            if (dist2 < rSum * rSum)
            {
                float dist = System.MathF.Sqrt(dist2);
                Vector2 normal = diff / dist;
                float penetration = rSum - dist;

                // Separate the cars
                _playerCar.Position += normal * penetration;

                // Calculate impact strength for collision effects
                Vector2 relativeVelocity = Vector2.Zero;
                if (_bossAgent != null)
                {
                    Vector2 playerVel = Vector2.Zero;
                    Vector2 bossVel = _bossAgent.Velocity;
                    relativeVelocity = bossVel;
                }

                float impactStrength = relativeVelocity.Length() / 300f;
                impactStrength = MathHelper.Clamp(impactStrength, 0.3f, 1.0f);

                TriggerCollisionEffects(_playerCar.Position, impactStrength);

                // Apply slowdown effect to both cars
                _playerCollisionSlowdown = 0.6f;
                _bossCollisionSlowdown = 0.6f;
            }
        }

        private void ResolveBossToBossCollision()
        {
            Vector2 b1 = _bossCar.Position;
            Vector2 b2 = _bossCar2.Position;

            float r1 = 0.5f * System.MathF.Min(_bossCar.Size.X, _bossCar.Size.Y);
            float r2 = 0.5f * System.MathF.Min(_bossCar2.Size.X, _bossCar2.Size.Y);
            float rSum = r1 + r2;

            Vector2 diff = b1 - b2;
            float dist2 = diff.LengthSquared();

            if (dist2 <= 0f)
            {
                diff = new Vector2(0f, -1f);
                dist2 = 1f;
            }

            if (dist2 < rSum * rSum)
            {
                float dist = System.MathF.Sqrt(dist2);
                Vector2 normal = diff / dist;
                float penetration = rSum - dist;

                // Push both cars apart equally
                _bossCar.Position += normal * (penetration * 0.5f);
                _bossCar2.Position -= normal * (penetration * 0.5f);

                // Apply slowdown effect
                _bossCollisionSlowdown = 0.8f;
                _bossCollisionSlowdown2 = 0.8f;
            }
        }

        // Triggers visual and audio effects for collisions
        private void TriggerCollisionEffects(Vector2 collisionPosition, float intensity)
        {
            _screenShakeActive = true;
            _screenShakeTime = 0.2f;
            _screenShakeIntensity = 5f * intensity;

            _collisionFlashActive = true;
            _collisionFlashTime = 0.15f;
            _collisionFlashPosition = collisionPosition;
        }

        // Checks if a position is on the track using the track mask png I made on photohsop
        private bool IsOnTrack(Vector2 position)
        {
            int x = (int)position.X;
            int y = (int)position.Y;

            if (x < 0 || x >= _trackMask.Width || y < 0 || y >= _trackMask.Height)
                return false;

            int index = y * _trackMask.Width + x;
            Color pixelColor = _trackMaskData[index];

            return pixelColor.R > 128;
        }

        private void UpdateBossAI(float dt)
        {
            _behaviorCheckTimer += dt;
            if (_behaviorCheckTimer < 0.5f) return;
            _behaviorCheckTimer = 0f;

            float distanceToPlayer = Vector2.Distance(_bossCar.Position, _playerCar.Position);

            BossAIState newState = _bossState;

            // Determine new state based on distance
            if (distanceToPlayer < 120f)
            {
                newState = BossAIState.Aggressive;
            }
            else if (distanceToPlayer < 300f)
            {
                newState = BossAIState.Defensive;
            }
            else
            {
                newState = BossAIState.Racing;
            }

            if (newState != _bossState)
            {
                _bossState = newState;
                SwitchBossBehavior();
            }
        }


        // Switches boss AI behavior and adjusts speed/color depending on the state but that doesn't work anymore because 
        // I uploaded my sprites and in the beginning it was just a rectangle that changed colours so I added a text on top that says what state the boss is in
        private void SwitchBossBehavior()
        {
            switch (_bossState)
            {
                case BossAIState.Racing:
                    _bossAIBehaviour.CurrentMode = BossAIMode.Racing;
                    ITargetable nearestWaypoint = FindClosestWaypoint(_bossCar.Position);
                    _bossAgent.MaxSpeed = 100f;
                    _bossCar.Color = Color.Blue;
                    break;

                case BossAIState.Aggressive:
                    _bossAIBehaviour.CurrentMode = BossAIMode.Aggressive;
                    _bossAgent.MaxSpeed = 160f;
                    _bossCar.Color = Color.Red;
                    break;

                case BossAIState.Defensive:
                    _bossAIBehaviour.CurrentMode = BossAIMode.Defensive;
                    _bossAgent.MaxSpeed = 80f;
                    _bossCar.Color = Color.Yellow;
                    break;
            }
        }
        private void UpdateBossAI2(float dt)
        {
            _bossState2 = BossAIState.Racing;
            _bossAIBehaviour2.CurrentMode = BossAIMode.Racing;
            _bossAgent2.MaxSpeed = 95f * _bossCollisionSlowdown2;
            _bossCar2.Color = Color.Green;
        }

        /*private void SwitchBossBehavior2()
        {
            switch (_bossState2)
            {
                case BossAIState.Racing:
                    _bossAIBehaviour2.CurrentMode = BossAIMode.Racing;
                    _bossAgent2.MaxSpeed = 190f;
                    _bossCar2.Color = Color.Green;
                    break;

                case BossAIState.Aggressive:
                    _bossAIBehaviour2.CurrentMode = BossAIMode.Aggressive;
                    _bossAgent2.MaxSpeed = 240f;
                    _bossCar2.Color = Color.Orange;
                    break;

                case BossAIState.Defensive:
                    _bossAIBehaviour2.CurrentMode = BossAIMode.Defensive;
                    _bossAgent2.MaxSpeed = 150f;
                    _bossCar2.Color = Color.Purple;
                    break;
            }
        }*/

        // Finds the closest waypoint to a given position
        private ITargetable FindClosestWaypoint(Vector2 position)
        {
            ITargetable closest = _bossPath[0];
            float closestDist = float.MaxValue;

            foreach (var waypoint in _bossPath)
            {
                float dist = Vector2.Distance(position, waypoint.TargetPosition);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    closest = waypoint;
                }
            }

            return closest;
        }

        // Method to draw text with a shadow for better visibility
        private void DrawTextWithShadow(string text, Vector2 position, Color textColor, Color shadowColor)
        {
            Vector2 shadowOffset = new Vector2(2, 2);
            _sb.DrawString(_uiFont, text, position + shadowOffset, shadowColor);
            _sb.DrawString(_uiFont, text, position, textColor);
        }


        protected override void LoadContent()
        {
            _sb = new SpriteBatch(GraphicsDevice);

            _pixel = new Texture2D(GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });

            // Load track textures
            _trackBackground = Content.Load<Texture2D>("TrackBackground");
            _trackMask = Content.Load<Texture2D>("TrackMask");
            //_menuBackground = Content.Load<Texture2D>("MenuBackground");

            // Extract track mask data for pixel-perfect collision detection
            _trackMaskData = new Color[_trackMask.Width * _trackMask.Height];
            _trackMask.GetData(_trackMaskData);

            // Load menu assets
            _logoSprite = Content.Load<Texture2D>("GameLogo");
            _menuMusic = Content.Load<Song>("GameSound");
            _gameMusic = Content.Load<Song>("GameSound2");

            // Start playing menu music
            MediaPlayer.IsRepeating = true;
            MediaPlayer.Volume = 0.5f;
            MediaPlayer.Play(_menuMusic);
            
            
        }

        protected override void Update(GameTime gameTime)
        {
            var kb = Keyboard.GetState();
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            // Handle Main Menu state
            if (_currentGameState == GameState.MainMenu)
            {
                // Press space text flashing
                _menuFlashTimer += dt;
                if (_menuFlashTimer >= 0.5f)
                {
                    _menuTextVisible = !_menuTextVisible;
                    _menuFlashTimer = 0f;
                }

                if (kb.IsKeyDown(Keys.Space))
                {
                    StartGame();
                }

                base.Update(gameTime);
                return;
            }

            // Handle Countdown state
            if (_currentGameState == GameState.Countdown)
            {
                _countdownTimer -= dt;

                // Update countdown text based on remaining time
                if (_countdownTimer > 2f)
                    _countdownText = "3";
                else if (_countdownTimer > 1f)
                    _countdownText = "2";
                else if (_countdownTimer > 0f)
                    _countdownText = "1";
                else if (_countdownTimer > -1f)
                    _countdownText = "RACE!!!!!";
                else
                {
                    _currentGameState = GameState.Playing;
                    _raceStarted = true;
                }

                base.Update(gameTime);
                return;
            }

            // Handle Game Over state
            if (_currentGameState == GameState.GameOver)
            {
                bool spaceNow = kb.IsKeyDown(Keys.Space);
                bool qNow = kb.IsKeyDown(Keys.Q);

                if (spaceNow && !_spaceWasDownLastFrame)
                {
                    _currentGameState = GameState.MainMenu;
                    MediaPlayer.Stop();
                    MediaPlayer.Volume = 0.5f;
                    MediaPlayer.Play(_menuMusic);
                }

                if (qNow)
                    Exit();

                _spaceWasDownLastFrame = spaceNow;

                base.Update(gameTime);
                return;
            }

            // Handle pause toggle
            bool escNow = kb.IsKeyDown(Keys.Escape);
            if (escNow && !_escWasDownLastFrame)
            {
                _isPaused = !_isPaused;
            }
            _escWasDownLastFrame = escNow;

            // Handle pause menu
            if (_isPaused)
            {
                if (kb.IsKeyDown(Keys.Q))
                {
                    _currentGameState = GameState.MainMenu;
                    _isPaused = false;
                    MediaPlayer.Stop();
                    MediaPlayer.Volume = 0.5f;
                    MediaPlayer.Play(_menuMusic);
                }

                base.Update(gameTime);
                return;
            }

            // Update player car and handle smooth rotation
            if (_raceStarted)
            {
                _playerCar.Update(gameTime, kb, _trackRect);

                Vector2 input = Vector2.Zero;
                if (kb.IsKeyDown(Keys.Left) || kb.IsKeyDown(Keys.A)) input.X -= 1f;
                if (kb.IsKeyDown(Keys.Right) || kb.IsKeyDown(Keys.D)) input.X += 1f;
                if (kb.IsKeyDown(Keys.Up) || kb.IsKeyDown(Keys.W)) input.Y -= 1f;
                if (kb.IsKeyDown(Keys.Down) || kb.IsKeyDown(Keys.S)) input.Y += 1f;

                if (input.LengthSquared() > 0f)
                {
                    input.Normalize();

                    float targetRotation = (float)System.Math.Atan2(input.Y, input.X);
                    float rotationDiff = targetRotation - _playerCar.Rotation;

                    while (rotationDiff > MathHelper.Pi) rotationDiff -= MathHelper.TwoPi;
                    while (rotationDiff < -MathHelper.Pi) rotationDiff += MathHelper.TwoPi;

                    _playerCar.Rotation += rotationDiff * _playerCar.RotationSpeed * dt;
                }
            }

            // Update first boss agent
            if (_bossAgent != null)
            {
                _bossAgent.Update(gameTime);

                float bossTargetSpeed = 200f;
                switch (_bossState)
                {
                    case BossAIState.Racing: bossTargetSpeed = 100f; break;
                    case BossAIState.Aggressive: bossTargetSpeed = 130f; break;
                    case BossAIState.Defensive: bossTargetSpeed = 80f; break;
                }
                _bossAgent.MaxSpeed = bossTargetSpeed * _bossCollisionSlowdown;

                _bossCar.Position = _bossAgent.Position;
                _bossCar.Rotation = _bossAgent.Heading - MathHelper.PiOver2;

                UpdateBossAI(dt);
            }

            // Update second boss agent
            if (_bossAgent2 != null)
            {
                _bossAgent2.Update(gameTime);

                _bossCar2.Position = _bossAgent2.Position;
                _bossCar2.Rotation = _bossAgent2.Heading - MathHelper.PiOver2;

                UpdateBossAI2(dt);
            }

            // Smoke particles from all cars
            if (_raceStarted)
            {
                _particleSystem.EmitSmoke(_playerCar.Position, Vector2.Zero, new Color(150, 150, 150, 100), 3);
                _particleSystem.EmitSmoke(_bossCar.Position, Vector2.Zero, new Color(150, 150, 150, 100), 2);
                _particleSystem.EmitSmoke(_bossCar2.Position, Vector2.Zero, new Color(150, 150, 150, 100), 2);
            }

            _particleSystem.Update(dt);

            // Handle collisions
            foreach (var obs in _obstacles)
                ResolveCircleAabb(_playerCar, obs);

            ResolvePlayerBossCollision();
            ResolveBossToBossCollision();

            // Check if player is on track
            bool playerOnTrack = IsOnTrack(_playerCar.Position);

            // Update DRS state
            if (_drsActive)
            {
                _drsTimeRemaining -= dt;
                if (_drsTimeRemaining <= 0f)
                {
                    _drsActive = false;
                    _drsCooldownRemaining = 8f;
                }
            }
            else
            {
                if (_drsCooldownRemaining > 0f)
                {
                    _drsCooldownRemaining -= dt;
                    if (_drsCooldownRemaining <= 0f)
                    {
                        _drsCooldownRemaining = 0f;
                        _drsAvailable = true;
                    }
                }
            }

            // Check for DRS activation
            bool inDrsZone = _drsZone.Contains(_playerCar.Position) || _drsZone2.Contains(_playerCar.Position);
            bool drsKeyNow = kb.IsKeyDown(Keys.LeftShift);

            if (inDrsZone && _drsAvailable && !_drsActive && drsKeyNow && !_drsKeyWasDownLastFrame && playerOnTrack)
            {
                _drsActive = true;
                _drsAvailable = false;
                _drsTimeRemaining = 3f;

                if (_drsSound != null)
                    _drsSound.Play(0.4f, 0f, 0f);
            }

            _drsKeyWasDownLastFrame = drsKeyNow;

            // Calculate player speed based on track position and DRS
            float speed = playerOnTrack ? _baseOnTrackSpeed : _baseOffTrackSpeed;
            if (_drsActive && playerOnTrack)
                speed *= 1.5f;

            speed *= _playerCollisionSlowdown;
            _playerCar.MoveSpeed = speed;

            // Recover from collision slowdown
            if (_playerCollisionSlowdown < 1f)
            {
                _playerCollisionSlowdown += dt * 2f;
                if (_playerCollisionSlowdown > 1f) _playerCollisionSlowdown = 1f;
            }

            if (_bossCollisionSlowdown < 1f)
            {
                _bossCollisionSlowdown += dt * 2f;
                if (_bossCollisionSlowdown > 1f) _bossCollisionSlowdown = 1f;
            }

            // Update screen shake effect
            if (_screenShakeActive)
            {
                _screenShakeTime -= dt;
                if (_screenShakeTime <= 0f)
                {
                    _screenShakeActive = false;
                    _screenShakeIntensity = 0f;
                }
            }

            // Update collision flash effect
            if (_collisionFlashActive)
            {
                _collisionFlashTime -= dt;
                if (_collisionFlashTime <= 0f)
                {
                    _collisionFlashActive = false;
                }
            }

            // Update lap timing
            _currentLapTime += dt;

            // Check for lap completion
            bool onLineNow = _startFinishRect.Contains(_playerCar.Position);
            if (onLineNow && !_wasOnStartLine)
            {
                if (_playerLap > 0 && _currentLapTime < _bestLapTime)
                    _bestLapTime = _currentLapTime;

                _playerLap++;
                _currentLapTime = 0f;

                if (_lapSound != null && _playerLap > 1)
                    _lapSound.Play(0.5f, 0f, 0f);
            }
            _wasOnStartLine = onLineNow;

            // Update race timer and check for race end
            _raceTimeRemaining -= dt;
            if (_raceTimeRemaining <= 0f)
            {
                _raceTimeRemaining = 0f;
                _playerFinalLaps = _playerLap;
                _currentGameState = GameState.GameOver;
            }

            // This was for debugging, press P to simulate a gameover
            if (kb.IsKeyDown(Keys.P))
            {
                _raceTimeRemaining = 0f;
                _playerFinalLaps = _playerLap;
                _currentGameState = GameState.GameOver;
            }

            base.Update(gameTime);
        }

        /*private void DrawCarLabel(string label, Vector2 carPosition, Color color)
        {
            Vector2 labelSize = _uiFont.MeasureString(label);
            Vector2 labelPos = new Vector2(
                carPosition.X - (labelSize.X / 2f),
                carPosition.Y - 30  
            );
            _sb.DrawString(_uiFont, label, labelPos + new Vector2(1, 1), Color.Black);
            _sb.DrawString(_uiFont, label, labelPos, color);
        }*/

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            // Draw Main Menu
            if (_currentGameState == GameState.MainMenu)
            {
                _sb.Begin();

                // Background
                if (_menuBackground != null)
                    _sb.Draw(_menuBackground, _screenRect, Color.White * 0.7f);
                else
                    _sb.Draw(_pixel, _screenRect, new Color(10, 80, 10));

                // Black "vignette"
                Rectangle topVignette = new Rectangle(0, 0, _screenRect.Width, 150);
                Rectangle bottomVignette = new Rectangle(0, _screenRect.Height - 150, _screenRect.Width, 150);
                _sb.Draw(_pixel, topVignette, Color.Black * 0.4f);
                _sb.Draw(_pixel, bottomVignette, Color.Black * 0.4f);

                // F1 Logo
                if (_logoSprite != null)
                {
                    float scale = 0.25f;
                    Vector2 logoPos = new Vector2(
                        (_screenRect.Width / 2f) - (_logoSprite.Width * scale / 2f),
                        80
                    );
                    _sb.Draw(_logoSprite, logoPos, null, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
                }

                // Game title with shadow
                string titleText = "FORMULA DUEL";
                Vector2 titleSize = _pixelFont.MeasureString(titleText);
                float titleScale = 2.5f;
                Vector2 titlePos = new Vector2(
                    (_screenRect.Width / 2f) - (titleSize.X * titleScale / 2f),
                    250
                );
                _sb.DrawString(_pixelFont, titleText, titlePos + new Vector2(3, 3), Color.Black, 0f, Vector2.Zero, titleScale, SpriteEffects.None, 0f);
                _sb.DrawString(_pixelFont, titleText, titlePos, Color.White, 0f, Vector2.Zero, titleScale, SpriteEffects.None, 0f);

                // Subtitle
                string subtitleText = "Race Against AI Opponents";
                Vector2 subtitleSize = _uiFont.MeasureString(subtitleText);
                Vector2 subtitlePos = new Vector2(
                    (_screenRect.Width / 2f) - (subtitleSize.X / 2f),
                    360
                );
                _sb.DrawString(_uiFont, subtitleText, subtitlePos, Color.White);

                // Pulsing start text
                if (_menuTextVisible)
                {
                    float pulseScale = 1.0f + (MathF.Sin(_menuFlashTimer * 6f) * 0.1f);

                    string startText = "PRESS SPACE TO START";
                    Vector2 startSize = _uiFont.MeasureString(startText);
                    Vector2 startPos = new Vector2(
                        (_screenRect.Width / 2f) - (startSize.X * pulseScale / 2f),
                        450
                    );
                    _sb.DrawString(_uiFont, startText, startPos + new Vector2(2, 2), Color.Black, 0f, Vector2.Zero, pulseScale, SpriteEffects.None, 0f);
                    _sb.DrawString(_uiFont, startText, startPos, Color.Yellow, 0f, Vector2.Zero, pulseScale, SpriteEffects.None, 0f);
                }

                // Controls information
                string controlsTitle = "CONTROLS:";
                Vector2 controlsTitlePos = new Vector2(50, _screenRect.Height - 150);
                _sb.DrawString(_uiFont, controlsTitle, controlsTitlePos, Color.White);

                string controls1 = "WASD / Arrow Keys - Steer";
                string controls2 = "Left Shift (in green zone) - DRS Boost";
                Vector2 controls1Pos = new Vector2(50, _screenRect.Height - 120);
                Vector2 controls2Pos = new Vector2(50, _screenRect.Height - 90);
                _sb.DrawString(_uiFont, controls1, controls1Pos, Color.White);
                _sb.DrawString(_uiFont, controls2, controls2Pos, Color.White);

                // Credits
                string credits = "Created by me || 2025";
                Vector2 creditsSize = _uiFont.MeasureString(credits);
                Vector2 creditsPos = new Vector2(
                    _screenRect.Width - creditsSize.X - 30,
                    _screenRect.Height - 40
                );
                _sb.DrawString(_uiFont, credits, creditsPos, Color.White);

                _sb.End();
                base.Draw(gameTime);
                return;
            }

            // Draw Countdown
            if (_currentGameState == GameState.Countdown)
            {
                _sb.Begin();

                // Track background
                if (_trackBackground != null)
                    _sb.Draw(_trackBackground, _screenRect, Color.White);
                else
                {
                    if (_grassTexture != null)
                        _sb.Draw(_grassTexture, _screenRect, Color.White);
                    else
                        _sb.Draw(_pixel, _screenRect, new Color(10, 80, 10));
                }

                // Draw particles and cars
                _particleSystem.Draw(_sb);
                _playerCar.Draw(_sb, _pixel, _playerCarSprite);
                _bossCar.Draw(_sb, _pixel, _bossCarSprite);
                _bossCar2.Draw(_sb, _pixel, _bossCarSprite2);

                // Countdown text with shadow
                Vector2 countdownSize = _pixelFont.MeasureString(_countdownText);
                Vector2 countdownPos = new Vector2(
                    (_screenRect.Width / 2f) - (countdownSize.X / 2f),
                    (_screenRect.Height / 2f) - (countdownSize.Y / 2f)
                );

                _sb.DrawString(_pixelFont, _countdownText, countdownPos + new Vector2(4, 4), Color.Black);
                _sb.DrawString(_pixelFont, _countdownText, countdownPos, Color.Yellow);

                _sb.End();
                base.Draw(gameTime);
                return;
            }

            // Draw Game Over
            if (_currentGameState == GameState.GameOver)
            {
                _sb.Begin();

                // Background
                if (_grassTexture != null)
                    _sb.Draw(_grassTexture, _screenRect, Color.White * 0.3f);
                else
                    _sb.Draw(_pixel, _screenRect, new Color(10, 80, 10));

                // Game over title
                string gameOverText = "RACE FINISHED!";
                Vector2 goSize = _uiFont.MeasureString(gameOverText);
                Vector2 goPos = new Vector2(
                    (_screenRect.Width / 2f) - (goSize.X / 2f),
                    _screenRect.Height / 2f - 100
                );
                _sb.DrawString(_uiFont, gameOverText, goPos, Color.Yellow);

                // Race stats
                string lapsText = $"Total Laps: {_playerLap}";
                Vector2 lapsSize = _uiFont.MeasureString(lapsText);
                Vector2 lapsPos = new Vector2(
                    (_screenRect.Width / 2f) - (lapsSize.X / 2f),
                    _screenRect.Height / 2f - 20
                );
                _sb.DrawString(_uiFont, lapsText, lapsPos, Color.White);

                string bestLapText = _bestLapTime < float.MaxValue
                ? $"Best Lap: {_bestLapTime:0.00}s"
                : "Best Lap: --";
                Vector2 bestLapSize = _uiFont.MeasureString(bestLapText);
                Vector2 bestLapPos = new Vector2(
                    (_screenRect.Width / 2f) - (bestLapSize.X / 2f),
                    _screenRect.Height / 2f + 20
                );
                _sb.DrawString(_uiFont, bestLapText, bestLapPos, Color.White);

                // Controls
                string restartText = "Press SPACE for Menu  |  Q to Quit";
                Vector2 restartSize = _uiFont.MeasureString(restartText);
                Vector2 restartPos = new Vector2(
                    (_screenRect.Width / 2f) - (restartSize.X / 2f),
                    _screenRect.Height / 2f + 100
                );
                _sb.DrawString(_uiFont, restartText, restartPos, Color.Gray);

                _sb.End();
                base.Draw(gameTime);
                return;
            }

            Vector2 shakeOffset = Vector2.Zero;
            if (_screenShakeActive)
            {
                shakeOffset = new Vector2(
                    (_random.Next(-100, 100) / 100f) * _screenShakeIntensity,
                    (_random.Next(-100, 100) / 100f) * _screenShakeIntensity
                );
            }

            Matrix shakeTransform = Matrix.CreateTranslation(shakeOffset.X, shakeOffset.Y, 0);
            _sb.Begin(transformMatrix: shakeTransform);

            // Track background
            if (_trackBackground != null)
                _sb.Draw(_trackBackground, _screenRect, Color.White);
            else
            {
                if (_grassTexture != null)
                    _sb.Draw(_grassTexture, _screenRect, Color.White);
                else
                    _sb.Draw(_pixel, _screenRect, new Color(10, 80, 10));
            }

            // Draw DRS zones
            _sb.Draw(_pixel, _drsZone, new Color(0, 255, 0, 80));
            _sb.Draw(_pixel, _drsZone2, new Color(0, 255, 0, 80));

            // Draw particles and cars
            _particleSystem.Draw(_sb);

            _playerCar.Draw(_sb, _pixel, _playerCarSprite);
            _bossCar.Draw(_sb, _pixel, _bossCarSprite);
            _bossCar2.Draw(_sb, _pixel, _bossCarSprite2);

            // Draw UI information
            string lapText = $"Lap: {_playerLap}";
            string timeText = $"Lap time: {_currentLapTime:0.00}s";
            string bestText = _bestLapTime < float.MaxValue
                ? $"Best: {_bestLapTime:0.00}s"
                : "Best: --";
            string drsStatus;

            if (_drsActive)
                drsStatus = "DRS: ACTIVE";
            else if (_drsAvailable)
                drsStatus = "DRS: READY";
            else
                drsStatus = $"DRS: COOLDOWN {(_drsCooldownRemaining > 0 ? _drsCooldownRemaining.ToString("0") + "s" : "")}";

            DrawTextWithShadow(lapText, new Vector2(20, 20), Color.White, Color.Black);
            DrawTextWithShadow(timeText, new Vector2(20, 50), Color.White, Color.Black);
            DrawTextWithShadow(bestText, new Vector2(20, 80), Color.White, Color.Black);
            DrawTextWithShadow(drsStatus, new Vector2(20, 110), Color.White, Color.Black);

            string raceText = $"Time left: {_raceTimeRemaining:0}s";
            Vector2 racePos = new Vector2(_screenRect.Width - 240, 20);
            DrawTextWithShadow(raceText, racePos, Color.White, Color.Black);

            string aiStateText = $"Boss AI: {_bossState}";
            Vector2 textSize = _uiFont.MeasureString(aiStateText);
            Vector2 topCenterPosition = new Vector2(
                (_screenRect.Width / 2f) - (textSize.X / 2f),
                20
            );
            DrawTextWithShadow(aiStateText, topCenterPosition, Color.White, Color.Black);

            // Draw pause overlay if paused
            if (_isPaused)
            {
                _sb.Draw(_pixel, _screenRect, Color.Black * 0.7f);

                string pauseTitle = "PAUSED";
                Vector2 titleSize = _pixelFont.MeasureString(pauseTitle);
                float titleScale = 2f;
                Vector2 titlePos = new Vector2(
                    (_screenRect.Width / 2f) - (titleSize.X * titleScale / 2f),
                    _screenRect.Height / 2f - 100
                );
                _sb.DrawString(_pixelFont, pauseTitle, titlePos + new Vector2(3, 3), Color.Black, 0f, Vector2.Zero, titleScale, SpriteEffects.None, 0f);
                _sb.DrawString(_pixelFont, pauseTitle, titlePos, Color.Yellow, 0f, Vector2.Zero, titleScale, SpriteEffects.None, 0f);

                string resumeText = "ESC - Resume";
                string quitText = "Q - Quit to Menu";

                Vector2 resumeSize = _uiFont.MeasureString(resumeText);
                Vector2 quitSize = _uiFont.MeasureString(quitText);

                Vector2 resumePos = new Vector2((_screenRect.Width / 2f) - (resumeSize.X / 2f), _screenRect.Height / 2f);
                Vector2 quitPos = new Vector2((_screenRect.Width / 2f) - (quitSize.X / 2f), _screenRect.Height / 2f + 40);

                _sb.DrawString(_uiFont, resumeText, resumePos, Color.White);
                _sb.DrawString(_uiFont, quitText, quitPos, Color.White);
            }

            // Draw minimap
            var minimapObjects = new List<(Vector2, Color, string)>
             {
                  (_playerCar.Position, Color.White, "P1"),
                  (_bossCar.Position, Color.Red, "B1"),
                  (_bossCar2.Position, Color.Orange, "B2")
             };
            _minimap.Draw(_sb, minimapObjects, _uiFont);

            _sb.End();

            base.Draw(gameTime);
        }
    }
}