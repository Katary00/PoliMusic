using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebAppPoliMusicV4.Models;

namespace WebAppPoliMusicV4
{
    public partial class Song : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Run async loading to avoid deadlocks
                RegisterAsyncTask(new PageAsyncTask(LoadAndBindAsync));
            }
        }

        private async Task LoadAndBindAsync()
        {
            string apiSongUrl = ConfigurationManager.AppSettings["ApiSongUrl"];
            List<SongModel> songs = null;

            if (!string.IsNullOrEmpty(apiSongUrl))
            {
                try
                {
                    songs = await GetSongsFromApi(apiSongUrl);
                }
                catch
                {
                    // log if needed, will fallback to SOAP
                }
            }

            if (songs != null && songs.Count > 0)
            {
                gridViewSong.DataSource = songs;
                gridViewSong.DataBind();

                DataTable dt = ConvertToDataTable(songs);
                gridViewSong1.DataSource = dt;
                gridViewSong1.DataBind();
                return;
            }

            // Fallback to SOAP (only if SOAP endpoint is reachable)
            string soapUrl = ConfigurationManager.AppSettings["SoapSongUrl"];
            bool soapAvailable = false;
            if (!string.IsNullOrEmpty(soapUrl))
            {
                try
                {
                    using (var http = new HttpClient { Timeout = TimeSpan.FromSeconds(3) })
                    {
                        // try a simple GET to the ASMX to check availability
                        var resp = await http.GetAsync(soapUrl);
                        soapAvailable = resp.IsSuccessStatusCode;
                    }
                }
                catch
                {
                    soapAvailable = false;
                }
            }

            if (soapAvailable)
            {
                try
                {
                    var client = new ServiceReferenceSong.WebServiceSongSoapClient();
                    var songsSoap = client.Read();
                    if (songsSoap != null && songsSoap.Length > 0)
                    {
                        gridViewSong.DataSource = songsSoap;
                        gridViewSong.DataBind();

                        // convert DataSet to gridViewSong1
                        var ds = client.ReadDataSet();
                        if (ds != null && ds.Tables.Count > 0)
                        {
                            gridViewSong1.DataSource = ds.Tables[0];
                            gridViewSong1.DataBind();
                        }
                        return;
                    }
                }
                catch
                {
                    // if SOAP call fails, we'll show a friendly message below
                }
            }

            // neither REST nor SOAP provided data — show friendly message
            ShowNoDataMessage();

            // clear grids
            gridViewSong.DataSource = null;
            gridViewSong.DataBind();
            gridViewSong1.DataSource = null;
            gridViewSong1.DataBind();
        }

        private void ShowNoDataMessage()
        {
            string message = "No se pudieron obtener las canciones. Comprueba que el servicio REST o SOAP esté en ejecución y que las URLs en la configuración sean correctas.";
            // Show a non-sensitive alert to the user
            Response.Write("<script>alert('" + HttpUtility.JavaScriptStringEncode(message) + "');</script>");
        }

        private async Task<List<SongModel>> GetSongsFromApi(string url)
        {
            using (HttpClient client = new HttpClient())
            {
                // set reasonable timeout
                client.Timeout = TimeSpan.FromSeconds(10);
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<SongModel>>(json);
            }
        }

        private DataTable ConvertToDataTable(List<SongModel> songs)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID_SONG", typeof(int));
            dt.Columns.Add("SONG_NAME", typeof(string));
            dt.Columns.Add("SONG_PATH", typeof(string));
            dt.Columns.Add("PLAYS", typeof(int));

            foreach (var s in songs)
            {
                DataRow r = dt.NewRow();
                r["ID_SONG"] = s.Id;
                r["SONG_NAME"] = s.Name ?? string.Empty;
                r["SONG_PATH"] = s.Path ?? string.Empty;
                r["PLAYS"] = s.Plays ?? 0;
                dt.Rows.Add(r);
            }
            return dt;
        }
    }
}