using System;
using UnityEngine;

namespace RoguelikeArena.UI
{
    public sealed class VictoryScreenUI : MonoBehaviour
    {
        [SerializeField] private string title = "Run Complete";
        [SerializeField] private string subtitle = "You cleared the prototype arena.";
        [SerializeField] private string restartButtonText = "Start New Run";

        private Action restartRequested;
        private bool isVisible;
        private int roomsCleared;
        private int bestRoomsCleared;

        public void Show(Action onRestartRequested, int clearedRooms, int bestRooms)
        {
            restartRequested = onRestartRequested;
            roomsCleared = clearedRooms;
            bestRoomsCleared = bestRooms;
            isVisible = true;
        }

        public void Hide()
        {
            isVisible = false;
            restartRequested = null;
        }

        private void Update()
        {
            if (isVisible && Input.GetKeyDown(KeyCode.R))
            {
                RequestRestart();
            }
        }

        private void OnGUI()
        {
            if (!isVisible)
            {
                return;
            }

            DrawOverlay();
            DrawWindow();
        }

        private static void DrawOverlay()
        {
            var previousColor = GUI.color;
            GUI.color = new Color(0f, 0.08f, 0.02f, 0.82f);
            GUI.Box(new Rect(0f, 0f, Screen.width, Screen.height), GUIContent.none);
            GUI.color = previousColor;
        }

        private void DrawWindow()
        {
            var width = Mathf.Min(560f, Screen.width - 40f);
            var height = Mathf.Min(340f, Screen.height - 40f);
            var rect = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);

            var titleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 30,
                fontStyle = FontStyle.Bold
            };

            var textStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 16,
                wordWrap = true
            };

            var scoreStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 18,
                fontStyle = FontStyle.Bold
            };

            var buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold
            };

            GUILayout.BeginArea(rect, GUI.skin.window);
            GUILayout.FlexibleSpace();
            GUILayout.Label(title, titleStyle);
            GUILayout.Space(8f);
            GUILayout.Label(subtitle, textStyle);
            GUILayout.Space(18f);
            GUILayout.Label($"Rooms cleared: {roomsCleared}", scoreStyle);
            GUILayout.Label($"Best run: {bestRoomsCleared}", scoreStyle);
            GUILayout.Space(22f);

            if (GUILayout.Button($"{restartButtonText} (R)", buttonStyle, GUILayout.Height(52f)))
            {
                RequestRestart();
                GUILayout.EndArea();
                return;
            }

            GUILayout.FlexibleSpace();
            GUILayout.EndArea();
        }

        private void RequestRestart()
        {
            var restart = restartRequested;
            Hide();
            restart?.Invoke();
        }
    }
}
