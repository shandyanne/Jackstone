using UnityEngine;

namespace Jackstone
{
    [CreateAssetMenu(menuName = "Jackstone/Ball Data", fileName = "Ball")]
    public class BallData : ScriptableObject
    {
        public string displayName = "Medium";
        public float mass = 0.2f;
        public float bounciness = 0.55f;
        public float pushStrength = 1f;
        public float flickSpeed = 7.5f;

        public void Validate()
        {
            mass = Mathf.Clamp(mass, 0.05f, 1.5f);
            bounciness = Mathf.Clamp01(bounciness);
            pushStrength = Mathf.Clamp(pushStrength, 0.3f, 2.5f);
            flickSpeed = Mathf.Clamp(flickSpeed, 3f, 16f);
        }

        private void OnValidate()
        {
            Validate();
        }
    }
}
