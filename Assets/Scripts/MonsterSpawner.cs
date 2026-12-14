using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    //This number tracks how much time there is until the next item spawns
    //It changes in real time, always counting down to 0
    public float SkullCountdown;
    public float SkeletonCountdown;

    //This number tracks how much time there is between items spawning
    //It never changes, but Countdown uses it to know what to reset to after triggering
    public float SpawnTime;

    //This is the object that should spawn when the timer triggers. It can be any prefab
    public GameObject Skull;
    public GameObject Skeleton;

    //This sets how far from the spawner the spawned object can spawn
    //The object spawns in a random location within this x and y distance of the spawner
    //If set to 0,0, the object always spawns right on top of the spawner
    public Vector2 Range;

    private PlayerMovement playerStats;
    public int levelsAbove3 = 0;

    //Controls how much faster enemies spawn for each level above 3 (0.25 = 25% faster per level)
    public float speedIncreasePerLevel = 0.25f;

    void Update()
    {
        GameObject player = GameObject.FindWithTag("Player");
        playerStats = player.GetComponent<PlayerMovement>();

        //Calculate how many levels past Level 3 (which is Level == 2) the player currently is
        levelsAbove3 = Mathf.Max(0, playerStats.Level - 2);

        //Calculate the speed multiplier (1.0 at Level 3 or lower, increasing for every level above 3)
        float speedMultiplier = 1f + (levelsAbove3 * speedIncreasePerLevel);

        if (playerStats.Level >= 1)
        {
            SkullCountdown -= Time.deltaTime * 2 * speedMultiplier;

            if (playerStats.Level >= 2)
            {
                SkeletonCountdown -= Time.deltaTime * speedMultiplier;

            }

        }
        else
        {
            //Every frame, make the Countdown variable go down in real time.
            SkullCountdown -= Time.deltaTime;
        }






        //If Countdown hits 0, that means it's time to spawn the new object
        if (SkullCountdown <= 0)
        {
            //First we decide where the object should spawn.
            //We take the spawner's position (transform.position) and offset it by the random spawn range
            Vector3 where = transform.position + new Vector3(Random.Range(-Range.x, Range.x),
                Random.Range(-Range.y, Range.y), 0);

            //This line of code actually spawns the object. Ignore 'Quaternion.identity' for now
            Instantiate(Skull, where, Quaternion.identity);

            //Finally, reset the Countdown timer so that the countdown starts all over again
            SkullCountdown = SpawnTime;
        }

        if (SkeletonCountdown <= 0)
        {
            //First we decide where the object should spawn.
            //We take the spawner's position (transform.position) and offset it by the random spawn range
            Vector3 where = transform.position + new Vector3(Random.Range(-Range.x, Range.x),
                Random.Range(-Range.y, Range.y), 0);

            //This line of code actually spawns the object. Ignore 'Quaternion.identity' for now
            Instantiate(Skeleton, where, Quaternion.identity);

            //Finally, reset the Countdown timer so that the countdown starts all over again
            SkeletonCountdown = SpawnTime;
        }
    }
}
