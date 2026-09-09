using UnityEngine;
using UnityEngine.InputSystem;

public class InputController : MonoBehaviour
{
    private InputSystem_Actions _inputActions;
    //
    private InputAction _actionThrustForward;
    private InputAction _actionThrustBack;
    private InputAction _actionTurnCW;
    private InputAction _actionTurnCCW;
    private InputAction _actionFirePrimary;
    private InputAction _actionFireSecondary;
    private InputAction _actionThrustLeft;
    private InputAction _actionThrustRight;


    private ShipController _ship;


    private void Awake()
    {
        _inputActions = new InputSystem_Actions(); 

        var ias = _inputActions.Ship;
        _actionThrustForward = ias.ThrustForward;
        _actionThrustBack  = ias.ThrustBack;
        _actionTurnCW = ias.TurnCW;
        _actionTurnCCW = ias.TurnCCW;
        _actionThrustLeft = ias.ThrustLeft;
        _actionThrustRight = ias.ThrustRight;
        _actionFirePrimary = ias.FirePrimary;
        _actionFireSecondary = ias.FireSecondary;

    }


    public void Initialize()
    {
        
    }


    public void SetShip(ShipController sc)
    {
        //if(sc == null) Debug.LogError("InputController SetShip null !");
        _ship = sc;
    }


    private void OnEnable()
    {
        _inputActions.Ship.Enable();
    }
    //
    private void OnDisable()
    {
        _inputActions.Ship.Disable();
    }


    private void FixedUpdate()
    {
        if (_ship == null) return;

        HandleInputs_turn();
        HandleInputs_thrust();
        HandleInputs_fire();
    }


    private void HandleInputs_turn()
    {
        //if (Input.GetKey(KeyCode.Keypad6) || Input.GetKey(KeyCode.D) )
        if ( _actionTurnCW.IsPressed() )
        {
          _ship.SetThrusterInput(ThrusterType.TurnCW, 1f);
        }

        //if (Input.GetKey(KeyCode.Keypad4) || Input.GetKey(KeyCode.A) )
        if ( _actionTurnCCW.IsPressed() )
        {
          _ship.SetThrusterInput(ThrusterType.TurnCCW, 1f);
        }

    }


    private void HandleInputs_thrust()
    {

        //if (Input.GetKey( KeyCode.Keypad8) || Input.GetKey(KeyCode.W) )
        if ( _actionThrustForward.IsPressed() )
        {
            _ship.SetThrusterInput(ThrusterType.Forward, 1f);
        }

        //if (Input.GetKey(KeyCode.Keypad2) || Input.GetKey(KeyCode.S) )
        if ( _actionThrustBack.IsPressed() )
        {
            _ship.SetThrusterInput(ThrusterType.Back, 1f);
        }

        //if (Input.GetKey(KeyCode.Keypad7) || Input.GetKey(KeyCode.Q) )
        if ( _actionThrustLeft.IsPressed() )
        {
            _ship.SetThrusterInput(ThrusterType.Left, 1f);
        }

        //if (Input.GetKey( KeyCode.Keypad9) || Input.GetKey(KeyCode.E) )
        if ( _actionThrustRight.IsPressed() )
        {
           _ship.SetThrusterInput(ThrusterType.Right, 1f);
        }

    }


    private void HandleInputs_fire()
    {
        if ( _actionFirePrimary.IsPressed())
        {
            //_ship.FirePrimary();
            _ship.InputFirePrimary(1f);
        }

        if ( _actionFireSecondary.IsPressed())
        {
            //_ship.FireSecondary();
            _ship.InputFireSecondary(1f);
        }

    }


}