using UnityEngine; //Vector3
using System; //for "serializable" & action
using System.Collections.Generic; //for List

namespace ClinicalXR.Reach
{
   [Serializable] //allows you to type and save target positions into a list in the editor
   public class TargetDefinition
    {
        public string id = "Target1"; // the name of the target the participant reaches for 
        public Vector3 targetLocalPosition = new Vector3(0.0f, 0.0f, 0.0f);
    }

    public enum TrialPhase //the states a trial can be in
    {
        Idle,
        HoldingHome,
        Reaching,
        SessionComplete //every trial is done
    }

    public struct TrialRecord //record trial events
    {
        public int trialIndex; // trial no. (20 trials per session are recommended)
        public string targetId; //target name 
        public Vector3 homeLocal; //the home sphere's postion relative to the body reference point
        public Vector3 targetLocal; //the target sphere's postion relative to the body reference point
        public double targetOnsetTime; // the time the target appear (after the 1s home hold)
        public double homeExitTime; //The first frame after the target appears where the hand is outside the home sphere
        public double hitTime; //The frame the hand enters the target sphere.
        public bool success; //it is true if the patient manages to reach for the target on time
    }
    
    public class ReachTrialManager : MonoBehaviour
    {
        public TrialPhase currentPhase;
        public string currentTargetId; 

        //trial properties (getters and setters )
        public TrialPhase CurrentPhase { get; private set; } = TrialPhase.Idle; //setter is private to reach trial manager
        public string CurrentTargetId { get; private set; } = " ";
        
        //Protocal: for insepector (the rules/contract)
        public List<TargetDefinition> targets = new List<TargetDefinition>();
        public bool startAutomatically = true; // so the session can begin automatically when you press play

        

    }

    

} //namespace ClinicalXR.Reach 