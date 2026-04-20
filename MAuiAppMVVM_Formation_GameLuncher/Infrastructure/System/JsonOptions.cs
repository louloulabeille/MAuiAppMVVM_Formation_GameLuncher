using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace MAuiAppMVVM_Formation_GameLuncher.Infrastructure.System
{
    internal class JsonOptions
    {
        public static JsonSerializerOptions GetJsonOptions()
        {
            JsonSerializerOptions option = new()
            {
                PropertyNameCaseInsensitive = true,
            };

            return option;
        }

    }
}
