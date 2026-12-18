
using System.Collections;
using UnityEngine;

public class LevelUnlockEnvironment : MonoBehaviour
{
    [System.Serializable]
    public class LevelEnvironment
    {
        [Header("Unlock Requirement")]
        public int requiredLevel = 2;

        [Header("Environment Objects")]
        public GameObject[] objectsToDisable;
        public GameObject[] objectsToEnable;

        [Header("Player Position")]
        public bool movePlayer = true;
        public Vector3 targetPosition;
        public Vector3 targetRotation;

        [Header("Camera Animation")]
        public GameObject cameraAnimation;
        public float animationDuration = 5f;

        [Header("After Animation")]
        public GameObject objectToDisable;
    }

    [Header("Environment Changes")]
    public LevelEnvironment[] environmentChanges;

    [Header("Player")]
    public GameObject player;

    [Header("Player Skin")]
    public Renderer[] playerSkinRenderers;

    private Coroutine[] cameraCoroutines;

    void Start()
    {
        cameraCoroutines = new Coroutine[environmentChanges.Length];

        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject;
        }

        UpdateEnvironment();
    }

    public void UpdateEnvironment()
    {
        int highestUnlockedLevel =
            LevelUnlockManager.GetHighestUnlockedLevel();

        for (int i = 0; i < environmentChanges.Length; i++)
        {
            LevelEnvironment change = environmentChanges[i];

            bool isUnlocked =
                highestUnlockedLevel >= change.requiredLevel;

            // Environment Objects
            if (change.objectsToDisable != null)
            {
                foreach (GameObject obj in change.objectsToDisable)
                {
                    if (obj != null)
                        obj.SetActive(!isUnlocked);
                }
            }

            if (change.objectsToEnable != null)
            {
                foreach (GameObject obj in change.objectsToEnable)
                {
                    if (obj != null)
                        obj.SetActive(isUnlocked);
                }
            }

            if (!isUnlocked)
            {
                if (change.cameraAnimation != null)
                    change.cameraAnimation.SetActive(false);

                continue;
            }

            string playedKey =
                "LevelCameraAnimationPlayed_" + change.requiredLevel;

            bool hasPlayed = PlayerPrefs.GetInt(playedKey, 0) == 1;

            if (!hasPlayed)
            {
                PlayerPrefs.SetInt(playedKey, 1);
                PlayerPrefs.Save();

                if (cameraCoroutines[i] != null)
                    StopCoroutine(cameraCoroutines[i]);

                cameraCoroutines[i] = StartCoroutine(
                    PlayCameraAnimation(change)
                );
            }
            else
            {
                if (change.cameraAnimation != null)
                    change.cameraAnimation.SetActive(false);
            }
        }
    }

    IEnumerator PlayCameraAnimation(LevelEnvironment change)
    {
        // Hide Player Skin
        if (playerSkinRenderers != null)
        {
            foreach (Renderer skin in playerSkinRenderers)
            {
                if (skin != null)
                    skin.enabled = false;
            }
        }

        // Move Player
        if (player != null && change.movePlayer)
        {
            CharacterController characterController =
                player.GetComponent<CharacterController>();

            if (characterController != null)
            {
                characterController.enabled = false;
            }

            player.transform.SetPositionAndRotation(
                change.targetPosition,
                Quaternion.Euler(change.targetRotation)
            );

            if (characterController != null)
            {
                characterController.enabled = true;
            }

            Debug.Log("Player moved to: " + change.targetPosition);
        }

        // Enable Camera Animation
        if (change.cameraAnimation != null)
            change.cameraAnimation.SetActive(true);

        yield return new WaitForSeconds(change.animationDuration);

        // Disable Camera Animation
        if (change.cameraAnimation != null)
            change.cameraAnimation.SetActive(false);

        // Disable Object After Animation
        if (change.objectToDisable != null)
            change.objectToDisable.SetActive(false);

        // Show Player Skin
        if (playerSkinRenderers != null)
        {
            foreach (Renderer skin in playerSkinRenderers)
            {
                if (skin != null)
                    skin.enabled = true;
            }
        }
    }

    public static void ResetCameraAnimationRecords()
    {
        for (int level = 2; level <= 4; level++)
        {
            string key = "LevelCameraAnimationPlayed_" + level;
            PlayerPrefs.DeleteKey(key);
        }

        PlayerPrefs.Save();

        Debug.Log("Camera Animation and Player Position Records Reset!");
    }
}