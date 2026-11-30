using NEXTEP.Common.Enumerations;
using System;

namespace NEXTEP.Gateway.Helpers
{
    public static class ViewportResolutionTranslator
    {
        /// <summary>
        /// Translate a ViewportResolution enumeration into its width and height values.
        /// </summary>
        /// <param name="resolution">ViewportResolution to be translated</param>
        /// <returns>Tuple where width value is first, height value is second.</returns>
        public static Tuple<short, short> Translate(ViewportResolution resolution)
        {
            Tuple<short, short> translatedViewportResolution;
            switch(resolution)
            {
                case ViewportResolution.Res1024x1820:
                    translatedViewportResolution = new Tuple<short, short>(1024, 1820);
                    break;

                case ViewportResolution.Res1024x768:
                    translatedViewportResolution = new Tuple<short, short>(1024, 768);
                    break;

                case ViewportResolution.Res1080x1920:
                    translatedViewportResolution = new Tuple<short, short>(1080, 1920);
                    break;

                case ViewportResolution.Res1280x720:
                    translatedViewportResolution = new Tuple<short, short>(1280, 720);
                    break;

                case ViewportResolution.Res1280x768:
                    translatedViewportResolution = new Tuple<short, short>(1280, 768);
                    break;

                case ViewportResolution.Res1280x800:
                    translatedViewportResolution = new Tuple<short, short>(1280, 800);
                    break;

                case ViewportResolution.Res1366x768:
                    translatedViewportResolution = new Tuple<short, short>(1366, 768);
                    break;

                case ViewportResolution.Res1680x1050:
                    translatedViewportResolution = new Tuple<short, short>(1680, 1050);
                    break;

                case ViewportResolution.Res1920x1080:
                    translatedViewportResolution = new Tuple<short, short>(1920, 1080);
                    break;

                case ViewportResolution.Res720x1280:
                    translatedViewportResolution = new Tuple<short, short>(720, 1280);
                    break;

                case ViewportResolution.Res768x1280:
                    translatedViewportResolution = new Tuple<short, short>(768, 1280);
                    break;

                case ViewportResolution.Res800x600:
                    translatedViewportResolution = new Tuple<short, short>(800, 600);
                    break;

                default:
                    //we should not reach here, unless a new ViewportResolution was added.
                    return null;
            }
            return translatedViewportResolution;
        }
    }
}