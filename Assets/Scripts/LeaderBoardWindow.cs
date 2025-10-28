using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class LeaderBoardWindow : MonoBehaviour
{
    public GameObject prefab;
    public Transform prefabParent;
    public Button closeButton;

    private List<GameObject> prefabs = new List<GameObject>();
    private CancellationTokenSource cancelCtr;

    private void Start()
    {
        LeaderBoardManager.Instance.loadUpdateEvent.AddListener(UpdateUI);
        cancelCtr = new CancellationTokenSource();

        closeButton.onClick.AddListener(() => Close());
        Close();
    }

    public void Open()
    {
        gameObject.SetActive(true);
    }

    private void UpdateUI(List<LeaderBoardData> datas)
    {
        int count = prefabs.Count;
        if(count < datas.Count)
        {
            for(int i = count; i < datas.Count; i++)
            {
                prefabs.Add(Instantiate(prefab, prefabParent));
            }
        }

        for(int i = 0; i < datas.Count; i++)
        {
            var nickName = prefabs[i].transform.GetChild(0).GetComponent<TextMeshProUGUI>();
            var score = prefabs[i].transform.GetChild(1).GetComponent<TextMeshProUGUI>();

            nickName.text = datas[i].nickname;
            score.text = datas[i].score + "";
        }
    }

    public void Close()
    {
        gameObject.SetActive(false);
        if(cancelCtr != null && !cancelCtr.IsCancellationRequested)
        {
            cancelCtr?.Cancel();
            cancelCtr?.Dispose();
        }
    }
}
