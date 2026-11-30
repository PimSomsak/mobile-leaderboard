using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public struct PlayerData
{
    public string playerId;
    public string playerName;
    public int rankNumber;
    public int playerScore;
    public int bossNo;
    public Texture profileTexture;

    public PlayerData(int rankNumber, string playerName,string playerId, int playerScore, int bossNo, Texture profileTexture)
    {
        this.rankNumber = rankNumber;
        this.playerId = playerId;
        this.playerName = playerName;
        this.playerScore = playerScore;
        this.bossNo = bossNo;
        this.profileTexture = profileTexture;
    }
}


public class RankData : MonoBehaviour
{
    
    [SerializeField] private RawImage profileImg;
    [SerializeField] private Texture defaultProfileTexture;
    [SerializeField] private TMP_Text rankText;
    [SerializeField] private TMP_Text playerNameText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text bossText;

    
    public void SetData(PlayerData playerData)
    {
        profileImg.texture =
            playerData.profileTexture != null
            ? playerData.profileTexture : defaultProfileTexture;

        rankText.text = playerData.rankNumber.ToString();
        playerNameText.text = playerData.playerName;
        scoreText.text = playerData.playerScore.ToString("0");
        bossText.text = playerData.bossNo.ToString();
    }
}
