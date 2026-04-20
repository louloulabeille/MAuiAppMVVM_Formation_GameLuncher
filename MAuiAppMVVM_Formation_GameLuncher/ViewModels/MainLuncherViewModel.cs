using CommunityToolkit.Mvvm.Input;
using MAuiAppMVVM_Formation_GameLuncher.Infrastructure.DTO;
using MAuiAppMVVM_Formation_GameLuncher.Infrastructure.System;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.IO.Compression;

namespace MAuiAppMVVM_Formation_GameLuncher.ViewModels
{
    public partial class MainLuncherViewModel
    {

        #region method command

        [RelayCommand]
        public async Task StartGame()
        {
            try
            {
                if (await CanVersion("v0.0.1"))
                {
                    // pour lancer un programme externe
                    Process.Start(@"C:\Users\loulo\AppData\Local\Postman\Postman.exe");
                }
                else
                {
                    await DownsloadInstall();
                    //Process.Start(@"C:\Program Files\Proton\VPN\ProtonVPN.Launcher.exe");
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        #endregion


        #region private methods

        /// <summary>
        /// Compare 2 version ntre la version locale et la version distante
        /// et retourne true si les 2 versions sont identitques, sinon false
        /// </summary>
        /// <param name="versionLocal"></param>
        /// <returns></returns>
        private async Task<bool> CanVersion( string versionLocal )
        {
            try
            {
                HttpClient client = new()
                {
                    BaseAddress = new Uri("https://louloulabeille.alwaysdata.net/")
                };

                using var result = await client.GetAsync("version/version.json");
                result.EnsureSuccessStatusCode();

                if (result.IsSuccessStatusCode)
                {
                    var jsonResponse = await result.Content.ReadAsStringAsync();
                    VersionDTO? version = JsonSerializer.Deserialize<VersionDTO>(jsonResponse, JsonOptions.GetJsonOptions());
                    if (version is null) return false;
                    return version.Version.Equals(versionLocal);
                }
                else
                {
                    return false;
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        /// <summary>
        /// method qui télécharge le fichier et install les fichiers qui sont dedans
        /// normalement j'aurai tout mis dans une fichier de config mais j'ai la flemme aujourd'hui
        /// j'ai mon wadder avec des multi trou :) possible de voir cela avec IOptions<T> 
        /// </summary>
        /// <returns></returns>
        private async Task DownsloadInstall()
        {
            try
            {
                HttpClient client = new()
                {
                    BaseAddress = new Uri("https://louloulabeille.alwaysdata.net/"),
                };
                using var result = await client.GetAsync("version/Nouveau dossier.zip");
                result.EnsureSuccessStatusCode();

                if(result.IsSuccessStatusCode)
                {
                    var fileBytes = await result.Content.ReadAsByteArrayAsync();
                    var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Nouveau dossier.zip");
                    await File.WriteAllBytesAsync(filePath, fileBytes);
                    // Décompresser le fichier zip
                    var extractPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Nouveau dossier");
                    ZipFile.ExtractToDirectory(filePath, extractPath);
                    // Supprimer le fichier zip après l'extraction
                    File.Delete(filePath);
                }

            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        #endregion
    }
}
