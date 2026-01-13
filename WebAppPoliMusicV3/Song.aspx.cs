using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web.UI;
using EntityLayer.PoliMusicV3;
using EntityLayer.PoliMusicV3.Util;

namespace WebAppPoliMusicV3
{
    public partial class Song : Page
    {
        private readonly string strConnString = ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var user = Session[Constants.USER] as EntityLayer.PoliMusicV3.User;
                lblWelcome.Text = user != null ? ("Welcome " + user.UserName) : "Welcome guest";
                LoadSongs();
            }
        }

        private void LoadSongs()
        {
            DataTable dt = new BusinesLayer.PoliMusicV3.Song(strConnString).Read();
            rptSongs.DataSource = dt;
            rptSongs.DataBind();
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            lblMessage.Text = string.Empty;
            var currentUser = Session[Constants.USER] as EntityLayer.PoliMusicV3.User;
            if (currentUser == null)
            {
                Response.Redirect("Login.aspx", true);
                return;
            }

            string title = txtTitle.Text.Trim();
            if (string.IsNullOrEmpty(title))
            {
                lblMessage.Text = "Título requerido.";
                return;
            }
            if (!fupSong.HasFile)
            {
                lblMessage.Text = "Selecciona un .mp3.";
                return;
            }

            var fm = new FileManagement();
            string songFolder = ConfigurationManager.AppSettings["songFolderPath"]; // recommend: "~/songFiles/"
            string safeBase = SanitizeFileName(title) + "_" + Guid.NewGuid().ToString("N");
            string ext = Path.GetExtension(fupSong.FileName);

            string saveResult = fm.SaveSongOnServer(fupSong, songFolder, safeBase);
            if (!string.IsNullOrEmpty(saveResult))
            {
                lblMessage.Text = saveResult;
                return;
            }

            string storedVirtual = PathCombineVirtual(songFolder, safeBase + ext);

            var song = new EntityLayer.PoliMusicV3.Song
            {
                Title = title,
                FilePath = storedVirtual,
                Plays = 0
            };

            int r = new BusinesLayer.PoliMusicV3.Song(strConnString).Save(song);
            if (r > 0)
            {
                lblMessage.Text = "Subida correcta.";
                txtTitle.Text = string.Empty;
                txtDescription.Text = string.Empty;
                LoadSongs();
            }
            else
            {
                lblMessage.Text = "Error guardando metadata.";
            }
        }

        protected void rptSongs_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "Delete")
            {
                int r = new BusinesLayer.PoliMusicV3.Song(strConnString).Delete(id);
                if (r > 0) { lblMessage.Text = "Eliminado."; LoadSongs(); }
                else lblMessage.Text = "Error al eliminar.";
            }
            else if (e.CommandName == "Download")
            {
                var dt = new BusinesLayer.PoliMusicV3.Song(strConnString).GetById(id);
                if (dt == null || dt.Rows.Count == 0) { lblMessage.Text = "No encontrado."; return; }
                string storedPath = dt.Rows[0]["SONG_PATH"].ToString();
                string physical = TryMapPath(storedPath);
                if (!File.Exists(physical)) { lblMessage.Text = "Fichero no encontrado."; return; }

                Response.Clear();
                Response.ContentType = "audio/mpeg";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(physical));
                Response.TransmitFile(physical);
                Response.End();
            }
            else if (e.CommandName == "Play")
            {
                new BusinesLayer.PoliMusicV3.Song(strConnString).IncrementPlays(id);
                LoadSongs();
                string script = string.Format("setTimeout(function(){{var a=document.getElementById('audio_{0}'); if(a) try{{ a.play(); }}catch(e){{}} }},150);", id);
                ClientScript.RegisterStartupScript(GetType(), "play_" + id, script, true);
            }
        }

        private string SanitizeFileName(string input)
        {
            if (string.IsNullOrEmpty(input)) return Guid.NewGuid().ToString("N");
            foreach (char c in Path.GetInvalidFileNameChars()) input = input.Replace(c.ToString(), "");
            return input;
        }

        private string TryMapPath(string storedPath)
        {
            try { return Server.MapPath(storedPath); }
            catch { return Server.MapPath("~/" + storedPath.TrimStart('.', '/').TrimStart('/')); }
        }

        private string PathCombineVirtual(string folder, string fileName)
        {
            if (string.IsNullOrWhiteSpace(folder)) folder = "~/songFiles/";
            string virt = folder.Trim();
            if (!virt.StartsWith("~"))
            {
                if (virt.StartsWith("/")) virt = "~" + virt;
                else virt = "~/" + virt.TrimStart('.', '/');
            }
            if (!virt.EndsWith("/")) virt += "/";
            return virt + fileName;
        }
    }
}