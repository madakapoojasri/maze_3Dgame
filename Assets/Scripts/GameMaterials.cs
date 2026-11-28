using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// All colours used in the game. The editor tool saves them as real material
/// files in Assets/Resources so they also work in phone builds.
/// </summary>
public static class GameMaterials
{
    public struct Def
    {
        public string name;
        public Color32 color;
        public Def(string name, Color32 color) { this.name = name; this.color = color; }
    }

    public static readonly Def[] All = new Def[]
    {
        new Def("Ground", new Color32(76, 209, 76, 255)),    // green floor
        new Def("Wall",   new Color32(107, 122, 143, 255)),  // grey-blue walls
        new Def("Player", new Color32(45, 91, 255, 255)),    // blue ball
        new Def("Flag",   new Color32(230, 40, 40, 255)),    // red flag
        new Def("Pole",   new Color32(235, 235, 235, 255)),  // white pole
        new Def("Pad",    new Color32(245, 205, 70, 255)),   // yellow start/goal pads
        new Def("Enemy",  new Color32(255, 120, 30, 255)),   // orange enemy cubes
    };

    static Dictionary<string, Material> cache = new Dictionary<string, Material>();

    public static string ResourceName(string name) { return "Mat_" + name; }

    public static Material Get(string name)
    {
        Material m;
        if (cache.TryGetValue(name, out m) && m != null) return m;

        m = Resources.Load<Material>(ResourceName(name));
        if (m == null)
        {
            Color32 c = new Color32(255, 0, 255, 255);
            for (int i = 0; i < All.Length; i++)
                if (All[i].name == name) c = All[i].color;
            m = CreateMaterial(c);
        }
        cache[name] = m;
        return m;
    }

    public static Material CreateMaterial(Color color)
    {
        Material m = new Material(Shader.Find("Standard"));
        m.color = color;
        m.SetFloat("_Glossiness", 0.1f);
        return m;
    }
}
