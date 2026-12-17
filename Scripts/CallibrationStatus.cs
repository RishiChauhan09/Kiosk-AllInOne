using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcadeLX.Manager {

    public class CallibrationStatus : MonoBehaviour {
        [Header("Settings")]
        [SerializeField] float fillDuration = 3;

        [Header("References")]
        [SerializeField] Image fillImage;
        [SerializeField] TMP_Text countdownText;

        //Private
        CommunicatorParent communicator; // What is Your UDP Name ?
        bool isCallibrating;
        bool isCallibrated;

        void Start() {
            communicator = FindAnyObjectByType<CommunicatorParent>(); // What is Your UDP Name ?
            fillImage.fillAmount = 0;
            countdownText.gameObject.SetActive(false);
        }

        /// <summary>
        /// This function is called when the object becomes enabled and active.
        /// </summary>
        private void OnEnable() {
            countdownText.gameObject.SetActive(false);
            isCallibrating = false;
            isCallibrated = false;
            fillImage.DOKill();
            fillImage.fillAmount = 0;
        }


        void Update() {
            if (isCallibrated) return; //If Callibrated Dont do anything

            if (communicator.sharedIsHandRaised) // Make Sure [public bool sharedIsHandRaised = false;] is "public" in your UDP Script
                UpdateStatus();
            else
                ResetStatus();
        }

        void UpdateStatus() {
            if (isCallibrating) return;

            isCallibrating = true;
            fillImage.DOFillAmount(1, fillDuration).OnComplete(() => isCallibrated = true).OnUpdate(() => {
                countdownText.text = Mathf.RoundToInt(fillImage.fillAmount * 100) + "%";
            }).SetUpdate(true);
            countdownText.gameObject.SetActive(true);
        }

        void ResetStatus() {
            if (!isCallibrating) return;

            countdownText.gameObject.SetActive(false);
            isCallibrating = false;
            isCallibrated = false;
            fillImage.DOKill();
            fillImage.fillAmount = 0;
        }
    }
}