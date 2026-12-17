#if UNITY_EDITOR
using System;
using System.IO;
using UnityEngine;

// Captura del mesclador de Unity, només Editor. No canvia volum/mute del sistema.
public sealed class GravacioSo6H : MonoBehaviour
{
    public string Ruta;
    const int Segons=35;float[] dades;int usats,canals=2,hz;volatile bool recollint=true;bool guardat;
    void Awake(){hz=AudioSettings.outputSampleRate;dades=new float[hz*2*Segons];}
    void OnAudioFilterRead(float[] bloc,int channels)
    {
        if(!recollint)return;canals=channels;int n=Math.Min(bloc.Length,dades.Length-usats);
        if(n>0){Array.Copy(bloc,0,dades,usats,n);usats+=n;}
    }
    void OnDestroy(){if(!guardat&&usats>0&&!string.IsNullOrEmpty(Ruta))Guardar(Ruta);}
    public void Guardar(string path)
    {
        if(guardat)return;guardat=true;recollint=false;enabled=false;int n=usats;Directory.CreateDirectory(Path.GetDirectoryName(path));
        using(var f=new BinaryWriter(File.Create(path)))
        {
            f.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));f.Write(36+n*2);f.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));f.Write(16);f.Write((short)1);f.Write((short)canals);f.Write(hz);f.Write(hz*canals*2);f.Write((short)(canals*2));f.Write((short)16);f.Write(System.Text.Encoding.ASCII.GetBytes("data"));f.Write(n*2);
            for(int i=0;i<n;i++)f.Write((short)(Math.Clamp(dades[i],-1,1)*32767));
        }
        Debug.Log("6H captura mesclador: "+n+" mostres, "+hz+" Hz, "+canals+" canals");
    }
}

#endif
