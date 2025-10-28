using Cysharp.Threading.Tasks;
using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using System.Threading;
using System;
public class ScoreWindow : MonoBehaviour
{
    public Transform prefabParent;
    public GameObject scoreTab;
    public Button closeButton;

    private List<GameObject> scoreTabs = new List<GameObject>();
    private CancellationTokenSource cancelctr;

    public void Start()
    {
        cancelctr = new CancellationTokenSource();

        for (int i = 0; i < 10; i++)
        {
            scoreTabs.Add(Instantiate(scoreTab, prefabParent));
            scoreTabs[i].SetActive(false);
        }

        closeButton.onClick.AddListener(() => Close());
        Close();
    }


    public async UniTaskVoid Open()
    {
        try
        {
            Debug.Log("[Score Window] 초기화 대기중");
            await FirebaseInitializer.Instance.WaitForInitializationAsync().AttachExternalCancellation(cancelctr.Token);
            Debug.Log("[Score Window] 초기화 완료");
        }
        catch (OperationCanceledException)
        {
            Debug.Log("[Score Window] 초기화중 취소");
            return;
        }

        if (!AuthManager.Instance.IsLoggedIn)
        {
            Debug.Log("[Score Window] 로그인이 필요합니다.");
            return;
        }

        List<ScoreData> datas = await ScoreManager.Instance.LoadHistoryAsync();

        for(int i = 0; i < datas.Count; i++)
        {
            scoreTabs[i].SetActive(true);
            var find = scoreTabs[i].transform.GetChild(0);
            if(find != null)
            {   
                var text = find.GetComponent<TextMeshProUGUI>();
                text.text = datas[i].GetScoreFormat();
            }
        }

        gameObject.SetActive(true);
    }

    public void Close()
    {
        for(int i = 0; i < scoreTabs.Count; i++)
        {
            scoreTabs[i].SetActive(false);
        }
        if(cancelctr != null && !cancelctr.IsCancellationRequested)
        {
            cancelctr?.Cancel();
            cancelctr?.Dispose();
        }

        cancelctr = new CancellationTokenSource();
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        cancelctr.Cancel();
        cancelctr.Dispose();
    }
}
