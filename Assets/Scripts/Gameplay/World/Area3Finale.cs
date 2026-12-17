using PirateQuest.UI;
using UnityEngine;

namespace PirateQuest.Gameplay.World
{
    public sealed class Area3Finale : MonoBehaviour
    {
        [Header("Tag")]
        [SerializeField] private string enemyTag = "Enemy";
        [SerializeField] private string smallMapTag = "SmallMap";

        [Header("引用")]
        [SerializeField] private GameObject[] smallMaps;
        [SerializeField] private GameObject bigMap;
        [SerializeField] private VictoryPanel victoryPanel;

        [Header("时间")]
        [SerializeField] private float bigMapDuration = 0.5f;
        [SerializeField] private float victoryDelay = 0.3f;

        private bool smallMapsShown;
        private bool bigMapShown;
        private bool victoryShown;
        private float bigMapEndTime;

        private void Start()
        {
            foreach (GameObject map in smallMaps)
            {
                map.SetActive(false);
            }

            bigMap.SetActive(false);
        }

        private void Update()
        {
            if (!smallMapsShown)
            {
                if (GameObject.FindWithTag(enemyTag) != null)
                {
                    return;
                }

                smallMapsShown = true;

                foreach (GameObject map in smallMaps)
                {
                    map.SetActive(true);
                }

                return;
            }

            if (!bigMapShown)
            {
                if (GameObject.FindWithTag(smallMapTag) != null)
                {
                    return;
                }

                bigMapShown = true;
                bigMap.SetActive(true);
                bigMapEndTime = Time.time + bigMapDuration + victoryDelay;
                return;
            }

            if (!victoryShown && Time.time >= bigMapEndTime)
            {
                victoryShown = true;

                if (victoryPanel != null)
                {
                    victoryPanel.Show();
                }
            }
        }
    }
}
