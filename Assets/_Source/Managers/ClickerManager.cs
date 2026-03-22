// _Source/Managers/ClickerManager.cs
using _Source.Data;
using _Source.Repositories;
using _Source.SaveHandlers;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

namespace _Source.Managers
{
    public class ClickerManager : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [Header("UI Elements")] public TextMeshProUGUI pointsText;
        public TextMeshProUGUI timerText;
        public Button clickButton;

        [Header("Settings")] public int pointsPerSecond = 10;

        private GameData _gameData;          
        private ISaveService _saveService;
        private GameDataRepository _repository;

        private bool _isHolding;
        private float _holdStartTime;

        [Inject]
        public void Construct(GameDataRepository repository, ISaveService saveService)
        {
            _repository = repository;
            _saveService = saveService;
            // Debug.Log($"{GetType().Name} | Construct");
        }

        private void Start()
        {
            _gameData = _saveService.Load();
            _repository.Update(_gameData);
            // Debug.Log($"{GetType().Name} | Loaded: points={_gameData.points}, playTime={_gameData.playTime}");

            UpdateUI();

            if (clickButton == null)
                clickButton = GetComponent<Button>();

            if (clickButton != null)
            {
                var trigger = clickButton.gameObject.GetComponent<EventTrigger>();
                if (trigger == null)
                    trigger = clickButton.gameObject.AddComponent<EventTrigger>();

                AddTriggerEvent(trigger, EventTriggerType.PointerDown, (data) => OnPointerDown((PointerEventData)data));
                AddTriggerEvent(trigger, EventTriggerType.PointerUp, (data) => OnPointerUp((PointerEventData)data));
            }
        }

        private void Update()
        {
            _gameData.playTime += Time.deltaTime;
            UpdateTimerUI();

            if (Mathf.FloorToInt(_gameData.playTime) % 5 == 0 && Time.frameCount % 60 == 0)
            {
                SaveData();
            }
        }

        private void OnDestroy()
        {
            SaveData();
        }

        private void OnApplicationQuit()
        {
            SaveData();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!_isHolding)
            {
                _isHolding = true;
                _holdStartTime = Time.time;
                // Debug.Log($"{GetType().Name} | Pointer down");
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (_isHolding)
            {
                float holdDuration = Time.time - _holdStartTime;
                int pointsToAdd = Mathf.FloorToInt(pointsPerSecond * holdDuration);
                if (pointsToAdd > 0)
                {
                    AddPoints(pointsToAdd);
                    // Debug.Log($"{GetType().Name} | Held for {holdDuration:F2}s, added {pointsToAdd} points");
                }
                _isHolding = false;
            }
        }

        private void AddPoints(int amount)
        {
            _gameData.points += amount;
            UpdatePointsUI();
            SaveData();
        }

        private void UpdatePointsUI()
        {
            if (pointsText != null)
                pointsText.text = $"Points: {_gameData.points}";
        }

        private void UpdateTimerUI()
        {
            if (timerText != null)
            {
                int minutes = Mathf.FloorToInt(_gameData.playTime / 60);
                int seconds = Mathf.FloorToInt(_gameData.playTime % 60);
                timerText.text = string.Format("Time: {0:00}:{1:00}", minutes, seconds);
            }
        }

        private void UpdateUI()
        {
            UpdatePointsUI();
            UpdateTimerUI();
        }

        private void SaveData()
        {
            _repository.Update(_gameData);
            // Сохраняем через сервис
            _saveService.Save(_gameData);
            // Debug.Log($"{GetType().Name} | Saved: points={_gameData.points}, playTime={_gameData.playTime}");
        }

        private void AddTriggerEvent(EventTrigger trigger, EventTriggerType eventType,
            UnityEngine.Events.UnityAction<BaseEventData> action)
        {
            var entry = new EventTrigger.Entry();
            entry.eventID = eventType;
            entry.callback.AddListener(action);
            trigger.triggers.Add(entry);
        }
    }
}