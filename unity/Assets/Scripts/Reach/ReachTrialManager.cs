using UnityEngine; //Vector3
using System; //for "serializable" & action

namespace ClinicalXR.Reach
{
   [Serializable] //allows you to type and save target positions into a list in the editor
   public class TargetDefinition
    {
        public string id = "Target1"; // the name of the target the participant reaches for 
        public Vector3 targetLocalPosition = new Vector3(0.0f, 0.0f, 0.0f);
    }
    
    public class ReachTrialManager : MonoBehaviour
    {

    }
    

} //namespace ClinicalXR.Reach 