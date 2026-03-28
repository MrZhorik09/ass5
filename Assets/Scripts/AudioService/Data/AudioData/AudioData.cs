using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace OmniumLessons.AudioSystem
{
    [Serializable]
    public abstract class AudioData
    {
        [SerializeField] private AudioClip audioClip;


        public AudioClip AudioClip => audioClip;
    }
}