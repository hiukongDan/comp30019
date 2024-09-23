// script for projectiles

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ExtremeExperiments;

public class MovingForward : MonoBehaviour
{
    public float speed = 0.5f;
    public Vector3 direction;
    public float destroyDistanceThreshold = 300;
    public GameObject[] hitEffects;
    public AnimationCurve speedCurve;

    public MushroomStatus SporeType = MushroomStatus.INITIAL;

    private Vector3 _startPosition;
    private float _duration;
    // Start is called before the first frame update
    void Start()
    {
        _startPosition = transform.position;
        _duration = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(direction * speedCurve.Evaluate(Mathf.Clamp(_duration, 0, speedCurve.keys[speedCurve.length-1].time))
            * speed * Time.deltaTime );
        _duration += Time.deltaTime;

        if (Vector3.Distance(_startPosition, transform.position) > destroyDistanceThreshold) {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player" || other.tag == "PlayerBodyPart") {
            return;
        }
        // instantiate hit effect
        Instantiate(hitEffects[(int)SporeType], transform.position, transform.rotation);

        Destroy(gameObject);
    }

}
