using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class ParticlesTriggerHandler : MonoBehaviour
{
    public ParticleSystem Particles;

    // Can it work?
    private void OnParticleTrigger()
    {
        Debug.Log("TRIGGER");
        var insideParticles = new List<Particle>();
        Particles.GetTriggerParticles(ParticleSystemTriggerEventType.Inside, insideParticles);
        Debug.Log(insideParticles.Count);
        for (int i = 0; i < insideParticles.Count; i++)
        {
            var particle = insideParticles[i];
            var color = particle.GetCurrentColor(Particles);
            color.a = 0;
            particle.startColor = color;
            particle.startSize = 0f;
        }
        Particles.SetTriggerParticles(ParticleSystemTriggerEventType.Inside, insideParticles);

        var exitParticles = new List<Particle>();
        Particles.GetTriggerParticles(ParticleSystemTriggerEventType.Exit, exitParticles);
        for (int i = 0; i < exitParticles.Count; i++)
        {
            var particle = exitParticles[i];
            var color = particle.GetCurrentColor(Particles);
            color.a = 255;
            particle.color = color;
        }
        //Particles.SetTriggerParticles(ParticleSystemTriggerEventType.Exit, exitParticles);

    }
}
