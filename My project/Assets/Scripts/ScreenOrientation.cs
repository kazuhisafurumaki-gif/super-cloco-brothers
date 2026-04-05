using UnityEngine;

public class ScreenOrientationLock : MonoBehaviour
{
    void Awake()
    {
        Screen.orientation = UnityEngine.ScreenOrientation.LandscapeLeft;
        Screen.autorotateToPortrait = false;
        Screen.autorotateToPortraitUpsideDown = false;
        Screen.autorotateToLandscapeLeft = true;
        Screen.autorotateToLandscapeRight = true;
    }
}
