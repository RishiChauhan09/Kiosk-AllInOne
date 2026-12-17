using DG.Tweening;
using TMPro;
using UnityEngine;

namespace ArcadeLX.Manager
{
    public class ErrorCodeManager : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private int exitWaitTime = 20;
        [SerializeField] private ErrorCodeData[] errorCodeDatas;

        [Header("Panel References")]
        [SerializeField] private RectTransform errorPanelRect;
        [SerializeField] private RectTransform errorPopupRect;
        [SerializeField] private TMP_Text errorCodeTitleText;
        [SerializeField] private TMP_Text errorCodeDescriptionText;

        [Header("Script References")]
        [SerializeField] private CalibrationManager calibrationManager;

        #region Private Methods

        private void ShowRecalibrationPanel(ErrorCodeData errorCodeData)
        {
            errorPanelRect.gameObject.SetActive(true);
            errorCodeTitleText.text = errorCodeData.ErrorCodeTitle;
            errorCodeDescriptionText.text = errorCodeData.ErrorCodeMessage;
            errorPopupRect.localScale = Vector2.one * 0.5f;

            errorPopupRect.DOScale(1, 1).SetEase(Ease.OutBack).OnComplete(() =>
            {
                calibrationManager.StartCalibration(exitWaitTime);
            }).SetUpdate(true);

        }

        #endregion

        #region Public Methods

        // Only Execute if 404
        public void OnErrorCodeFound(int errorCode)
        {
            //if (errorCode != 404) return;

            foreach (var errorCodeData in errorCodeDatas)
            {
                if (errorCodeData.ErrorCode == errorCode)
                {
                    ShowRecalibrationPanel(errorCodeData);
                    return;
                }
            }
        }

        #endregion


        //Testing 

        [ContextMenu("TestErrorCode")]
        public void TestErrorCode()
        {
            OnErrorCodeFound(404);
        }





        #region Usless Maybe

        // [SerializeField] private TMP_Text countdownText;
        // [SerializeField] private GameExitManager gameExitManager;

        // private void ShowErrorCodePanel(ErrorCodeData errorCodeData)
        // {
        //     errorPanelRect.gameObject.SetActive(true);
        //     errorCodeTitleText.text = errorCodeData.ErrorCodeTitle;
        //     errorCodeDescriptionText.text = errorCodeData.ErrorCodeMessage;
        //     errorPopupRect.localScale = Vector2.one * 0.5f;
        //     calibrationManager.StopCalibration();
        //     StopAllCoroutines();

        //     errorPopupRect.DOScale(1, 1).SetEase(Ease.InCubic).OnComplete(() =>
        //     {
        //         StartCoroutine(StartExitCountdown());
        //     });

        // }

        // private IEnumerator StartExitCountdown()
        // {
        //     int count = exitWaitTime;
        //     countdownText.text = count.ToString();

        //     while (count > 0)
        //     {
        //         yield return new WaitForSeconds(1);

        //         count--;
        //         countdownText.text = count.ToString();

        //     }

        //     gameExitManager.TriggerExitSequence();

        // }

        // public void OnErrorCodeFound(int errorCode)
        // {
        //     foreach (var errorCodeData in errorCodeDatas)
        //     {
        //         if (errorCodeData.ErrorCode == errorCode)
        //         {
        //             ShowErrorCodePanel(errorCodeData);
        //             return;
        //         }
        //     }
        // }

        // public void OnPlayerGetBackInFrame()
        // {
        //     StopAllCoroutines();

        //     errorPanelRect.gameObject.SetActive(false);
        //     calibrationManager.StartCalibration();
        // }
        #endregion
    }
}
