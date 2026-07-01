using UnityEngine;
using UnityEngine.UI;

namespace DefaultNamespace
{
    public class PlayerScoreView : MonoBehaviour
    {

        public Text Number
        {
            get => number;
            set => number = value;
        }

        public Image PlayerImage
        {
            get => playerImage;
            set => playerImage = value;
        }

        public Text PlayerName
        {
            get => playerName;
            set => playerName = value;
        }

        public Text PlayerScore
        {
            get => playerScore;
            set => playerScore = value;
        }

        [SerializeField] private Text number;
        [SerializeField] private Image playerImage;
        [SerializeField] private Text playerName;
        [SerializeField] private Text playerScore;
    }
}