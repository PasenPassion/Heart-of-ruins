using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;




[Serializable]
public class Parameter
{
    public int health;
    public float moveSpeed;
    public float chaseSpeed;
    public float idleTime;
    public Transform[] patrolPoints;
    public Transform[] chasePoints;
    public Transform target;
    public LayerMask targetLayer;
    public Transform attackPoint;
    public float attackArae;
    public Animator animator;
    public bool getHit;
}


public enum StateType
{
    Idle, Patrol, Chase, React, Attack, Hit, Death
}
public class FSM : MonoBehaviour
{
    

    public IState currentState;

    private Dictionary<StateType, IState> states = new Dictionary<StateType, IState>();
    
    public Parameter parameter = new Parameter();

    private RoleInformation role;
    public bool BeHit = false;
    public int num=1;

    public GameObject MagicPrefab;
    public Transform magic;
    public GameObject MoneyPrefab;
    public Transform money;
    //public bool Hurt=false;


    // Start is called before the first frame update
    void Start()
    {
        parameter.animator = GetComponent<Animator>();

        role = GameObject.Find("MainRole").GetComponent<RoleInformation>();


        states.Add(StateType.Idle, new IdleState(this));
        states.Add(StateType.Patrol, new PatrolState(this));
        states.Add(StateType.Chase, new ChaseState(this));
        states.Add(StateType.React, new ReactState(this));
        states.Add(StateType.Attack, new AttackState(this));
        states.Add(StateType.Hit, new HitState(this));
        states.Add(StateType.Death, new DeathState(this));

        TransitionState(StateType.Idle);
    }

    // Update is called once per frame
    void Update()
    {
        currentState.OnUpdate();
        //if (BeHit&&!Hurt)
        //{
        //    role.health--;
        //    Hurt = true;
        //}
    }

    public void TransitionState(StateType type)
    {
        if (currentState != null)
            currentState.OnExit();
        currentState = states[type];
        currentState.OnEnter();
    }

    public void FlipTo(Transform target)
    {
        if (target != null)
        {
            if (transform.position.x > target.position.x)
            {
                transform.localScale = new Vector3(-1, 1, 1);
            }
            else if (transform.position.x < target.position.x)
            {
                transform.localScale = new Vector3(1, 1, 1);
            }
        }
    }

    public void Drop()
    {
        var clone = Instantiate(MagicPrefab);
        clone.transform.position = magic.position;
        var clone2 = Instantiate(MoneyPrefab);
        clone2.transform.position = money.position;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            parameter.target = other.transform;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            parameter.target = null;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(parameter.attackPoint.position, parameter.attackArae);
    }
}
