using System.Collections;
using UnityEngine;
using Cinemachine;
using UnityEngine.Playables;

public class MainDirec : MonoBehaviour
{
    [Header("Group S0")]
    [SerializeField] private GameObject gS0;
    [SerializeField] private PlayableDirector dr0;
    [SerializeField] private AudioSource audioSource;
    
    
    [Header("Group S1")]
    [SerializeField] private GameObject gS1;
    [SerializeField] private PlayableDirector dr1;
    private bool isStarted = false;
    [SerializeField] private CinemachineVirtualCamera virtualCamera;
    [SerializeField] private CM_RotateDown cmRotateDown;
    [SerializeField] private Car_Move car;
    [SerializeField] private Transform cmCrossCar;
    [SerializeField] private Transform lookAtCube;

    [Header("Group S2")] 
    [SerializeField] private GameObject gS2;
    [SerializeField] private PlayableDirector dr2;
    
    [Header("Group S3")] 
    [SerializeField] private GameObject gS3;
    [SerializeField] private PlayableDirector dr3;
    
    void Start()
	{
        // gS0.SetActive(false);
        gS1.SetActive(false);
        gS2.SetActive(false);
        gS3.SetActive(false);
	}
    
    void Update()
    {
        if (!isStarted && Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(PlayDirector());
        }
    }

    [ContextMenu("开始！")]
    public void StartPlay()
    {
        StartCoroutine(PlayDirector());
    }

    IEnumerator PlayDirector()
    {
        #region Scene_0

        Debug.Log("Scene 0 Played");
        gS0.SetActive(true);
        
        dr0.Play();
        yield return new WaitForSeconds((float)dr0.duration);
        
        gS0.SetActive(false);
        Debug.Log("Scene 0 Finished");

        #endregion
        
        
        #region Scene_1

        Debug.Log("Scene 1 Played");
        gS1.SetActive(true);
        
        isStarted = true;
        car.StartMoving();
        audioSource.Play();
        yield return cmRotateDown.MoveRoutine();
        car.StopMoving();
        yield return new WaitForSeconds(0.5f);
        
        Debug.Log("play move in");
        virtualCamera.LookAt = null;
        virtualCamera.Follow = cmCrossCar;
        dr1.Play();
        
        yield return new WaitForSeconds(0.5f);
        virtualCamera.LookAt = lookAtCube;
        yield return new WaitForSeconds((float)dr1.duration);
        
        gS1.SetActive(false);
        Debug.Log("Scene 1 Finished");

        #endregion
        
        
        #region Scene_2

        Debug.Log("Scene 2 Played");
        gS2.SetActive(true);
        
        dr2.Play();
        yield return new WaitForSeconds((float)dr2.duration);
        
        gS2.SetActive(false);
        Debug.Log("Scene 2 Finished");
        
        #endregion
        
        
        #region Scene_3

        Debug.Log("Scene 3 Played");
        gS3.SetActive(true);
        
        dr3.Play();
        yield return new WaitForSeconds((float)dr3.duration);
        
        gS3.SetActive(false);
        Debug.Log("Scene 3 Finished");
        
        #endregion

        yield return null;
    }
}
