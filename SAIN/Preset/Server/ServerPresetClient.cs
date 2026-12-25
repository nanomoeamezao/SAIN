using System.Collections.Generic;

namespace SAIN.Preset.Server;

public static class ServerPresetClient
{
    public static string GetGeneratedDefaults()
    {
        return RequestHandler.GetJson("/sain/presets/defaults");
    }

    public static List<string> ListCustom()
    {
        string json = RequestHandler.GetJson("/sain/presets/custom/list");
        return SptJson.Deserialize<List<string>>(json) ?? new List<string>();
    }

    public static string GetCustom(string name)
    {
        string body = SptJson.Serialize(new PresetNameBody { Name = name });
        string json = RequestHandler.PutJson("/sain/presets/custom/get", body);
        return json == "null" ? null : json;
    }

    public static void SaveCustom(string name, string presetJson)
    {
        string body = SptJson.Serialize(new PresetSaveBody { Name = name, PresetJson = presetJson });
        if (!Accepted(RequestHandler.PutJson("/sain/presets/custom/save", body)))
        {
            throw new System.InvalidOperationException("The server did not confirm the preset save.");
        }
    }

    public static bool DeleteCustom(string name)
    {
        string body = SptJson.Serialize(new PresetNameBody { Name = name });
        string json = RequestHandler.PutJson("/sain/presets/custom/delete", body);
        return Accepted(json);
    }

    private static bool Accepted(string json) =>
        !string.IsNullOrEmpty(json) && SptJson.Deserialize<Dictionary<string, bool>>(json)?.TryGetValue("ok", out bool ok) == true && ok;

    private sealed class PresetNameBody
    {
        public string Name;
    }

    private sealed class PresetSaveBody
    {
        public string Name;
        public string PresetJson;
    }
}
