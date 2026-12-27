using System;
using UnityEngine;

[Serializable]
public class BaldiSettings
{
	[Header("Baldi Settings")]
	[Tooltip("How fast Baldi always walks (Default: 35)")]
	public float baldiSpeed = 35f;

	[Tooltip("How long Baldi waits until chasing")]
	public float baldiWaitTime = 5f;

	[Tooltip("The sound that Baldi makes when he chases you")]
	public AudioClip baldiSound;

	[Tooltip("The sound that plays when Baldi kills you")]
	public AudioClip baldiKillSound;

	[Tooltip("You know the Tutor Baldi, the one that appears at the start? He disappears when you get the Spoop notebook")]
	public GameObject tutorBaldiObject;

	[Tooltip("The Baldi that appears after you collect the Spoop notebook")]
	public GameObject baldiObject;
}
