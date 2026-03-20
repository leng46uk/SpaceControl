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
        /*
        if(_inputActions == null)
        {
            Debug.LogError("InputController Awake _inputActions null !");
            return;
        }
        */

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
          _ship.TurnClockwise();
        } 

        //if (Input.GetKey(KeyCode.Keypad4) || Input.GetKey(KeyCode.A) )
        if ( _actionTurnCCW.IsPressed() )
        {
          _ship.TurnWiddershins();
        } 

    }


    private void HandleInputs_thrust()
    {

        //if (Input.GetKey( KeyCode.Keypad8) || Input.GetKey(KeyCode.W) )
        if ( _actionThrustForward.IsPressed() )
        {
            _ship.ThrustForward();
        }

        //if (Input.GetKey(KeyCode.Keypad2) || Input.GetKey(KeyCode.S) )
        if ( _actionThrustBack.IsPressed() )
        {
            _ship.ThrustBack();
        }

        //if (Input.GetKey(KeyCode.Keypad7) || Input.GetKey(KeyCode.Q) )
        if ( _actionThrustLeft.IsPressed() )
        {
            _ship.ThrustLeft();
        }

        //if (Input.GetKey( KeyCode.Keypad9) || Input.GetKey(KeyCode.E) )
        if ( _actionThrustRight.IsPressed() )
        {
           _ship.ThrustRight();
        }

    }


    private void HandleInputs_fire()
    {
        if ( _actionFirePrimary.IsPressed())
        {
            _ship.FirePrimary();
        }

        if ( _actionFireSecondary.IsPressed() )
        {
            _ship.FireSecondary();
        }

    }


}