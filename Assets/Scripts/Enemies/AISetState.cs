using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public enum EnemyStates { Idle, Walk, Run, Jump, Fall, Fly, Dash, Attack, Hit, Die }

public class AISetState : MonoBehaviour
{
    private AIMovement _movement;
    private AIPosition _position;

    private Rigidbody2D _rigidbody2D;

    public EnemyStates CurrentState;
    [Header("Enemy")]

    public bool isGroundEnemy;
    public bool isAirEnemy;

    public bool CanDoDifferentWork;
    [SerializeField] private float _idleTime = 1.5f;
    [Space(5)]
    [Header("Abilities")]
    [SerializeField] private bool isCanIdle;
    [SerializeField] private bool isCanRun;
    [SerializeField] private bool isCanDash;
    [SerializeField] private bool isCanJump;
    [SerializeField] private bool isJumped;
    [Space(5)]

    [Header("Following a player and more ...")] 
    public bool isPlayerHere;
    [SerializeField] private bool _canFollowPlayer;

    [SerializeField] private float _playerFollowTime = 2;
    [SerializeField] private float _rejumpTime = 1;
    [SerializeField] private float _playerِDistance = 2;

    private bool isJumpStarted;

    void Start()
    {
        _movement = GetComponent<AIMovement>();
        _position = GetComponent<AIPosition>();
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if(_canFollowPlayer && _position.PlayerRaycast)
        {
            isPlayerHere = true;
            StartCoroutine(_thePLayerIsNotHere());
        }
        if(CanDoDifferentWork)
        {
            if(isGroundEnemy)
            {
                if (_rigidbody2D.linearVelocityY <= 0 && !_position.isGrounded)
                    CurrentState = EnemyStates.Fall;
                else if (CurrentState == EnemyStates.Jump)
                {
                    CurrentState = EnemyStates.Jump;
                    StartCoroutine(_theRejumpTimer());
                }
                 else if (_position.IsPlayerVisible() && _position.PlayerRaycast.distance < _playerِDistance)
                    CurrentState = EnemyStates.Attack;
                else if (isCanDash && _position.IsPlayerVisible())
                    CurrentState = EnemyStates.Dash;
                else if (_position.IsPlayerVisible() && !isCanDash && isCanRun)
                    CurrentState = EnemyStates.Run;
                else if (_position.isGrounded && CurrentState != EnemyStates.Idle)
                    CurrentState = EnemyStates.Walk;
                else if(_position.isGrounded)
                    CurrentState = EnemyStates.Walk;
            }
            else if (isAirEnemy)
            {
                
            }
        }
    }

    private void FixedUpdate()
    {
        _theSwitchStates();
    }

    private void _theSwitchStates()
    {
        switch (CurrentState)
        {
            case EnemyStates.Fly:

            case EnemyStates.Idle:
                _rigidbody2D.linearVelocity = new Vector2(0, _rigidbody2D.linearVelocity.y);
                break;
            case EnemyStates.Walk:
                CanDoDifferentWork = true;
                _movement.TheWalk();
                break;
            case EnemyStates.Run:
                CanDoDifferentWork = true;
                _movement.TheRun();
                break;
            case EnemyStates.Jump:
                CanDoDifferentWork = false;
                if (!isJumpStarted)
                {
                    _movement.TheJump();
                    isJumpStarted = true;
                    StartCoroutine(_theRejumpTimer());
                }
                else if (!isJumped && _position.isGrounded)
                {
                    isJumpStarted = false;
                    CanDoDifferentWork = true;
                    CurrentState = EnemyStates.Walk;
                }
                break;
            case EnemyStates.Fall:
                CanDoDifferentWork = false;
                break;
            case EnemyStates.Dash:
                CanDoDifferentWork = false;
                _movement.TheDash();
                break;
            case EnemyStates.Hit:
                CanDoDifferentWork = false;
                break;
            case EnemyStates.Die:
                CanDoDifferentWork = false;
                break;
        }
    }

    public void TheSetCanDoDifferentWork(bool canDoDifferentWork)
    {
        CanDoDifferentWork &= canDoDifferentWork;
    }

    public void TheSetIDLEMode()
    {
        if (isCanIdle)
        {
            int randomNumber = UnityEngine.Random.Range(1, 6);
            if(randomNumber == 3)
            {
                CurrentState = EnemyStates.Idle;
            }
            StartCoroutine(_theIDLETimer());
        }
    }

    public void The_Set_State(EnemyStates state)
    {
        CurrentState = state;
    }

    private IEnumerator _thePLayerIsNotHere()
    {
        yield return new WaitForSeconds(_playerFollowTime);
        isPlayerHere = false;
    }
    private IEnumerator _theIDLETimer()
    {
        yield return new WaitForSeconds(_idleTime);
        CurrentState = EnemyStates.Walk;
    }
    private IEnumerator _theRejumpTimer()
    {
        isJumped = true;
        yield return new WaitForSeconds(_rejumpTime);
        isJumped = false;
    }
}
