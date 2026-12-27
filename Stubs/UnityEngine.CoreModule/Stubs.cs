using System;
using System.Collections;

namespace UnityEngine
{
    public enum KeyCode
    {
        None = 0,
        Insert = 277
    }

    public enum SpriteMeshType
    {
        FullRect = 0
    }

    public enum TextureFormat
    {
        RGBA32 = 4
    }

    public enum FilterMode
    {
        Bilinear = 1
    }

    [Flags]
    public enum HideFlags
    {
        None = 0,
        HideAndDontSave = 61
    }

    public struct Color
    {
        public float r;
        public float g;
        public float b;
        public float a;

        public Color(float r, float g, float b, float a)
        {
            this.r = r;
            this.g = g;
            this.b = b;
            this.a = a;
        }

        public static Color white => new Color(1f, 1f, 1f, 1f);
    }

    public struct Vector2
    {
        public float x;
        public float y;

        public Vector2(float x, float y)
        {
            this.x = x;
            this.y = y;
        }

        public static Vector2 zero => new Vector2(0f, 0f);
        public static Vector2 one => new Vector2(1f, 1f);
    }

    public struct Vector3
    {
        public float x;
        public float y;
        public float z;

        public Vector3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public static Vector3 one => new Vector3(1f, 1f, 1f);
    }

    public struct Vector4
    {
        public float x;
        public float y;
        public float z;
        public float w;

        public Vector4(float x, float y, float z, float w)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }
    }

    public struct Rect
    {
        public float x { get; set; }
        public float y { get; set; }
        public float width { get; set; }
        public float height { get; set; }

        public Rect(float x, float y, float width, float height)
        {
            this.x = x;
            this.y = y;
            this.width = width;
            this.height = height;
        }
    }

    public static class Mathf
    {
        public static float Clamp(float value, float min, float max) => 0f;
        public static int Clamp(int value, int min, int max) => 0;
        public static float Clamp01(float value) => 0f;
        public static float Round(float f) => 0f;
        public static int RoundToInt(float f) => 0;
        public static float Abs(float f) => 0f;
        public static float Min(float a, float b) => 0f;
        public static float Max(float a, float b) => 0f;
        public static float Pow(float f, float p) => 0f;
        public static float Sqrt(float f) => 0f;
        public static float Lerp(float a, float b, float t) => 0f;
    }

    public static class Time
    {
        public static float unscaledDeltaTime => 0f;
    }

    public static class Screen
    {
        public static int width => 0;
        public static int height => 0;
    }

    public static class Application
    {
        public static bool isFocused => false;
        public static void OpenURL(string url) { }
    }

    public static class Random
    {
        public static float Range(float minInclusive, float maxInclusive) => 0f;
        public static int Range(int minInclusive, int maxExclusive) => 0;
    }

    public class Object
    {
        public HideFlags hideFlags { get; set; }
        public static void DontDestroyOnLoad(Object target) { }
        public static void Destroy(Object obj) { }
        public static bool operator ==(Object x, Object y) => ReferenceEquals(x, y);
        public static bool operator !=(Object x, Object y) => !ReferenceEquals(x, y);
        public override bool Equals(object other) => ReferenceEquals(this, other);
        public override int GetHashCode() => base.GetHashCode();
    }

    public class Component : Object
    {
        public Transform transform => null;
        public GameObject gameObject => null;
        public T GetComponent<T>() => default;
    }

    public class Behaviour : Component
    {
        public bool enabled { get; set; }
    }

    public class MonoBehaviour : Behaviour
    {
        public Coroutine StartCoroutine(IEnumerator routine) => null;
    }

    public sealed class GameObject : Object
    {
        public Transform transform => null;
        public GameObject() { }
        public GameObject(string name) { }
        public GameObject(string name, params Type[] components) { }
        public T GetComponent<T>() => default;
        public T AddComponent<T>() where T : Component => default;
        public void SetActive(bool value) { }
    }

    public class Transform : Component
    {
        public Transform parent { get; set; }
        public Vector3 localScale { get; set; }
        public void SetParent(Transform parent, bool worldPositionStays) { }
        public bool IsChildOf(Transform parent) => false;
    }

    public sealed class RectTransform : Transform
    {
        public Vector2 anchorMin { get; set; }
        public Vector2 anchorMax { get; set; }
        public Vector2 pivot { get; set; }
        public Vector2 sizeDelta { get; set; }
        public Vector2 anchoredPosition { get; set; }
        public Rect rect => default;
    }

    public sealed class Camera : Behaviour { }

    public class Texture : Object
    {
        public FilterMode filterMode { get; set; }
    }

    public sealed class Texture2D : Texture
    {
        public Texture2D(int width, int height, TextureFormat textureFormat, bool mipChain) { }
        public void SetPixel(int x, int y, Color color) { }
        public void Apply(bool updateMipmaps, bool makeNoLongerReadable) { }
    }

    public sealed class Sprite : Object
    {
        public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit) => null;
        public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border) => null;
    }

    public class YieldInstruction { }

    public sealed class WaitForSeconds : YieldInstruction
    {
        public WaitForSeconds(float seconds) { }
    }

    public sealed class Coroutine : YieldInstruction { }

    public class AsyncOperation : YieldInstruction
    {
        public bool isDone => false;
    }
}

namespace UnityEngine.Events
{
    public delegate void UnityAction();
    public delegate void UnityAction<T0>(T0 arg0);
    public delegate void UnityAction<T0, T1>(T0 arg0, T1 arg1);

    public abstract class UnityEventBase { }

    public class UnityEvent : UnityEventBase
    {
        public void AddListener(UnityAction call) { }
    }

    public class UnityEvent<T0> : UnityEventBase
    {
        public void AddListener(UnityAction<T0> call) { }
    }
}

namespace UnityEngine.SceneManagement
{
    public struct Scene { }

    public enum LoadSceneMode
    {
        Single = 0,
        Additive = 1
    }

    public static class SceneManager
    {
        public static event Events.UnityAction<Scene, LoadSceneMode> sceneLoaded
        {
            add { }
            remove { }
        }
    }
}
