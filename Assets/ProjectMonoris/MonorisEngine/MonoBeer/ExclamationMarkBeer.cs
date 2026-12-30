using UnityEngine;

public class ExclamationMarkBeer : MonoBehaviour
{

    float timeLimit;
    float timeCounter;

    void Start()
    {
        timeLimit = 0.5f;
    }

    // Update is called once per frame
    void Update()
    {
        timeCounter += Time.deltaTime;
        if (timeCounter > timeLimit)
            Destroy(this.gameObject);
    }
}
