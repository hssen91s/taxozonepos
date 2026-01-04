using System.Net;
using System.Text;
using RestaurantPOS.Services;

namespace RestaurantPOS.Services;

public sealed class WebKdsServer : IDisposable
{
    private readonly HttpListener _listener = new();
    private CancellationTokenSource? _cts;
    public int Port { get; }

    public WebKdsServer(int port)
    {
        Port = port;
        _listener.Prefixes.Add($"http://+:{port}/");
    }

    public void Start()
    {
        if (_cts is not null) return;
        _cts = new CancellationTokenSource();
        _listener.Start();
        _ = Task.Run(() => Loop(_cts.Token));
    }

    public void Stop()
    {
        _cts?.Cancel();
        _cts = null;
        if (_listener.IsListening) _listener.Stop();
    }

    private async Task Loop(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            HttpListenerContext ctx;
            try { ctx = await _listener.GetContextAsync(); }
            catch { break; }

            _ = Task.Run(() => Handle(ctx), ct);
        }
    }

    private void WriteJson(HttpListenerResponse res, string json)
    {
        var buf = Encoding.UTF8.GetBytes(json);
        res.ContentType = "application/json; charset=utf-8";
        res.OutputStream.Write(buf, 0, buf.Length);
        res.OutputStream.Close();
    }

    private void WriteHtml(HttpListenerResponse res, string html)
    {
        var buf = Encoding.UTF8.GetBytes(html);
        res.ContentType = "text/html; charset=utf-8";
        res.OutputStream.Write(buf, 0, buf.Length);
        res.OutputStream.Close();
    }

    private void Handle(HttpListenerContext ctx)
    {
        try
        {
            var path = ctx.Request.Url!.AbsolutePath.TrimEnd('/');
            if (path == "") path = "/";

            if (path == "/")
            {
                WriteHtml(ctx.Response, WebKdsPage.Html(Port));
                return;
            }

            if (path == "/api/orders")
            {
                var orders = KitchenService.GetActiveKitchenOrders();
                var json = System.Text.Json.JsonSerializer.Serialize(orders);
                WriteJson(ctx.Response, json);
                return;
            }

            if (path.StartsWith("/api/order/") && path.EndsWith("/status"))
            {
                var parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
                // api, order, {id}, status
                if (parts.Length == 4 && long.TryParse(parts[2], out var id))
                {
                    var status = ctx.Request.QueryString["value"] ?? "";
                    KitchenService.SetKitchenStatus(id, status);
                    WriteJson(ctx.Response, "{\"ok\":true}");
                    return;
                }
            }

            ctx.Response.StatusCode = 404;
            WriteJson(ctx.Response, "{\"error\":\"not found\"}");
        }
        catch
        {
            try { ctx.Response.StatusCode = 500; } catch { }
        }
    }

    public void Dispose()
    {
        Stop();
        _listener.Close();
    }
}

internal static class WebKdsPage
{
    public static string Html(int port) => $@"
<!doctype html>
<html>
<head>
<meta charset=""utf-8"">
<meta name=""viewport"" content=""width=device-width, initial-scale=1"">
<title>Web KDS</title>
<style>
body {{ font-family: Arial, sans-serif; margin: 12px; }}
h2 {{ margin: 6px 0 14px; }}
.card {{ border: 1px solid #ddd; padding: 10px; border-radius: 10px; margin-bottom: 10px; }}
.row {{ display:flex; gap:8px; flex-wrap:wrap; }}
.btn {{ padding:8px 10px; border:1px solid #333; border-radius:8px; background:#fff; }}
.small {{ color:#666; font-size: 12px; }}
</style>
</head>
<body>
<h2>Web KDS (Port {port})</h2>
<div class=""small"">هذا يعمل على جهاز التابلت عبر المتصفح. يحدث تلقائيا كل 3 ثوان.</div>
<div id=""root""></div>

<script>
async function api(url) {{
  const r = await fetch(url);
  return await r.json();
}}
async function setStatus(id, st) {{
  await api(`/api/order/${{id}}/status?value=${{encodeURIComponent(st)}}`);
  await render();
}}
function card(o) {{
  const div = document.createElement('div');
  div.className = 'card';
  div.innerHTML = `
    <div><b>#${{o.Id}}</b> - ${{o.OrderType}} ${{o.TableNo ? (' | Table: '+o.TableNo) : ''}}</div>
    <div class="small">Status: ${{o.KitchenStatus}} | Created: ${{o.CreatedAt}}</div>
    <div class="row" style="margin-top:8px;">
      <button class="btn" onclick="setStatus(${{o.Id}},'IN_PROGRESS')">IN PROGRESS</button>
      <button class="btn" onclick="setStatus(${{o.Id}},'READY')">READY</button>
      <button class="btn" onclick="setStatus(${{o.Id}},'SERVED')">SERVED</button>
    </div>`;
  return div;
}}
async function render() {{
  const root = document.getElementById('root');
  root.innerHTML = '';
  const orders = await api('/api/orders');
  if (!orders.length) {{
    root.innerHTML = '<div class="small">No active orders</div>';
    return;
  }}
  orders.forEach(o => root.appendChild(card(o)));
}}
render();
setInterval(render, 3000);
</script>
</body>
</html>";
}
