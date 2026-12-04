using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class SoundMgr : G_Singleton<SoundMgr>
{
    public AudioMixer masterMixer;
    public Slider audioSlider;
    public AudioSource mainAudioSource; 
    public AudioClip Main_Sound; 
    public AudioClip Gita_Sound;
    public AudioClip Piano_Sound;

    private float savedValue = 0f;

    protected override void Init()
    {
        base.Init();

        BindVolumeSlider(audioSlider);

        //Main_AudioSource 컴포넌트 설정
        if (mainAudioSource == null)
        {
            mainAudioSource = gameObject.AddComponent<AudioSource>();
            mainAudioSource.outputAudioMixerGroup = masterMixer.FindMatchingGroups("BGM")[0]; // BGM 그룹 선택
            mainAudioSource.playOnAwake = false;
            mainAudioSource.loop = true;
            mainAudioSource.clip = Main_Sound;
        }
    }

    void Start()
    {
        ApplyVolume();
    }

    void Update()
    {
        if (audioSlider != null)
            return;

        GameObject sliderObject = GameObject.Find("VolumeSlider");
        if (sliderObject != null)
            BindVolumeSlider(sliderObject.GetComponent<Slider>());
    }

    private void BindVolumeSlider(Slider slider)
    {
        if (slider == null)
            return;

        audioSlider = slider;
        savedValue = PlayerPrefs.GetFloat("AudioSliderValue", slider.value);
        slider.SetValueWithoutNotify(savedValue);
        slider.onValueChanged.AddListener(SliderChanged);
    }

    private void ApplyVolume()
    {
        if (masterMixer != null)
            masterMixer.SetFloat("BGM", savedValue);
    }

    private void SliderChanged(float value)
    {
        savedValue = value;
        ApplyVolume();
        PlayerPrefs.SetFloat("AudioSliderValue", value);
        PlayerPrefs.Save();
    }

    public void PlayPainoSound()
    {
        mainAudioSource.Pause();
        mainAudioSource.clip = Piano_Sound;
        mainAudioSource.Play();
    }

    public void PlayGitaSound()
    {
        mainAudioSource.Pause(); // Main_Sound 일시정지
        mainAudioSource.clip = Gita_Sound;
        mainAudioSource.Play();
    }



    public void PlayMainSound()
    {
        mainAudioSource.Pause(); // Gita_Sound 일시정지
        mainAudioSource.clip = Main_Sound;
        mainAudioSource.Play();
    }

}