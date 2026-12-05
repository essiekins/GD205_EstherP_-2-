using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI;

public class BasicNav : MonoBehaviour{

    public Transform destination;
    NavMeshAgent basicAgent;
    InputAction cursorAction;
    InputAction clickAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        basicAgent = GetComponent<NavMeshAgent>();
        cursorAction = InputSystem.actions.FindAction("Point");
        clickAction = InputSystem.actions.FindAction("Attack");

    }

    // Update is called once per frame
    void Update(){
        basicAgent.SetDestination(destination.position);
    
    Ray beam = Camera.main.ScreenPointToRay(cursorAction.ReadValue<Vector2>());
    RaycastHit BeamHit = new RaycastHit();//stores all info on hit or click etc.

    }
}
