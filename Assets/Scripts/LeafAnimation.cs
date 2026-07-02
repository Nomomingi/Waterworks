using System.Collections.Generic;
using UnityEngine;


    public class MailboxTarget : MonoBehaviour
    {
        [Header("Mailbox Components")]
        [SerializeField] private Collider2D _collider = null;
        [SerializeField] private GameObject _wholeMailbox = null;
        [SerializeField] private GameObject _brokenMailbox = null;
        [SerializeField] private Transform _shardOrigin = null;
        [SerializeField] private Transform _letterOrigin = null;
        [SerializeField] private List<Rigidbody2D> _woodShardsList = new();
        [SerializeField] private List<Rigidbody2D> _lettersList = new();

        [Header("Shard Burst Settings")]
        [SerializeField] private float _minimumShardSpeed = 5.5f;
        [SerializeField] private float _maximumShardSpeed = 11f;
        [SerializeField] private float _shardFanAngle = 140f;
        [SerializeField] private float _shardUpwardBias = 0.65f;
        [SerializeField] private float _shardHitDirectionInfluence = 1.1f;
        [SerializeField] private float _shardDirectionNoise = 0.18f;
        [SerializeField] private float _minimumShardAngularVelocity = 360f;
        [SerializeField] private float _maximumShardAngularVelocity = 1080f;
        [SerializeField] private float _shardGravityScale = 2.4f;

        [Header("Paper Flutter Settings")]
        [SerializeField] private float _minimumLetterEjectSideSpeed = 1.25f;
        [SerializeField] private float _maximumLetterEjectSideSpeed = 2.75f;
        [SerializeField] private float _minimumLetterEjectLift = 0.65f;
        [SerializeField] private float _maximumLetterEjectLift = 1.45f;
        [SerializeField] private float _letterGravityScale = 0.08f;
        [SerializeField] private float _letterLinearDamping = 1.75f;
        [SerializeField] private float _letterFlutterSideSpeed = 1.65f;
        [SerializeField] private float _letterFlutterSideAcceleration = 7f;
        [SerializeField] private float _letterDescentSpeed = 0.85f;
        [SerializeField] private float _letterMaximumSideSpeed = 3.25f;
        [SerializeField] private float _letterMaximumFallSpeed = -1.8f;
        [SerializeField] private float _letterLiftAtTurn = 0.55f;
        [SerializeField] private float _letterFlutterFrequency = 2.4f;
        [SerializeField] private float _letterTumbleFrequency = 3.25f;
        [SerializeField] private float _letterTumbleStrength = 180f;
        [SerializeField] private float _letterSpinDamping = 0.96f;
        [SerializeField] private float _letterScaleWobbleAmount = 0.055f;
        [SerializeField] private float _letterFlutterDuration = 7f;

        private readonly List<Vector3> _initialShardLocalPositionsList = new();
        private readonly List<Quaternion> _initialShardLocalRotationsList = new();
        private readonly List<RigidbodyType2D> _initialShardBodyTypesList = new();
        private readonly List<bool> _initialShardSimulatedStatesList = new();
        private readonly List<float> _initialShardGravityScalesList = new();

        private readonly List<Vector3> _initialLetterLocalPositionsList = new();
        private readonly List<Quaternion> _initialLetterLocalRotationsList = new();
        private readonly List<Vector3> _initialLetterLocalScalesList = new();
        private readonly List<RigidbodyType2D> _initialLetterBodyTypesList = new();
        private readonly List<bool> _initialLetterSimulatedStatesList = new();
        private readonly List<float> _initialLetterGravityScalesList = new();
        private readonly List<float> _initialLetterLinearDampingsList = new();
        private readonly List<float> _letterFlutterPhasesList = new();
        private readonly List<float> _letterFlutterDirectionsList = new();

        private bool _hasCachedShardState = false;
        private bool _hasCachedLetterState = false;
        private bool _hasBeenHit = false;
        private bool _lettersAreFlying = false;
        private float _letterFlightTime = 0f;

        private void Start()
        {
            CacheInitialLetterState();
        }


        private void CacheInitialLetterState()
        {
            if (_hasCachedLetterState &&
                _initialLetterLocalPositionsList.Count == _lettersList.Count &&
                _initialLetterLocalRotationsList.Count == _lettersList.Count)
            {
                return;
            }

            _initialLetterLocalPositionsList.Clear();
            _initialLetterLocalRotationsList.Clear();
            _initialLetterLocalScalesList.Clear();
            _initialLetterBodyTypesList.Clear();
            _initialLetterSimulatedStatesList.Clear();
            _initialLetterGravityScalesList.Clear();
            _initialLetterLinearDampingsList.Clear();
            _letterFlutterPhasesList.Clear();
            _letterFlutterDirectionsList.Clear();

            foreach (var letter in _lettersList)
            {
                if (letter == null)
                {
                    _initialLetterLocalPositionsList.Add(Vector3.zero);
                    _initialLetterLocalRotationsList.Add(Quaternion.identity);
                    _initialLetterLocalScalesList.Add(Vector3.one);
                    _initialLetterBodyTypesList.Add(RigidbodyType2D.Dynamic);
                    _initialLetterSimulatedStatesList.Add(true);
                    _initialLetterGravityScalesList.Add(1f);
                    _initialLetterLinearDampingsList.Add(0f);
                    _letterFlutterPhasesList.Add(0f);
                    _letterFlutterDirectionsList.Add(1f);
                    continue;
                }

                _initialLetterLocalPositionsList.Add(letter.transform.localPosition);
                _initialLetterLocalRotationsList.Add(letter.transform.localRotation);
                _initialLetterLocalScalesList.Add(letter.transform.localScale);
                _initialLetterBodyTypesList.Add(letter.bodyType);
                _initialLetterSimulatedStatesList.Add(letter.simulated);
                _initialLetterGravityScalesList.Add(letter.gravityScale);
                _initialLetterLinearDampingsList.Add(letter.linearDamping);
                _letterFlutterPhasesList.Add(Random.Range(0f, Mathf.PI * 2f));
                _letterFlutterDirectionsList.Add(Random.value < 0.5f ? -1f : 1f);
            }

            _hasCachedLetterState = true;
        }
    }
