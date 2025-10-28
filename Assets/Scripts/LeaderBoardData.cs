using Firebase.Database;
using System;
using UnityEngine;

[Serializable]
public class LeaderBoardData
{
    public string nickname;
    public int score;
    public object timestamp;

    public LeaderBoardData() { }
    public LeaderBoardData(string nickname, int score)
    {
        this.nickname = nickname;
        this.score = score;
        this.timestamp = ServerValue.Timestamp;
    }

    public DateTime GetDateTime()
    {
        return DateTimeOffset.FromUnixTimeMilliseconds(long.Parse(timestamp.ToString())).LocalDateTime;
    }

    public string GetDateTimeToString()
    {
        return GetDateTime().ToString("yyyy-mm-dd HH-mm-ss");
    }

    public string GetDateTimeToFormating()
    {
        return string.Format("{0}    {1}", GetDateTimeToString(), score);
    }

    public string ToJson() 
    { 
        return JsonUtility.ToJson(this);
    }

    public static LeaderBoardData FromJson(string json)
    {
        return JsonUtility.FromJson<LeaderBoardData>(json);
    }
}
