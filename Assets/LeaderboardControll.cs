    using DefaultNamespace;
    using UnityEngine;

    public class LeaderboardControll : MonoBehaviour
    {
        [Header("Zone Settings")] 
        [SerializeField] private int currentNumber; 
        
        [Header("Views Settings")] 
        [SerializeField] private PlayerScoreView[] _playerScoreViews;
        [SerializeField] private GameObject backImage;

        [SerializeField] private PlayerScoreView upperColl;
        [SerializeField] private PlayerScoreView downColl;

        private PlayerScoreView currentScore;
        
        private void Start()
        {
            if (currentNumber <= _playerScoreViews.Length)
            { 
                currentScore = _playerScoreViews[currentNumber];
                
                backImage.transform.SetParent(currentScore.transform, false);
                backImage.transform.SetAsFirstSibling();
            
                SetColl(downColl);
                SetColl(upperColl);
            }
            else
            {
                Debug.LogError("No player score view found");
            }
        }

        private void LateUpdate()
        {
            if (currentScore)
            {
                if (currentScore.transform.position.y < downColl.transform.position.y)
                {
                    downColl.gameObject.SetActive(true);
                }
                else
                {
                    downColl.gameObject.SetActive(false);

                }

                if (currentScore.transform.position.y > upperColl.transform.position.y)
                {
                    upperColl.gameObject.SetActive(true);
                }
                else
                {
                    upperColl.gameObject.SetActive(false);

                }
            }
        }

        private void SetColl(PlayerScoreView scoreView)
        {
            scoreView.Number.text = currentScore.Number.text;
            scoreView.PlayerName.text = currentScore.PlayerName.text;
            scoreView.PlayerScore.text = currentScore.PlayerScore.text;
            scoreView.PlayerImage.sprite = currentScore.PlayerImage.sprite;
        }
    }
