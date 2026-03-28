using OmniumLessons.AudioSystem;
using OmniumLessons.EffectsSystem;
using UnityEngine;

namespace OmniumLessons
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private CharacterFactory _characterFactory;
        [SerializeField] private GameData _gameData;
        [SerializeField] private WindowsService _windowsService;
        [SerializeField] private EffectsFactory _effectsFactory;
        [SerializeField] private SimpleAudioSystemService _audioSystem;
        [SerializeField] private bool _usePortraitArenaSetup = true;
        [SerializeField] private Vector3 _playerSpawnPosition = new Vector3(0f, 0f, -4.5f);
        [SerializeField] private Vector3 _enemySpawnPosition = new Vector3(0f, 0f, 6f);
        [SerializeField] private int _maxActiveArenaEnemies = 1;

        private bool _isGameActive = false;
        private float _gameTimeSec = 0;
        private float _timeBetweenEnemySpawn = 0;


        public static GameManager Instance { get; private set; }
        public ScoreManager ScoreManager { get; private set; }
        public ProgressionManager ProgressionManager { get; private set; }
        public WindowsService WindowsService => _windowsService;
        public CharacterFactory CharacterFactory => _characterFactory;
        public EffectsFactory EffectsFactory => _effectsFactory;
        public IAudioSystemService AudioSystem => _audioSystem;
        public bool IsGameActive => _isGameActive;
        public float GameTime => _gameTimeSec;

        public bool IsGamePaused { get; set; } = true;


        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(this.gameObject);
                Initialize();
            }
            else
            {
                Destroy(this.gameObject);
            }
        }

        private void Initialize()
        {
            ScoreManager = new ScoreManager();
            ProgressionManager = new ProgressionManager(_gameData.ProgressionConfig);
            _windowsService.Initialize();
        }

        public void StartGame()
        {
            if (_isGameActive)
            {
                Debug.Log("Game is already active");
                return;
            }

            while (_characterFactory.ActiveCharacters.Count > 0)
            {
                _characterFactory.ReturnCharacterToPool(_characterFactory.ActiveCharacters[0]);
            }

            var player = CharacterFactory.CreateCharacter(CharacterType.DefaultPlayer);
            player.transform.position = _usePortraitArenaSetup ? _playerSpawnPosition : Vector3.zero;
            player.gameObject.SetActive(true);
            player.LiveComponent.OnCharacterDeath += OnCharacterDeathHandler;

            _gameTimeSec = 0f;
            _timeBetweenEnemySpawn = _gameData.TimeBetweenEnemySpawn;
            ScoreManager.StartGame();
            ProgressionManager.StartGame();

            WindowsService.ShowWindow<GameplayWindow>(false);

            if (_usePortraitArenaSetup)
            {
                _timeBetweenEnemySpawn = 0f;
                SpawnEnemy(_enemySpawnPosition);
            }

            _isGameActive = true;
            IsGamePaused = false;
        }

        private void Update()
        {
            if (!_isGameActive || IsGamePaused)
                return;

            _gameTimeSec += Time.deltaTime;
            _timeBetweenEnemySpawn += Time.deltaTime;

            if (_usePortraitArenaSetup)
            {
                if (GetActiveEnemyCount() < _maxActiveArenaEnemies
                    && _timeBetweenEnemySpawn >= _gameData.TimeBetweenEnemySpawn)
                {
                    SpawnEnemy(_enemySpawnPosition);
                    _timeBetweenEnemySpawn = 0;
                }
            }
            else if (_timeBetweenEnemySpawn >= _gameData.TimeBetweenEnemySpawn)
            {
                SpawnEnemy();
                _timeBetweenEnemySpawn = 0;
            }

            if (_gameTimeSec >= _gameData.GameTimeSecondsMax)
            {
                GameVictory();
            }
        }

        private void OnCharacterDeathHandler(Character deathCharacter)
        {
            switch (deathCharacter.CharacterType)
            {
                case CharacterType.DefaultPlayer:
                    GameOver();
                    break;
                case CharacterType.DefaultEnemy:
                    ScoreManager.AddScore(deathCharacter.CharacterData.ScoreCost);
                    ProgressionManager.AddExperience(Mathf.Max(0, deathCharacter.CharacterData.ScoreCost));
                    _timeBetweenEnemySpawn = 0f;
                    break;
            }

            CharacterFactory.ReturnCharacterToPool(deathCharacter);
            deathCharacter.gameObject.SetActive(false);
            deathCharacter.LiveComponent.OnCharacterDeath -= OnCharacterDeathHandler;
        }

        private void SpawnEnemy()
        {
            float posX = CharacterFactory.Player.transform.position.x + GetOffset();
            float posZ = CharacterFactory.Player.transform.position.z + GetOffset();
            Vector3 spawnPoint = new Vector3(posX, 0, posZ);
            SpawnEnemy(spawnPoint);

            float GetOffset()
            {
                bool isPlus = Random.Range(0, 2) > 0;
                float randomOffset = Random.Range(_gameData.MinEnemySpawnOffset, _gameData.MaxEnemySpawnOffset);
                return isPlus ? randomOffset : -randomOffset;
            }
        }

        private void SpawnEnemy(Vector3 spawnPoint)
        {
            var character = CharacterFactory.CreateCharacter(CharacterType.DefaultEnemy);
            character.transform.position = spawnPoint;
            character.LiveComponent.OnCharacterDeath += OnCharacterDeathHandler;
            character.gameObject.SetActive(true);
        }

        private int GetActiveEnemyCount()
        {
            int count = 0;
            foreach (var activeCharacter in _characterFactory.ActiveCharacters)
            {
                if (activeCharacter.CharacterType != CharacterType.DefaultEnemy
                    || !activeCharacter.LiveComponent.IsAlive)
                {
                    continue;
                }

                count++;
            }

            return count;
        }

        private void GameOver()
        {
            Debug.LogError("GameOver!");
            Debug.LogError("Score = " + ScoreManager.GameScore);
            Debug.LogError("ScoreMax = " + ScoreManager.ScoreMax);
            ScoreManager.CompleteMatch();
            _isGameActive = false;
            IsGamePaused = true;

            WindowsService.ShowWindow<DefeatWindow>(false);
        }

        private void GameVictory()
        {
            Debug.Log("Game Over! Time's up!");
            ScoreManager.CompleteMatch();
            _isGameActive = false;
            IsGamePaused = true;

            WindowsService.ShowWindow<VictoryWindow>(false);
        }
    }
}
