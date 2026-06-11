using System;
using RoguelikeArena.Dungeon;
using UnityEngine;

namespace RoguelikeArena.Game
{
    public sealed class RunProgress : MonoBehaviour
    {
        private const string BestRoomsClearedKey = "BestRoomsCleared";

        [SerializeField] private RoomController roomController;

        private bool subscribed;

        public event Action<int, int> ProgressChanged;

        public int RoomsCleared { get; private set; }
        public int BestRoomsCleared { get; private set; }

        private void Awake()
        {
            BestRoomsCleared = PlayerPrefs.GetInt(BestRoomsClearedKey, 0);

            if (roomController == null)
            {
                roomController = FindFirstObjectByType<RoomController>();
            }
        }

        private void OnEnable()
        {
            Subscribe();
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        public void Configure(RoomController controller)
        {
            Unsubscribe();
            roomController = controller;
            Subscribe();
            ProgressChanged?.Invoke(RoomsCleared, BestRoomsCleared);
        }

        private void Subscribe()
        {
            if (subscribed || roomController == null)
            {
                return;
            }

            roomController.RoomCleared += OnRoomCleared;
            subscribed = true;
        }

        private void Unsubscribe()
        {
            if (!subscribed || roomController == null)
            {
                subscribed = false;
                return;
            }

            roomController.RoomCleared -= OnRoomCleared;
            subscribed = false;
        }

        private void OnRoomCleared()
        {
            RoomsCleared++;

            if (RoomsCleared > BestRoomsCleared)
            {
                BestRoomsCleared = RoomsCleared;
                PlayerPrefs.SetInt(BestRoomsClearedKey, BestRoomsCleared);
                PlayerPrefs.Save();
            }

            ProgressChanged?.Invoke(RoomsCleared, BestRoomsCleared);
        }
    }
}
