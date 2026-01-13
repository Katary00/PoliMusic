<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV3.Song" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>PoliMusic - Canciones</title>
    <style>
        body { font-family: Arial, Helvetica, sans-serif; background:#0f1115; color:#e6e6e6; margin:0; padding:20px; }
        .header { display:flex; justify-content:space-between; align-items:center; margin-bottom:18px; }
        .brand { font-size:22px; font-weight:700; color:#1DB954; }
        .container { display:flex; gap:20px; flex-wrap:wrap; }
        .panel { background:#14161a; padding:12px; border-radius:8px; width:320px; }
        .songs { flex:1; min-width:320px; }
        .song-card { display:flex; gap:12px; align-items:center; padding:12px; background:#101214; border-radius:8px; margin-bottom:12px; }
        .song-meta { flex:1; }
        .song-meta h4 { margin:0 0 6px 0; color:#fff; }
        .song-meta p { margin:0; color:#a8adb3; font-size:13px; }
        .plays { color:#9aa0a6; font-size:13px; margin-top:6px; }
        .actions { display:flex; flex-direction:column; gap:6px; align-items:flex-end; }
        .btn { background:#1DB954; color:#fff; border:none; padding:6px 10px; border-radius:6px; cursor:pointer; }
        .btn.dl { background:#2d7ff9; }
        .btn.del { background:#d9534f; }
        audio { width:280px; }
        @media(max-width:800px){ .container{flex-direction:column} audio{width:100%} }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="header">
            <div class="brand">PoliMusic</div>
            <div>
                <asp:Label ID="lblWelcome" runat="server" Text="" />
                &nbsp;|&nbsp;
                <a href="Logout.aspx" style="color:#9aa0a6">Logout</a>
            </div>
        </div>

        <div class="container">
            <div class="panel">
                <h3>Subir canción</h3>
                <asp:Label ID="lblMessage" runat="server" ForeColor="Tomato"></asp:Label><br />
                <asp:TextBox ID="txtTitle" runat="server" Placeholder="Título"></asp:TextBox><br /><br />
                <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="3" Placeholder="Descripción (opcional)"></asp:TextBox><br />
                <asp:FileUpload ID="fupSong" runat="server" /><br /><br />
                <asp:Button ID="btnUpload" runat="server" Text="Subir" OnClick="btnUpload_Click" CssClass="btn" />
            </div>

            <div class="songs">
                <h3>Lista de canciones</h3>
                <asp:Repeater ID="rptSongs" runat="server" OnItemCommand="rptSongs_ItemCommand">
                    <ItemTemplate>
                        <div class="song-card">
                            <div class="song-meta">
                                <h4><%# Eval("SONG_NAME") %></h4>
                                <p><%# Eval("SONG_PATH") %></p>
                                <div class="plays">Reproducciones: <%# Eval("PLAYS") %></div>
                            </div>
                            <div class="actions">
                                <audio id="audio_<%# Eval("ID_SONG") %>" preload="none" controls>
                                    <source src='<%# ResolveUrl(Convert.ToString(Eval("SONG_PATH"))) %>' type="audio/mpeg" />
                                    Tu navegador no soporta audio.
                                </audio>
                                <asp:LinkButton ID="lnkPlay" runat="server" CommandName="Play" CommandArgument='<%# Eval("ID_SONG") %>' Text="Play" CssClass="btn" />
                                <asp:LinkButton ID="lnkDownload" runat="server" CommandName="Download" CommandArgument='<%# Eval("ID_SONG") %>' Text="Download" CssClass="btn dl" />
                                <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" CommandArgument='<%# Eval("ID_SONG") %>' Text="Delete" CssClass="btn del" OnClientClick="return confirm('¿Eliminar esta canción?');" />
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </form>
</body>
</html>
