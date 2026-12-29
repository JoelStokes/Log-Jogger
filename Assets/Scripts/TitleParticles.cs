using UnityEngine;
using System.Collections;

// Handle silver & gold particle effects for title screen & conveyor belt shop mole
public class TitleParticles : MonoBehaviour
{
    public Material silverMaterial;
    public Material goldMaterial;

    private ParticleSystemRenderer particleRenderer;
    private ParticleSystem.EmissionModule emissionModule;
    private SaveManager saveManager;

    void Start()
    {
        particleRenderer = GetComponent<ParticleSystem>().GetComponent<ParticleSystemRenderer>();
        emissionModule = GetComponent<ParticleSystem>().emission;
        saveManager = GameObject.Find("SaveManager").GetComponent<SaveManager>();

        StartCoroutine(CheckSkinRoutine());
    }

    private IEnumerator CheckSkinRoutine()
    {
        var wait = new WaitForSeconds(0.5f); // Only call twice per second, was too wasteful in Update

        while (true)
        {
            UpdateSkinParticles();
            yield return wait;
        }
    }

    private void UpdateSkinParticles()
    {
        int skin = saveManager.state.currentSkin;

        if (skin == 10) // Silver
        {
            particleRenderer.material = silverMaterial;
            emissionModule.enabled = true;
        }
        else if (skin == 11) // Gold
        {
            particleRenderer.material = goldMaterial;
            emissionModule.enabled = true;
        }
        else
        {
            emissionModule.enabled = false;
        }
    }
}
