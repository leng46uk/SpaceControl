using UnityEngine;

[ExecuteAlways]
public class StarfieldController : MonoBehaviour
{
    public static StarfieldController Instance { get; private set; }
    [SerializeField] private ParticleSystem _particleSystem;
    [SerializeField] private StarfieldData _starfieldData;
    private ParticleSystem.Particle[] _particles;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning(
                $"Duplicate {nameof(StarfieldController)} found. Destroying '{gameObject.name}'.",
                this);

            Destroy(gameObject);
            return;
        }

        Instance = this;

        if(_particleSystem == null)
        {
            Debug.LogError("StarfieldController  --_particleSystem not assigned.");
        }

         if(_starfieldData == null)
        {
            Debug.LogError("StarfieldController  --_starfieldData not assigned.");
        }
        
    }


    private void OnEnable()
    {
         if (!Application.isPlaying)
        {
            //
            // Editor Only
            //
             GenerateStars();
        }
    }


    private void OnValidate()
    {
        if (isActiveAndEnabled)
        {
            GenerateStars();
        }
    }


    public void GenerateStars()
    {
        //Debug.Log("GenerateStars --start");

        if (_particleSystem == null)
        {
            Debug.LogError("StarfieldController --_particleSystem NULL !");
            return;
        }
        
        if (_starfieldData == null)
        {
            Debug.LogError("StarfieldController --_starfieldData NULL !");
            return;
        }
        
        if (_starfieldData.Palette == null){
            Debug.LogError("StarfieldController --_starfieldData.Palette  NULL !");
            return;
        }

        if(_starfieldData.Palette.Length == 0)
        {
            Debug.LogError("StarfieldController --_starfieldData.Palette.Length  zero !");
            return;
        }

        var main = _particleSystem.main;
        main.maxParticles = _starfieldData.StarCount;

        //int count = _settings.starCount;
        //_particles = new ParticleSystem.Particle[count];
        _particles = new ParticleSystem.Particle[ _starfieldData.StarCount ];

        //Random.InitState(_starfieldData.RandomSeed);
        System.Random scoped_random = new System.Random(_starfieldData.RandomSeed);

        for (int i = 0; i < _starfieldData.StarCount; i++)
        {
            _particles[i] = CreateStar(scoped_random);
        }

        //_particleSystem.Play();
        _particleSystem.SetParticles( _particles, _particles.Length );
        //_particleSystem.Play();
        
        //Debug.Log($"Starfield: set {_particles.Length} particles, system reports {_particleSystem.particleCount}");
        //Debug.Log("GenerateStars --end");
    }


    private ParticleSystem.Particle CreateStar(System.Random scopedSystemRandom)
    {
        ParticleSystem.Particle particle = new ParticleSystem.Particle();

        Vector3 direction = UtilitiesMathRandom.RandomDirectionOnSphere(scopedSystemRandom);
        particle.position = direction * _starfieldData.Radius;
        particle.startSize = UtilitiesMathRandom.RandomRange_float(scopedSystemRandom, _starfieldData.SizeRange.x, _starfieldData.SizeRange.y);

        int palette_index = scopedSystemRandom.Next(0, _starfieldData.Palette.Length); // Next(min, maxExclusive) for ints
        particle.startColor = _starfieldData.Palette[ palette_index ];

        particle.remainingLifetime = 999999f;
        particle.startLifetime = 999999f;

        //Debug.Log($"Sample particle: pos={particle.position}, size={particle.startSize}, color={particle.startColor}");
        return particle;
    }



    public void ApplySettingsData()
    {
    }

    /// <summary>
    /// Applies a fraction of world rotation to the starfield.
    /// Call this when the gameplay sphere rotates.
    /// </summary>
    public void ApplyWorldRotation(Quaternion worldDeltaRotation)
    {
        Quaternion background_rotation = Quaternion.Slerp(
            Quaternion.identity,
            worldDeltaRotation,
            _starfieldData.RotationFactor);

        transform.rotation = background_rotation * transform.rotation;
    }


    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }


    public void Clear()
    {
        if (_particleSystem == null)
            return;

        _particleSystem.Clear();
    }



}