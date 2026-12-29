using UnityEngine;

namespace TD.Presentation.Cinematic
{
    /// <summary>
    /// Makes one film frame out of many pictures: the camera and the world move between them, so the blur is real.
    /// Every picture is taken from another point of the lens, which gives the soft background.
    /// </summary>
    public sealed class CineFilm
    {
        static readonly int weightId = Shader.PropertyToID("_Weight");
        public readonly int width, height;
        readonly RenderTexture picture, sum, result;
        readonly Material add;
        readonly Texture2D page;
        int taken, planned;

        public CineFilm(int width, int height)
        {
            this.width = width;
            this.height = height;
            picture = new RenderTexture(width, height, 32, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear);
            sum = new RenderTexture(width, height, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
            result = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            page = new Texture2D(width, height, TextureFormat.RGBA32, false);
            add = new Material(Shader.Find("Hidden/TD/CineFilm"));
        }

        public void Open(int pictures)
        {
            planned = pictures;
            taken = 0;
            Graphics.SetRenderTarget(sum);
            GL.Clear(false, true, Color.clear);
        }

        /// <summary>Takes pictures of the world as it stands now.</summary>
        public void Expose(Camera camera, float focus, float aperture, int count)
        {
            Transform eye = camera.transform;
            Vector3 home = eye.position;
            camera.targetTexture = picture;
            for (int i = 0; i < count; i++, taken++)
            {
                camera.ResetProjectionMatrix();
                Matrix4x4 m = camera.projectionMatrix;
                // A golden spiral fills the lens evenly in any number of steps.
                float r = Mathf.Sqrt((taken + 0.5f) / planned) * aperture, a = taken * 2.39996f, dx = Mathf.Cos(a) * r, dy = Mathf.Sin(a) * r;
                m[0, 2] += (Halton(taken + 1, 2) - 0.5f) * 2 / width - m[0, 0] * dx / focus;
                m[1, 2] += (Halton(taken + 1, 3) - 0.5f) * 2 / height - m[1, 1] * dy / focus;
                eye.position = home + eye.right * dx + eye.up * dy;
                camera.projectionMatrix = m;
                camera.Render();
                add.SetFloat(weightId, 1f / planned);
                Graphics.Blit(picture, sum, add, 0);
            }
            eye.position = home;
            camera.ResetProjectionMatrix();
            camera.targetTexture = null;
        }

        /// <summary>The finished frame, rows go from the bottom.</summary>
        public Texture2D Close()
        {
            add.SetFloat(weightId, 1);
            Graphics.Blit(sum, result, add, 1);
            RenderTexture.active = result;
            page.ReadPixels(new Rect(0, 0, width, height), 0, 0, false);
            RenderTexture.active = null;
            return page;
        }

        public void Dispose()
        {
            Object.Destroy(picture);
            Object.Destroy(sum);
            Object.Destroy(result);
            Object.Destroy(page);
            Object.Destroy(add);
        }

        static float Halton(int i, int b)
        {
            float f = 1, r = 0;
            for (; i > 0; i /= b) { f /= b; r += f * (i % b); }
            return r;
        }
    }
}
