using EmotionTracker;
using TMPro;
using UnityEngine;

public class StressBar : MonoBehaviour
{
    private MoveOnBeat MoveOnBeat;
    int StressIndex = 0;
    [SerializeField] private GameObject Stress1;
    [SerializeField] private GameObject Stress2;
    [SerializeField] private GameObject Stress3;
    void Start()
    {
        Stress1.SetActive(false);
        Stress2.SetActive(false);
        Stress3.SetActive(false);
    }

    void Update()
    {
        
    }
    
    public void CheckStress()
    {
        Spawner spawner = FindAnyObjectByType<Spawner>(); 
        Debug.Log("PRINT COMPUTER" + spawner.GetCurrentEncounterExpression());
        if (ComputerVisionReceiver.CurrentEmotion.ToString()!= MoveOnBeat.GetEspressione())
        {
            Debug.Log("Aggiungi Stress");
            StressIndex++;
            stressDisplay();
            MaxStressReach();
        }

    }
    void stressDisplay()
    {
        if(StressIndex==1)
        {
            Stress1.SetActive(true);
        }
        else if(StressIndex==2)
        {
            Stress2.SetActive(true);
        }
        else if(StressIndex==3)
        {
            Stress3.SetActive(true);
        }
    }
    void MaxStressReach()
    {
        if(StressIndex==3)
        {
            Debug.Log("Game Over");
        }
    }   
}
