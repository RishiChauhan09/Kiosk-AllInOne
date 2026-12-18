using Arcadelx.Analytics;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ArcadeLX.Manager {

    public class TutorialManager : MonoBehaviour {

        [SerializeField] private bool skipTutorial;

        [SerializeField] ClipData[] clipDatas;
        [SerializeField] Image[] stepImages;
        [SerializeField] Sprite completeSprite;
        [SerializeField] Animator animator;
        [SerializeField] TMP_Text hintText;
        [SerializeField] private AudioSource audioSource;

        [Header("References")]
        [SerializeField] private CallibrationStatus calibrationStatus;

        [Header("Debugging (Read Only)")]
        [SerializeField] private int currentClipNo;
        [SerializeField] private bool hasCalibrated = false;

        public static event Action OnTutorialCompleted;

        private void OnValidate() {
            SetClipImages();
        }

#if UNITY_EDITOR
        void Update()
        {
            if (Keyboard.current.tabKey.wasPressedThisFrame)
            {
                hasCalibrated = true;
            }   
        }
#endif

        [ContextMenu("Start Tutorial")]
        public void StartTutorial() {
            gameObject.SetActive(true);

            StartCoroutine(StartSequence());
        }

        IEnumerator StartSequence() {
            if (skipTutorial) {
                TutorialComplete();
                yield break;
            }

            if (clipDatas.Length <= currentClipNo) {
                TutorialComplete();
                yield break;
            }

            stepImages[currentClipNo].sprite = completeSprite;
            hintText.text = clipDatas[currentClipNo].AnimationMessage;

            ClipData clipData = clipDatas[currentClipNo];
            PlayClip(clipData);

            audioSource.PlayOneShot(clipDatas[currentClipNo].AudioClip);

            yield return new WaitForSeconds(clipDatas[currentClipNo].Duration);

            yield return new WaitUntil(() => hasCalibrated);

            currentClipNo++;
            StartCoroutine(StartSequence());
        }

        void PlayClip(ClipData clipData) {
            animator.Play(clipData.AnimationId);
        }

        void TutorialComplete() {
            gameObject.SetActive(false);
            OnTutorialCompleted?.Invoke();

            AnalyticsManager.LogEvent(GameAnalyticsEvent.GameStarted);
        }

        /// <summary>
        /// Use this in udp method for raising event
        /// </summary>
        /// <param name="isCalibrated"></param>
        public void SetCalibrated(bool isCalibrated) {
            if (isCalibrated) 
                calibrationStatus.gameObject.SetActive(false);
            
            hasCalibrated = isCalibrated;
        }

        private void SetClipImages() {
            for (int i = 0; i < stepImages.Length; i++) {
                stepImages[i].gameObject.SetActive(i < clipDatas.Length);
            }
        }
    }

}