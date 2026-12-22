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