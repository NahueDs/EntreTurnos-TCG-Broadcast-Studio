using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Reflection;
[assembly: AssemblyTitle("Entre Turnos TCG Broadcast Studio")]
[assembly: AssemblyDescription("Control local de partidas y overlays para producción")]
[assembly: AssemblyCompany("Entre Turnos")]
[assembly: AssemblyProduct("Entre Turnos TCG Broadcast Studio")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
internal sealed class StudioBackend : IDisposable {
 public readonly string Folder; public readonly int Port; public readonly bool Lan;
 public Process Child; public string Token; public Action<string> Output;
 public string Url { get { return "http://127.0.0.1:" + Port; } }
 public StudioBackend(string folder,int port,bool lan){Folder=folder;Port=port;Lan=lan;byte[] b=new byte[32];using(var rng=RandomNumberGenerator.Create()){rng.GetBytes(b);}Token=BitConverter.ToString(b).Replace("-","");}
 public string Get(string route){var r=(HttpWebRequest)WebRequest.Create(Url+route);r.Timeout=1200;r.Proxy=null;using(var response=r.GetResponse())using(var reader=new StreamReader(response.GetResponseStream()))return reader.ReadToEnd();}
 public bool Healthy(){try{return Get("/api/health").Contains("\"version\":\"1.0.0\"");}catch{return false;}}
 public void Start(){
  try{Get("/api/health");throw new InvalidOperationException("El puerto "+Port+" ya está en uso. Cerrá la versión anterior antes de abrir esta.");}catch(WebException e){if(e.Status!=WebExceptionStatus.ConnectFailure&&e.Status!=WebExceptionStatus.Timeout)throw;}
  string node=Path.Combine(Folder,"runtime","node.exe"),server=Path.Combine(Folder,"studio","server.js");if(!File.Exists(node)||!File.Exists(server))throw new FileNotFoundException("Faltan archivos. Extraé la carpeta completa del programa antes de ejecutarlo.");
  var info=new ProcessStartInfo(node,"--use-system-ca \""+server+"\""+(Lan?" --lan":""));info.WorkingDirectory=Folder;info.UseShellExecute=false;info.CreateNoWindow=true;info.WindowStyle=ProcessWindowStyle.Hidden;info.RedirectStandardOutput=true;info.RedirectStandardError=true;info.EnvironmentVariables["ET_PORT"]=Port.ToString();info.EnvironmentVariables["ET_DESKTOP_TOKEN"]=Token;
  Child=new Process();Child.StartInfo=info;Child.OutputDataReceived+=Received;Child.ErrorDataReceived+=Received;Child.Start();Child.BeginOutputReadLine();Child.BeginErrorReadLine();
 }
 private void Received(object sender,DataReceivedEventArgs e){if(e.Data!=null&&!e.Data.StartsWith("Clave del operador:")&&Output!=null)Output(e.Data);}
 public bool Stop(){if(Child==null||Child.HasExited)return true;try{var r=(HttpWebRequest)WebRequest.Create(Url+"/api/desktop/shutdown");r.Method="POST";r.ContentLength=0;r.Timeout=3000;r.Proxy=null;r.Headers["X-Desktop-Token"]=Token;using(var response=r.GetResponse()){} }catch(WebException){return Child.HasExited;}return Child.WaitForExit(8000);}
 public void Dispose(){if(Child!=null){try{if(!Child.HasExited)Stop();}catch(InvalidOperationException){}Child.Dispose();}}
 public static void Open(string url){Process.Start(new ProcessStartInfo(url){UseShellExecute=true});}
}
internal sealed class StudioWindow : Form {
 private readonly StudioBackend backend;private Label status;private TextBox key,log;private Button panel,overlay;private System.Windows.Forms.Timer timer;private bool ready,working,closing;
 public StudioWindow(StudioBackend backend){this.backend=backend;Text="Entre Turnos · Broadcast Studio 1.0";ClientSize=new Size(660,545);StartPosition=FormStartPosition.CenterScreen;MinimumSize=new Size(660,545);BackColor=Color.FromArgb(12,19,30);ForeColor=Color.FromArgb(232,239,248);Font=new Font("Segoe UI",10);MaximizeBox=false;Icon=SystemIcons.Application;
  var brand=new Label(){Text="ENTRE TURNOS",Font=new Font("Segoe UI",24,FontStyle.Bold),ForeColor=Color.FromArgb(239,78,93),Location=new Point(28,22),AutoSize=true};Controls.Add(brand);
  Controls.Add(new Label(){Text="TCG BROADCAST STUDIO  /  1.0.0",Font=new Font("Segoe UI",9),ForeColor=Color.FromArgb(140,166,199),Location=new Point(31,71),AutoSize=true});
  status=new Label(){Text="Iniciando el estudio…",Location=new Point(30,111),Size=new Size(600,40),ForeColor=Color.FromArgb(230,200,119)};Controls.Add(status);
  panel=Button("Abrir panel del operador",30,160,285);panel.BackColor=Color.FromArgb(188,228,132);panel.ForeColor=Color.FromArgb(20,32,15);panel.Click+=(s,e)=>StudioBackend.Open(backend.Url+"/control");
  overlay=Button("Abrir overlay",330,160,285);overlay.Click+=(s,e)=>StudioBackend.Open(backend.Url+"/overlay");panel.Enabled=overlay.Enabled=false;
  Controls.Add(new Label(){Text="Clave del operador",Location=new Point(30,220),AutoSize=true});key=new TextBox(){Location=new Point(30,248),Size=new Size(380,32),ReadOnly=true,UseSystemPasswordChar=true,BackColor=Color.FromArgb(23,35,53),ForeColor=Color.White,BorderStyle=BorderStyle.FixedSingle};Controls.Add(key);
  var show=new CheckBox(){Text="Mostrar",Location=new Point(430,248),AutoSize=true};show.CheckedChanged+=(s,e)=>key.UseSystemPasswordChar=!show.Checked;Controls.Add(show);var copy=Button("Copiar",525,242,90);copy.Click+=(s,e)=>{if(key.Text.Length>0)Clipboard.SetText(key.Text);};
  var source=new Label(){Text="Fuente Streamlabs / OBS: "+backend.Url+"/overlay\nAncho: 1920   ·   Alto: 1080   ·   Fondo transparente",Location=new Point(30,300),Size=new Size(590,52),ForeColor=Color.FromArgb(153,187,225)};Controls.Add(source);
  log=new TextBox(){Location=new Point(30,362),Size=new Size(585,100),Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,BackColor=Color.FromArgb(16,26,41),ForeColor=Color.FromArgb(163,183,211),BorderStyle=BorderStyle.FixedSingle,Font=new Font("Consolas",8)};Controls.Add(log);
  var finish=Button("Cerrar estudio y guardar",30,480,285);finish.Click+=(s,e)=>Close();var manual=Button("Manual del operador",330,480,285);manual.Click+=(s,e)=>StudioBackend.Open(Path.Combine(backend.Folder,"MANUAL_OPERADOR.md"));
  backend.Output=line=>{if(IsDisposed||!IsHandleCreated)return;try{BeginInvoke((Action)(()=>{log.AppendText(line+Environment.NewLine);if(log.TextLength>7000)log.Text=log.Text.Substring(log.TextLength-5000);}));}catch(InvalidOperationException){}};
  Shown+=(s,e)=>{try{backend.Start();timer=new System.Windows.Forms.Timer();timer.Interval=600;timer.Tick+=Poll;timer.Start();}catch(Exception ex){status.Text="No se pudo iniciar: "+ex.Message;status.ForeColor=Color.Salmon;}};
  FormClosing+=HandleClosing;FormClosed+=(s,e)=>{if(timer!=null)timer.Dispose();backend.Dispose();};
 }
 private Button Button(string text,int x,int y,int width){var b=new Button(){Text=text,Location=new Point(x,y),Size=new Size(width,40),BackColor=Color.FromArgb(38,58,86),ForeColor=Color.White,FlatStyle=FlatStyle.Flat};b.FlatAppearance.BorderColor=Color.FromArgb(63,87,118);Controls.Add(b);return b;}
 private void Poll(object sender,EventArgs e){if(working||closing)return;working=true;ThreadPool.QueueUserWorkItem(o=>{bool ok=backend.Healthy();if(IsDisposed)return;try{BeginInvoke((Action)(()=>{working=false;if(ok){if(!ready){ready=true;key.Text=File.ReadAllText(Path.Combine(backend.Folder,"studio-data","CLAVE_OPERADOR.txt")).Trim();panel.Enabled=overlay.Enabled=true;}status.Text=backend.Lan?"Estudio listo · Acceso por red local habilitado":"Estudio listo · Modo local · Datos guardados automáticamente";status.ForeColor=Color.FromArgb(111,216,178);}else if(ready){status.Text="Servidor sin conexión. Revisá el registro antes de continuar.";status.ForeColor=Color.Salmon;panel.Enabled=overlay.Enabled=false;}else if(backend.Child!=null&&backend.Child.HasExited){timer.Stop();status.Text="El servidor no pudo iniciar. Revisá el registro.";status.ForeColor=Color.Salmon;}}));}catch(InvalidOperationException){}});}
 private void HandleClosing(object sender,FormClosingEventArgs e){if(closing)return;closing=true;if(timer!=null)timer.Stop();status.Text="Guardando y cerrando…";Refresh();if(!backend.Stop()){e.Cancel=true;closing=false;status.Text="El cierre continúa pendiente. Esperá y volvé a cerrar; no se forzó el proceso.";if(timer!=null)timer.Start();}}
}
internal static class Program {
 [STAThread]private static int Main(string[] args){bool test=Array.IndexOf(args,"--self-test")>=0,lan=Array.IndexOf(args,"--lan")>=0;string folder=AppDomain.CurrentDomain.BaseDirectory;int port=3891;if(test){var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();port=((IPEndPoint)listener.LocalEndpoint).Port;listener.Stop();}
  if(test){using(var backend=new StudioBackend(folder,port,false)){try{backend.Start();var stop=Stopwatch.StartNew();while(!backend.Healthy()&&stop.ElapsedMilliseconds<15000)Thread.Sleep(150);if(!backend.Healthy())return 2;if(!backend.Get("/api/public/state").Contains("players"))return 3;return backend.Stop()?0:4;}catch{return 5;}}}
  bool first;using(var mutex=new Mutex(true,"Local\\EntreTurnosBroadcastStudio",out first)){if(!first){MessageBox.Show("Entre Turnos ya está abierto. Usá la ventana existente.","Entre Turnos",MessageBoxButtons.OK,MessageBoxIcon.Information);return 0;}Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new StudioWindow(new StudioBackend(folder,port,lan)));mutex.ReleaseMutex();}return 0;
 }
}
