using UnityEngine;

namespace Jackstone
{
    public static class DustPuff
    {
        private static ParticleSystem system;
        private static bool failed;

        public static void Burst(Vector3 position)
        {
            if (failed)
            {
                return;
            }

            if (system == null)
            {
                system = Create();
            }

            if (system == null)
            {
                return;
            }

            system.transform.position = position;
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            system.Play();
        }

        private static ParticleSystem Create()
        {
            Shader shader = Shader.Find("Sprites/Default");

            if (shader == null)
            {
                shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            }

            if (shader == null)
            {
                failed = true;
                Debug.LogWarning("[Jacks] No particle shader available; the dust puff is skipped");
                return null;
            }

            GameObject go = new GameObject("DustPuff");
            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = ps.main;
            main.loop = false;
            main.duration = 0.3f;
            main.startLifetime = 0.35f;
            main.startSpeed = 0.9f;
            main.startSize = 0.14f;
            main.startColor = new Color(0.88f, 0.8f, 0.66f, 0.55f);
            main.maxParticles = 10;
            main.gravityModifier = 0.4f;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)8) });

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 45f;
            shape.radius = 0.08f;

            ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = new Material(shader);
            renderer.renderMode = ParticleSystemRenderMode.Billboard;

            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            return ps;
        }
    }
}
