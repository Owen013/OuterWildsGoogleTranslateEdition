using OWML.ModHelper;

namespace GoogleTranslateEdition
{
    public class ModMain : ModBehaviour
    {
        public static ModMain Instance;

        private void Start()
        {
            var api = ModHelper.Interaction.TryGetModApi<ILocalizationAPI>("xen.LocalizationUtility");
            api.RegisterLanguage(this, "Google Translate Edition", "assets/Translation.xml");
        }
    }
}