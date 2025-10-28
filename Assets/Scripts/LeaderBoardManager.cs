using Cysharp.Threading.Tasks;
using Firebase.Database;
using System.Threading;
using UnityEngine;
using System.Collections.Generic;
using JetBrains.Annotations;
using NUnit.Framework.Interfaces;
using System.Runtime.Serialization.Json;
using UnityEngine.Assertions.Must;
using Unity.VisualScripting.Antlr3.Runtime;
using Unity.VisualScripting;
using Cysharp.Threading.Tasks.Triggers;
using UnityEngine.Events;
public class LeaderBoardManager : MonoBehaviour
{
    private static LeaderBoardManager instance;
    public static LeaderBoardManager Instance => instance;
    public UnityEvent<List<LeaderBoardData>> loadUpdateEvent;
    private DatabaseReference leaderboardRef;
    
    private CancellationTokenSource cancelCtr;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }

    private async UniTaskVoid Start()
    {
        await FirebaseInitializer.Instance.WaitForInitializationAsync();

        leaderboardRef = FirebaseDatabase.DefaultInstance.RootReference.Child("leaderboard");

        leaderboardRef.ValueChanged += (sender , args) => LoadLeaderBoardAsync().Forget();

        ProfileManager.Instance.ChangeNickname.AddListener(async (nickname) =>
        {
            if(!AuthManager.Instance.IsLoggedIn)
            {
                return;
            }

            var userRef = leaderboardRef.Child(AuthManager.Instance.UserId);
            Dictionary<string, object> changeValue = new Dictionary<string, object>();
            changeValue.Add("nickname", nickname);
            await userRef.UpdateChildrenAsync(changeValue);
        });
    }
    
    public async UniTask<(bool success , string error)> SaveLeaderBoardAsync(int score)
    {
        if(!AuthManager.Instance.IsLoggedIn)
        {
            return (false, "로그인이 필요합니다.");
        }
        
        string uid = AuthManager.Instance.UserId;
        string json = new LeaderBoardData(ProfileManager.Instance.CachedProfile.nickname ?? "익명", score).ToJson();

        try
        {
            Debug.Log("[LeaderBoard] 리더보드 데이터 저장 중");
            
            DatabaseReference userRef = leaderboardRef.Child(uid);
            await userRef.SetRawJsonValueAsync(json).AsUniTask();

            Debug.Log("[LeaderBoard] 리더보드 데이터 저장 완료");
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[LeaderBoard] 리더보드 데이터 저장 실패: {ex.Message}");
            return (false, ex.Message);
        }
        return (true, null);
    }

    public async UniTask<List<LeaderBoardData>> LoadLeaderBoardAsync()
    {
        Debug.Log($"[LeaderBoard] 데이터 로드 중");
        List<LeaderBoardData> datas = new List<LeaderBoardData>();
        try
        {
            DataSnapshot snapshot = await leaderboardRef.GetValueAsync().AsUniTask();
            if (snapshot.Exists)
            {
                foreach (var data in snapshot.Children)
                {
                    var learderBoardData = LeaderBoardData.FromJson(data.GetRawJsonValue());
                    datas.Add(learderBoardData);
                }
            }
            Debug.Log($"[LeaderBoard] 데이터 로드 완료: {datas.Count}");
            loadUpdateEvent?.Invoke(datas);
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[LeaderBoard] 로드 실패: {ex.Message}");
        }
        return datas;
    }
}
