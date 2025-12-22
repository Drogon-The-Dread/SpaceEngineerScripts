

string Ver = "0.9.68";

static bool WholeAirspaceLocking = false;
static long DbgIgc = 0;
static bool IsLargeGrid;
static double Dt = 1 / 60f;
static float MAX_SP = 104.38f;
const float G = 9.81f;
const string DockHostTag = "docka-min3r";
const string ForwardGyroTag = "forward-gyro";
bool ClearDocksOnReload = false;

static float StoppingPowerQuotient = 0.5f;
static bool MaxBrakeInProximity = true;
static bool MaxAccelInProximity = false;
static bool MoreRejectDampening = true;

static string LOCK_NAME_GeneralSection = "general";
//static string LOCK_NAME_ForceFinishSection = "general";
static string LOCK_NAME_ForceFinishSection = "force-finish";

Action<IMyTextSurface> outputPanelInitializer = x =>
{
	x.ContentType = ContentType.TEXT_AND_IMAGE;
};

Action<IMyTextPanel> logPanelInitializer = x =>
{
	x.ContentType = ContentType.TEXT_AND_IMAGE;
	x.FontColor = new Color(r: 0, g: 255, b: 116);
	x.FontSize = 0.65f;
};

static class Variables
{
	static Dictionary<string, object> v = new Dictionary<string, object> {
		{ "depth-limit", new Variable<float> { value = 80, parser = s => float.Parse(s) } },
		{ "max-generations", new Variable<int> { value = 7, parser = s => int.Parse(s) } },
		{ "circular-pattern-shaft-radius", new Variable<float> { value = 3.6f, parser = s => float.Parse(s) } },
		{ "echelon-offset", new Variable<float> { value = 12f, parser = s => float.Parse(s) } },
		{ "getAbove-altitude", new Variable<float> { value = 20, parser = s => float.Parse(s) } },
		{ "skip-depth", new Variable<float> { value = 0, parser = s => float.Parse(s) } },
		{ "ct-raycast-range", new Variable<float> { value = 1000, parser = s => float.Parse(s) } },
		{ "preferred-container", new Variable<string> { value = "", parser = s => s } },
		{ "group-constraint", new Variable<string> { value = "general", parser = s => s } },
		{ "logger-char-limit", new Variable<int> { value = 5000, parser = s => int.Parse(s) } },
		{ "cargo-full-factor", new Variable<float> { value = 0.8f, parser = s => float.Parse(s) } },
		{ "battery-low-factor", new Variable<float> { value = 0.2f, parser = s => float.Parse(s) } },
		{ "battery-full-factor", new Variable<float> { value = 0.8f, parser = s => float.Parse(s) } },
		{ "gas-low-factor", new Variable<float> { value = 0.2f, parser = s => float.Parse(s) } },
		{ "speed-clear", new Variable<float> { value = 2f, parser = s => float.Parse(s) } },
		{ "speed-drill", new Variable<float> { value = 0.6f, parser = s => float.Parse(s) } },
		{ "roll-power-factor", new Variable<float> { value = 1f, parser = s => float.Parse(s) } },
		// apck
		{ "ggen-tag", new Variable<string> { value = "", parser = s => s } },
		{ "hold-thrust-on-rotation", new Variable<bool> { value = true, parser = s => s == "true" } },
		{ "amp", new Variable<bool> { value = false, parser = s => s == "true" } }
	};
	public static void Set(string key, string value) { (v[key] as ISettable).Set(value); }
	public static void Set<T>(string key, T value) { (v[key] as ISettable).Set(value); }
	public static T Get<T>(string key) { return (v[key] as ISettable).Get<T>(); }
	public interface ISettable
	{
		void Set(string v);
		T1 Get<T1>();
		void Set<T1>(T1 v);
	}
	public class Variable<T> : ISettable
	{
		public T value;
		public Func<string, T> parser;
		public void Set(string v) { value = parser(v); }
		public void Set<T1>(T1 v) { value = (T)(object)v; }
		public T1 Get<T1>() { return (T1)(object)value; }
	}
}
class Ϛ{static Ϛ Ϙ;Ϛ(){}Action<string>ϗ;Dictionary<string,bool>ϖ;Ϛ(Dictionary<string,bool>ϔ,Action<string>ϓ){ϗ=ϓ;ϖ=ϔ;}
public static Ϛ ϕ=>Ϙ;public static void ʆ(Dictionary<string,bool>ϔ,Action<string>ϓ){if(Ϙ==null)Ϙ=new Ϛ(ϔ,ϓ);}public void ϙ(
string Ê,bool ϣ){if(ϖ[Ê]!=ϣ)Ϫ(Ê);}public void Ϫ(string Ê){ϖ[Ê]=!ϖ[Ê];ϗ(Ê);}public bool Ϩ(string Ê){return ϖ[Ê];}public
ImmutableArray<MyTuple<string,string>>ϧ(){return ϖ.Select(ƀ=>new MyTuple<string,string>("Toggle "+ƀ.Key+(ƀ.Value?" (off)":" (on)"),
"toggle:"+ƀ.Key)).ToImmutableArray();}}bool Ϧ;Ϥ ϥ;class Ϥ{Dictionary<string,Action<string[]>>ϟ;public Ϥ(Dictionary<string,Action<
string[]>>ϟ){this.ϟ=ϟ;}public void ϩ(string Ȕ,string[]Ϟ){this.ϟ[Ȕ].Invoke(Ϟ);}}static int Ϣ;void ϡ(string Ϡ){Ϣ++;Echo(
"Run count: "+Ϣ);if(Ϧ&&string.IsNullOrEmpty(Ϡ)){Ϧ=false;Ϡ=string.Join(",",Me.CustomData.Trim('\n').Split(new[]{'\n'},
StringSplitOptions.RemoveEmptyEntries).Where(Ū=>!Ū.StartsWith("//")).Select(Ū=>"["+Ū+"]"));}if(!string.IsNullOrEmpty(Ϡ)&&Ϡ.Contains(":")){
var ϟ=Ϡ.Split(new[]{"],["},StringSplitOptions.RemoveEmptyEntries).Select(Ū=>Ū.Trim('[',']')).ToList();foreach(var D in ϟ){
string[]Ϟ=D.Split(new[]{':'},StringSplitOptions.RemoveEmptyEntries);if(Ϟ[0]=="command"){try{this.ϥ.ϩ(Ϟ[1],Ϟ);}catch(Exception
ex){Ε($"Run command '{Ϟ[1]}' failed.\n{ex}");}}if(Ϟ[0]=="toggle"){Ϛ.ϕ.Ϫ(Ϟ[1]);Ε(
$"Switching '{Ϟ[1]}' to state '{Ϛ.ϕ.Ϩ(Ϟ[1])}'");}}}}void ϝ(){Ѧ.ϕ.њ();ё.ϝ();}IMyProgrammableBlock ϛ;void ϫ(){if(!string.IsNullOrEmpty(Me.CustomData))Ϧ=true;ё.ʆ(Echo,
GridTerminalSystem,Me);Ϛ.ʆ(new Dictionary<string,bool>{{"adaptive-mining",false},{"adjust-entry-by-elevation",true},{"log-message",false},
{"show-pstate",false},{"suppress-transition-control",false},{"suppress-gyro-control",false},{"damp-when-idle",true},{
"ignore-user-thruster",false},{"cc",true}},Ê=>{switch(Ê){case"log-message":var ϰ=γ?.ҟ;if(ϰ!=null)ϰ.CustomData="";break;}});Å.Add("docking",new
Ň(1,"docking"));stateWrapper=new StateWrapper(Ū=>Storage=Ū);if(!stateWrapper.TryLoad(Storage)){ё.ѓ(
"State load failed, clearing Storage now");stateWrapper.Save();Runtime.UpdateFrequency=UpdateFrequency.None;}Action<IMyTextPanel>ϯ=Ç=>{Ç.ContentType=ContentType.
TEXT_AND_IMAGE;Ç.FontColor=new Color(r:255,g:195,b:110);Ç.FontSize=0.7f;};GridTerminalSystem.GetBlocksOfType(Ί,D=>D.IsSameConstructAs(
Me));Ί.ForEach(D=>D.EnableRaycast=true);IsLargeGrid=Me.CubeGrid.GridSizeEnum==MyCubeSize.Large;this.ϥ=new Ϥ(new Dictionary
<string,Action<string[]>>{{"set-value",(ɴ)=>Variables.Set(ɴ[2],ɴ[3])},{"add-panel",(ɴ)=>{List<IMyTerminalBlock>Ď=new List<
IMyTerminalBlock>();GridTerminalSystem.GetBlocksOfType<IMyTerminalBlock>(Ď,Ç=>Ç.IsSameConstructAs(Me)&&Ç.CustomName.Contains(ɴ[2]));var Ƌ=Ď.FirstOrDefault
();if(Ƌ!=null){IMyTextSurface ī=null;if(Ƌ is IMyTextSurfaceProvider){var ʛ=Ƌ as IMyTextSurfaceProvider;int ʥ=0;if(ɴ.Length>3&&int.
TryParse(ɴ[3],out ʥ)&&ʥ<ʛ.SurfaceCount){ī=ʛ.GetSurface(ʥ);ё.ы($"Added {Ƌ.CustomName} screen {ʥ} as GUI panel");}else if(ʛ.SurfaceCount>0){
ī=ʛ.GetSurface(0);ё.ы($"Added {Ƌ.CustomName} screen 0 as GUI panel (default)");}else{ё.ы($"Block {Ƌ.CustomName} has no screens");}}else if(Ƌ is IMyTextPanel){
ī=Ƌ as IMyTextPanel;ё.ы($"Added {Ƌ.CustomName} as GUI panel");}if(ī!=null){ī.ContentType=ContentType.TEXT_AND_IMAGE;
if(ī is IMyTextPanel)Ѹ=ī as IMyTextPanel;else Ѹ=ī;}}},{"add-gui-controller",(ɴ)=>{
List<IMyShipController>Ď=new List<IMyShipController>();GridTerminalSystem.GetBlocksOfType(Ď,Ç=>Ç.IsSameConstructAs(Me)&&Ç.
CustomName.Contains(ɴ[2]));ѷ=Ď.FirstOrDefault();if(ѷ!=null)ё.ы($"Added {ѷ.CustomName} as GUI controller");}},{"add-logger",(ɴ)=>{
List<IMyTextPanel>Ď=new List<IMyTextPanel>();GridTerminalSystem.GetBlocksOfType(Ď,Ç=>Ç.IsSameConstructAs(Me)&&Ç.CustomName.
Contains(ɴ[2]));var ī=Ď.FirstOrDefault();if(ī!=null){logPanelInitializer(ī);ё.щ(ī);ё.ы("Added logger: "+ī.CustomName);}}},{
"create-task",(ɴ)=>γ?.ή()},{"mine",(ɴ)=>γ?.Ҙ()},{"skip",(ɴ)=>γ?.ҕ()},{"set-role",(ɴ)=>ϸ(ɴ[2])},{"low-update-rate",(ɴ)=>Runtime.
UpdateFrequency=UpdateFrequency.Update10},{"create-task-raycast",(ɴ)=>Ά(ɴ)},{"create-task-gps",(ɴ)=>Ό(ɴ)},{"force-finish",(ɴ)=>γ?.ӎ()},
{"recall",(ɴ)=>Ξ?.ώ()},{"static-dock",(ɴ)=>γ?.Ҷ(ɴ)},{"set-state",(ɴ)=>γ?.ŭ(ɴ[2])},{"halt",(ɴ)=>γ?.Ҳ()},{
"clear-storage-state",(ɴ)=>stateWrapper?.ClearPersistentState()},{"save",(ɴ)=>stateWrapper?.Save()},{"static-dock-gps",(ɴ)=>{if((γ!=null)&&(γ
.ҟ!=null)){γ.ҟ.CustomData="GPS:static-dock:"+(stateWrapper.PState.StaticDockOverride.HasValue?Ѐ.Ͽ(stateWrapper.PState.
StaticDockOverride.Value):"-")+":";}}},{"dispatch",(ɴ)=>γ?.Ґ()},{"global",(ɴ)=>{var Ϟ=ɴ.Skip(2).ToArray();IGC.SendBroadcastMessage(
"miners.command",string.Join(":",Ϟ),TransmissionDistance.TransmissionDistanceMax);Ε("broadcasting global "+string.Join(":",Ϟ));ϥ.ϩ(Ϟ[1],
Ϟ);}},{"get-toggles",(ɴ)=>{IGC.SendUnicastMessage(long.Parse(ɴ[2]),
$"menucommand.get-commands.reply:{string.Join(":",ɴ.Take(3))}",Ϛ.ϕ.ϧ());}},});}void ϸ(string Ϸ){Role ϵ;if(Enum.TryParse(Ϸ,out ϵ)){CurrentRole=ϵ;ё.ы("Assigned role: "+ϵ);if(ϵ==Role.
Dispatcher){Ξ=new Ν(IGC,stateWrapper);var Ϲ=new List<IMyShipConnector>();GridTerminalSystem.GetBlocksOfType(Ϲ,D=>D.
IsSameConstructAs(Me)&&D.CustomName.Contains(DockHostTag));if(ClearDocksOnReload)Ϲ.ForEach(Ų=>Ų.CustomData="");ʵ=new ʴ(Ϲ,stateWrapper.
PState,GridTerminalSystem);var ϴ=GridTerminalSystem.GetBlockGroupWithName("scam-ar");if(ϴ!=null){ɿ=new ʂ(ϴ,Ξ);}if(stateWrapper
.PState.ShaftStates.Count>0){var ϳ=stateWrapper.PState.ShaftStates;Ξ.ή(stateWrapper.PState.shaftRadius.Value,stateWrapper
.PState.corePoint.Value,stateWrapper.PState.miningPlaneNormal.Value,stateWrapper.PState.MaxGenerations,stateWrapper.
PState.CurrentTaskGroup);for(int ƀ=0;ƀ<Ξ.ϒ.χ.Count;ƀ++){Ξ.ϒ.χ[ƀ].ƨ=(ShaftState)ϳ[ƀ];}stateWrapper.PState.ShaftStates=Ξ.ϒ.χ.
Select(Ç=>(byte)Ç.ƨ).ToList();ё.ы($"Restored task from pstate, shaft count: {ϳ.Count}");}ϭ("miners","dispatcher-change");}else
{var Ď=new List<IMyProgrammableBlock>();GridTerminalSystem.GetBlocksOfType(Ď,ϲ=>ϲ.CustomName.Contains("core")&&ϲ.
IsSameConstructAs(Me)&&ϲ.Enabled);ϛ=Ď.FirstOrDefault();γ=new β(ϵ,GridTerminalSystem,IGC,stateWrapper,Ï,Me);if(ϛ!=null){γ.Ҵ(ϛ);}else{ј=new
ї(Me,stateWrapper.PState,GridTerminalSystem,IGC,Ï);γ.Ҵ(ј);γ.ӧ=new Ϥ(new Dictionary<string,Action<string[]>>{{"create-wp",
(ɴ)=>ť(ɴ)},{"pillock-mode",(ɴ)=>ј?.ŭ(ɴ[2])},{"request-docking",(ɴ)=>{ё.ы("Embedded lone mode is not supported");}},{
"request-depart",(ɴ)=>{ё.ы("Embedded lone mode is not supported");}}});}if(!string.IsNullOrEmpty(stateWrapper.PState.lastAPckCommand)){Ѧ
.ϕ.ѥ(5000).ў(()=>γ.Ӧ(stateWrapper.PState.lastAPckCommand));}if(ϵ==Role.Lone){γ.α=new Ν(IGC,stateWrapper);}if(ϵ==Role.
Agent){Ѧ.ϕ.ќ(()=>!γ.Ϝ.HasValue).ѥ(1000).ў(()=>ϭ("miners.handshake",Variables.Get<string>("group-constraint")));}if(
stateWrapper.PState.miningEntryPoint.HasValue){γ.ҙ();}}}}static void ϱ<Ƃ>(Ƃ Ϯ,IList<Ƃ>D)where Ƃ:class{if((Ϯ!=null)&&!D.Contains(Ϯ))D
.Add(Ϯ);}void ϭ<Ƃ>(string Ɩ,Ƃ ο){var Ϭ=IGC.RegisterBroadcastListener(Ɩ);IGC.SendBroadcastMessage(Ϭ.Tag,ο,
TransmissionDistance.TransmissionDistanceMax);}void Ε(string Δ){ё.ы(Δ);}

public enum MinerState : byte
{
	Disabled = 0, Idle, GoingToEntry, Drilling, GettingOutTheShaft, GoingToUnload, WaitingForDocking,
	Docking, ReturningToShaft, WaitingForLockInShaft, ChangingShaft, Maintenance, ForceFinish
}

public enum ShaftState { Planned, InProgress, Complete, Cancelled }

Role CurrentRole;
public enum Role : byte { None = 0, Dispatcher, Agent, Lone }

public enum ApckState
{
	Inert, Standby, Formation, DockingAwait, DockingFinal, Brake, CwpTask
}

StateWrapper stateWrapper;
public class StateWrapper
{
	public PersistentState PState { get; private set; }

	public void ClearPersistentState()
	{
		var currentState = PState;
		PState = new PersistentState();
		PState.StaticDockOverride = currentState.StaticDockOverride;
		PState.LifetimeAcceptedTasks = currentState.LifetimeAcceptedTasks;
		PState.LifetimeOperationTime = currentState.LifetimeOperationTime;
		PState.LifetimeWentToMaintenance = currentState.LifetimeWentToMaintenance;
		PState.LifetimeOreAmount = currentState.LifetimeOreAmount;
		PState.LifetimeYield = currentState.LifetimeYield;
	}

	Action<string> stateSaver;
	public StateWrapper(Action<string> stateSaver)
	{
		this.stateSaver = stateSaver;
	}

	public void Save()
	{
		try
		{
			PState.Save(stateSaver);
		}
		catch (Exception ex)
		{
			ё.ы("State save failed.");
			ё.ы(ex.ToString());
		}
	}

	public bool TryLoad(string serialized)
	{
		PState = new PersistentState();
		try
		{
			PState.Load(serialized);
			return true;
		}
		catch (Exception ex)
		{
			ё.ы("State load failed.");
			ё.ы(ex.ToString());
		}
		return false;
	}
}

public class PersistentState
{
	public int LifetimeOperationTime = 0;
	public int LifetimeAcceptedTasks = 0;
	public int LifetimeWentToMaintenance = 0;
	public float LifetimeOreAmount = 0;
	public float LifetimeYield = 0;

	// cleared by specific command
	public Vector3D? StaticDockOverride { get; set; }

	// cleared by clear-storage-state (task-dependent)
	public MinerState MinerState = MinerState.Idle;
	public Vector3D? miningPlaneNormal;
	public Vector3D? getAbovePt;
	public Vector3D? miningEntryPoint;
	public Vector3D? corePoint;
	public float? shaftRadius;

	public float? maxDepth;
	public Vector3D? currentWp;
	public float? skipDepth;

	public float? lastFoundOreDepth;
	public float CurrentJobMaxShaftYield;

	public float? minFoundOreDepth;
	public float? maxFoundOreDepth;
	public float? prevTickValCount = 0;

	public int? CurrentShaftId;
	public List<byte> ShaftStates = new List<byte>();
	public int MaxGenerations;
	public string CurrentTaskGroup;

	public string lastAPckCommand;
	// banned directions?

	T ParseValue<T>(Dictionary<string, string> values, string key)
	{
		string res;
		if (values.TryGetValue(key, out res) && !string.IsNullOrEmpty(res))
		{
			if (typeof(T) == typeof(String))
				return (T)(object)res;
			else if (typeof(T) == typeof(int))
				return (T)(object)int.Parse(res);
			else if (typeof(T) == typeof(int?))
				return (T)(object)int.Parse(res);
			else if (typeof(T) == typeof(float))
				return (T)(object)float.Parse(res);
			else if (typeof(T) == typeof(float?))
				return (T)(object)float.Parse(res);
			else if (typeof(T) == typeof(long?))
				return (T)(object)long.Parse(res);
			else if (typeof(T) == typeof(Vector3D?))
			{
				var d = res.Split(':');
				return (T)(object)new Vector3D(double.Parse(d[0]), double.Parse(d[1]), double.Parse(d[2]));
			}
			else if (typeof(T) == typeof(List<byte>))
			{
				var d = res.Split(':');
				return (T)(object)d.Select(x => byte.Parse(x)).ToList();
			}
			else if (typeof(T) == typeof(MinerState))
			{
				return (T)Enum.Parse(typeof(MinerState), res);
			}
		}
		return default(T);
	}

	public PersistentState Load(string storage)
	{
		if (!string.IsNullOrEmpty(storage))
		{
			ё.ѓ(storage);

			// var values = storage.Split('\n').ToDictionary(s => s.Split(new string[] { "\"=\"" }, StringSplitOptions.None)[0], s => s.Split('=')[1]);
			var values = storage.Split('\n').ToDictionary(s => s.Split('=')[0], s => string.Join("=", s.Split('=').Skip(1)));

			LifetimeAcceptedTasks = ParseValue<int>(values, "LifetimeAcceptedTasks");
			LifetimeOperationTime = ParseValue<int>(values, "LifetimeOperationTime");
			LifetimeWentToMaintenance = ParseValue<int>(values, "LifetimeWentToMaintenance");
			LifetimeOreAmount = ParseValue<float>(values, "LifetimeOreAmount");
			LifetimeYield = ParseValue<float>(values, "LifetimeYield");

			StaticDockOverride = ParseValue<Vector3D?>(values, "StaticDockOverride");
			MinerState = ParseValue<MinerState>(values, "MinerState");
			miningPlaneNormal = ParseValue<Vector3D?>(values, "miningPlaneNormal");
			getAbovePt = ParseValue<Vector3D?>(values, "getAbovePt");
			miningEntryPoint = ParseValue<Vector3D?>(values, "miningEntryPoint");
			corePoint = ParseValue<Vector3D?>(values, "corePoint");
			shaftRadius = ParseValue<float?>(values, "shaftRadius");

			maxDepth = ParseValue<float?>(values, "maxDepth");
			currentWp = ParseValue<Vector3D?>(values, "currentWp");
			skipDepth = ParseValue<float?>(values, "skipDepth");

			lastFoundOreDepth = ParseValue<float?>(values, "lastFoundOreDepth");
			CurrentJobMaxShaftYield = ParseValue<float>(values, "CurrentJobMaxShaftYield");

			minFoundOreDepth = ParseValue<float?>(values, "minFoundOreDepth");
			maxFoundOreDepth = ParseValue<float?>(values, "maxFoundOreDepth");

			CurrentShaftId = ParseValue<int?>(values, "CurrentShaftId");
			MaxGenerations = ParseValue<int>(values, "MaxGenerations");
			CurrentTaskGroup = ParseValue<string>(values, "CurrentTaskGroup");

			lastAPckCommand = ParseValue<string>(values, "lastAPckCommand");

			ShaftStates = ParseValue<List<byte>>(values, "ShaftStates") ?? new List<byte>();
		}
		return this;
	}

	public void Save(Action<string> store)
	{
		store(Serialize());
	}

	string Serialize()
	{
		string[] pairs = new string[]
		{
			"LifetimeAcceptedTasks=" + LifetimeAcceptedTasks,
			"LifetimeOperationTime=" + LifetimeOperationTime,
			"LifetimeWentToMaintenance=" + LifetimeWentToMaintenance,
			"LifetimeOreAmount=" + LifetimeOreAmount,
			"LifetimeYield=" + LifetimeYield,
			"StaticDockOverride=" + (StaticDockOverride.HasValue ? Ѐ.Ͽ(StaticDockOverride.Value) : ""),
			"MinerState=" + MinerState,
			"miningPlaneNormal=" + (miningPlaneNormal.HasValue ? Ѐ.Ͽ(miningPlaneNormal.Value) : ""),
			"getAbovePt=" + (getAbovePt.HasValue ? Ѐ.Ͽ(getAbovePt.Value) : ""),
			"miningEntryPoint=" + (miningEntryPoint.HasValue ? Ѐ.Ͽ(miningEntryPoint.Value) : ""),
			"corePoint=" + (corePoint.HasValue ? Ѐ.Ͽ(corePoint.Value) : ""),
			"shaftRadius=" + shaftRadius,
			"maxDepth=" + maxDepth,
			"currentWp=" +  (currentWp.HasValue ? Ѐ.Ͽ(currentWp.Value) : ""),
			"skipDepth=" + skipDepth,
			"lastFoundOreDepth=" + lastFoundOreDepth,
			"CurrentJobMaxShaftYield=" + CurrentJobMaxShaftYield,
			"minFoundOreDepth=" + minFoundOreDepth,
			"maxFoundOreDepth=" + maxFoundOreDepth,
			"CurrentShaftId=" + CurrentShaftId ?? "",
			"MaxGenerations=" + MaxGenerations,
			"CurrentTaskGroup=" + CurrentTaskGroup,
			"ShaftStates=" + string.Join(":", ShaftStates),
			"lastAPckCommand=" + lastAPckCommand
		};
		return string.Join("\n", pairs);
	}

	public override string ToString()
	{
		return Serialize();
	}
}
void Save(){stateWrapper.Save();}Program(){Runtime.UpdateFrequency=UpdateFrequency.Update1;ϫ();}List<MyIGCMessage>Β=new
List<MyIGCMessage>();void Main(string Φ,UpdateType Υ){Β.Clear();while(IGC.UnicastListener.HasPendingMessage){Β.Add(IGC.
UnicastListener.AcceptMessage());}var Τ=IGC.RegisterBroadcastListener("miners.command");if(Τ.HasPendingMessage){var Δ=Τ.AcceptMessage()
;Φ=Δ.Data.ToString();Ε("Got miners.command: "+Φ);}ϡ(Φ);foreach(var Ȥ in Β){if(Ȥ.Tag=="apck.ntv.update"){var ŕ=(MyTuple<
MyTuple<string,long,long,byte,byte>,Vector3D,Vector3D,MatrixD,BoundingBoxD>)Ȥ.Data;var Ĺ=ŕ.Item1.Item1;Ë(Ĺ,ŕ);if(γ?.Ң!=null){
IGC.SendUnicastMessage(γ.Ң.EntityId,"apck.ntv.update",ŕ);}}else if(Ȥ.Tag=="apck.depart.complete"){ʵ?.Ȣ(Ȥ.Source.ToString())
;}else if(Ȥ.Tag=="apck.depart.request"){ʵ.ȡ(Ȥ.Source,(Vector3D)Ȥ.Data,true);}else if(Ȥ.Tag=="apck.docking.request"){ʵ.ȡ(Ȥ
.Source,(Vector3D)Ȥ.Data);}else if(Ȥ.Tag=="apck.depart.complete"){if(γ?.Ϝ!=null)IGC.SendUnicastMessage(γ.Ϝ.Value,
"apck.depart.complete","");}else if(Ȥ.Tag=="apck.docking.approach"||Ȥ.Tag=="apck.depart.approach"){if(γ?.Ң!=null){IGC.SendUnicastMessage(γ.Ң.
EntityId,Ȥ.Tag,(ImmutableArray<Vector3D>)Ȥ.Data);}else{if(Ȥ.Tag.Contains("depart")){var ſ=new ʃ("fin",ј.Ə);ſ.ʗ=1;ſ.ʕ=()=>IGC.
SendUnicastMessage(Ȥ.Source,"apck.depart.complete","");ј.ť(ſ);}ј.і.Disconnect();var Σ=(ImmutableArray<Vector3D>)Ȥ.Data;if(Σ.Length>0){
foreach(var ī in Σ){Func<Vector3D>ʁ=()=>Vector3D.Transform(ī,Ï("docking").Ŀ.Value);var å=new Ǡ(){ń="r",Ǔ=true,Ǟ=Ç=>ʁ(),Ǘ=()=>ј.
і.GetPosition(),Ǚ=ų=>ј.і.GetPosition()-Ï("docking").Ŀ.Value.Forward*10000,ǘ=()=>ј.і.WorldMatrix};ј.ť(ʃ.ʏ("r",ʁ,å));}}}}}ё
.ѓ($"Version: {Ver}");ё.ѓ("Min3r role: "+CurrentRole);if(CurrentRole==Role.Dispatcher){ё.ѓ(Ξ.ToString());Ξ.Γ(Β);if((Ƕ!=
null)||(ɿ!=null)){foreach(var Ū in Ξ.Μ)IGC.SendUnicastMessage(Ū.Ɇ,"report.request","");}Ƕ?.ȸ(Ξ);ʵ.Ť(IGC,Ϣ);ɿ?.Ť();if(Ѹ!=null
){if(ѷ!=null){if(Ƕ==null){Ƕ=new ǵ(Ѹ,Ξ,stateWrapper);Ξ.Κ=Ƕ.ɠ;Ƕ.ɥ=Ȕ=>Ξ.η(Ȕ);if(Ξ.ϒ!=null)Ξ.Κ.Invoke(Ξ.ϒ);}else Ƕ.Ť(Ѹ,ѷ);}}}
else if((CurrentRole==Role.Agent)||(CurrentRole==Role.Lone)){γ.Ť(Β);ё.ѓ("Min3r state: "+γ.Ҫ());ё.ѓ("Static dock override: "+
(stateWrapper.PState.StaticDockOverride.HasValue?"ON":"OFF"));ё.ѓ("Dispatcher: "+γ.Ϝ);ё.ѓ("Echelon: "+γ.Ρ);ё.ѓ(
"HoldingLock: "+γ.Θ);ё.ѓ("WaitedSection: "+γ.Ү);ё.ѓ(
$"Estimated shaft radius: {Variables.Get<float>("circular-pattern-shaft-radius"):f2}");ё.ѓ("LifetimeAcceptedTasks: "+stateWrapper.PState.LifetimeAcceptedTasks);ё.ѓ("LifetimeOreAmount: "+ѧ(stateWrapper.
PState.LifetimeOreAmount));ё.ѓ("LifetimeOperationTime: "+TimeSpan.FromSeconds(stateWrapper.PState.LifetimeOperationTime).
ToString());ё.ѓ("LifetimeWentToMaintenance: "+stateWrapper.PState.LifetimeWentToMaintenance);if(ј!=null){if(ј.Ɗ.ë!=Vector3D.Zero
)Ɂ("agent-dest",ј.Ɗ.ë,"");if(ј.Ɗ.é!=Vector3D.Zero)Ɂ("agent-vel",ј.Ɗ.é,ј.Ɗ.Ǆ);}if(Ѹ!=null){Ѻ($"Version: {Ver}");Ѻ(
$"LifetimeAcceptedTasks: {stateWrapper.PState.LifetimeAcceptedTasks}");Ѻ($"LifetimeOreAmount: {ѧ(stateWrapper.PState.LifetimeOreAmount)}");Ѻ(
$"LifetimeOperationTime: {TimeSpan.FromSeconds(stateWrapper.PState.LifetimeOperationTime)}");Ѻ($"LifetimeWentToMaintenance: {stateWrapper.PState.LifetimeWentToMaintenance}");Ѻ("\n");Ѻ(
$"CurrentJobMaxShaftYield: {ѧ(stateWrapper.PState.CurrentJobMaxShaftYield)}");Ѻ($"CurrentShaftYield: "+γ?.ΰ?.л());Ѻ(γ?.ΰ?.ToString());Ѷ();}}if(Ϛ.ϕ.Ϩ("show-pstate"))ё.ѓ(stateWrapper.PState.ToString
());ϝ();È();if(DbgIgc!=0)ɀ(DbgIgc);Dt=Math.Max(0.001,Runtime.TimeSinceLastRun.TotalSeconds);ё.Ƃ+=Dt;Ύ=Math.Max(Ύ,Runtime.
CurrentInstructionCount);ё.ѓ($"InstructionCount (Max): {Runtime.CurrentInstructionCount} ({Ύ})");ё.ѓ(
$"Processed in {Runtime.LastRunTimeMs:f3} ms");}int Ύ;void Ό(string[]ͽ){if(Ξ!=null){var ɰ=ͽ.Skip(2).ToArray();var Ã=new Vector3D(double.Parse(ɰ[0]),double.Parse(ɰ[1]
),double.Parse(ɰ[2]));Vector3D ƀ;if(ɰ.Length>3){ƀ=Vector3D.Normalize(Ã-new Vector3D(double.Parse(ɰ[3]),double.Parse(ɰ[4])
,double.Parse(ɰ[5])));}else{if(ѷ==null){ё.ы(
"WARNING: the normal was not supplied and there is no Control Station available to check if we are in gravity");ƀ=-ʵ.Ȋ();ё.ы("Using 'first dock connector Backward' as a normal");}else{Vector3D ͷ;if(ѷ.TryGetPlanetPosition(out ͷ)){ƀ
=Vector3D.Normalize(ͷ-Ã);ё.ы("Using mining-center-to-planet-center direction as a normal because we are in gravity");}
else{ƀ=-ʵ.Ȋ();ё.ы("Using 'first dock connector Backward' as a normal");}}}var D=Variables.Get<string>("group-constraint");if
(!string.IsNullOrEmpty(D)){Ξ.ή(Variables.Get<float>("circular-pattern-shaft-radius"),Ã,ƀ,Variables.Get<int>(
"max-generations"),D);Ξ.ϐ(D);}else ё.ы(
"To use this mode specify group-constraint value and make sure you have intended circular-pattern-shaft-radius");}else ё.ы("GPStaskHandler is intended for Dispatcher role");}List<IMyCameraBlock>Ί=new List<IMyCameraBlock>();Vector3D
?Ή;Vector3D?Έ;void Ά(string[]ͽ){var ͼ=Ί.Where(D=>D.IsActive).FirstOrDefault();if(ͼ!=null){ͼ.CustomData="";var Ã=ͼ.
GetPosition()+ͼ.WorldMatrix.Forward*Variables.Get<float>("ct-raycast-range");ͼ.CustomData+="GPS:dir0:"+Ѐ.Ͽ(Ã)+":\n";Ε(
$"RaycastTaskHandler tries to raycast point GPS:create-task base point:{Ѐ.Ͽ(Ã)}:");if(ͼ.CanScan(Ã)){var ͻ=ͼ.Raycast(Ã);if(!ͻ.IsEmpty()){Ή=ͻ.HitPosition.Value;Ε(
$"GPS:Raycasted base point:{Ѐ.Ͽ(ͻ.HitPosition.Value)}:");ͼ.CustomData+="GPS:castedSurfacePoint:"+Ѐ.Ͽ(Ή.Value)+":\n";IMyShipController ͺ=γ?.ǃ??ѷ;Vector3D ͷ;if((ͺ!=null)&&ͺ.
TryGetPlanetPosition(out ͷ)){Έ=Vector3D.Normalize(ͷ-Ή.Value);ё.ы(
"Using mining-center-to-planet-center direction as a normal because we are in gravity");}else{var Ͷ=Ή.Value-ͼ.GetPosition();var ʹ=Vector3D.Normalize(Vector3D.CalculatePerpendicularVector(Ͷ));var Ώ=Ή.Value+ʹ
*Math.Min(10,Ͷ.Length());var ͳ=Ή.Value+Vector3D.Normalize(Vector3D.Cross(ʹ,Ͷ))*Math.Min(20,Ͷ.Length());var ʛ=Ώ+Vector3D.
Normalize(Ώ-ͼ.GetPosition())*500;var ʥ=ͳ+Vector3D.Normalize(ͳ-ͼ.GetPosition())*500;ͼ.CustomData+="GPS:target1:"+Ѐ.Ͽ(ʛ)+":\n";if(ͼ
.CanScan(ʛ)){var Π=ͼ.Raycast(ʛ);if(!Π.IsEmpty()){Ε($"GPS:Raycasted aux point 1:{Ѐ.Ͽ(Π.HitPosition.Value)}:");ͼ.CustomData
+="GPS:cast1:"+Ѐ.Ͽ(Π.HitPosition.Value)+":\n";ͼ.CustomData+="GPS:target2:"+Ѐ.Ͽ(ʥ)+":\n";if(ͼ.CanScan(ʥ)){var Ο=ͼ.Raycast(ʥ
);if(!Ο.IsEmpty()){Ε($"GPS:Raycasted aux point 2:{Ѐ.Ͽ(Ο.HitPosition.Value)}:");ͼ.CustomData+="GPS:cast2:"+Ѐ.Ͽ(Ο.
HitPosition.Value)+":";Έ=-Vector3D.Normalize(Vector3D.Cross(Π.HitPosition.Value-Ή.Value,Ο.HitPosition.Value-Ή.Value));}}}}}if(Έ.
HasValue&&Ή.HasValue){ё.ы("Successfully got mining center and mining normal");if(Ξ!=null){var D=Variables.Get<string>(
"group-constraint");if(!string.IsNullOrEmpty(D)){Ξ.ϐ(D);Ξ.ή(Variables.Get<float>("circular-pattern-shaft-radius"),Ή.Value-Έ.Value*10,Έ.
Value,Variables.Get<int>("max-generations"),D);}else Ε(
"To use this mode specify group-constraint value and make sure you have intended circular-pattern-shaft-radius");}else if(γ!=null){if(γ.α!=null){Ξ.ή(Variables.Get<float>("circular-pattern-shaft-radius"),Ή.Value-Έ.Value*10,Έ.Value,
Variables.Get<int>("max-generations"),"LocalDispatcher");γ.Ҙ();}else if(γ.Ϝ.HasValue)IGC.SendUnicastMessage(γ.Ϝ.Value,
"create-task",new MyTuple<float,Vector3D,Vector3D>(Variables.Get<float>("circular-pattern-shaft-radius"),Ή.Value-Έ.Value*10,Έ.Value))
;}}else{ё.ы($"RaycastTaskHandler failed to get castedNormal or castedSurfacePoint");}}}else{ё.ы($"RaycastTaskHandler couldn't raycast initial position. Camera '{ͼ.CustomName}' had {ͼ.AvailableScanRange} AvailableScanRange"
);}}else{throw new Exception($"No active cam, {Ί.Count} known");}}Ν Ξ;class Ν{public List<Ι>Μ=new List<Ι>();Dictionary<
string,Queue<long>>Λ=new Dictionary<string,Queue<long>>();public Action<ό>Κ;public class Ι{public long Ɇ;public string Θ;
public float Ρ;public string Η;public ɉ Ζ;}IMyIntergridCommunicationSystem Ư;StateWrapper Ǯ;public Ν(
IMyIntergridCommunicationSystem Ơ,StateWrapper Ǯ){Ư=Ơ;this.Ǯ=Ǯ;}void Ε(string Δ){ё.ы(Δ);}public void Γ(List<MyIGCMessage>Β){var Α=Ư.
RegisterBroadcastListener("miners");while(Α.HasPendingMessage){var Δ=Α.AcceptMessage();if(Δ.Data!=null){if(Δ.Data.ToString().Contains(
"common-airspace-ask-for-lock")){var ΐ=Δ.Data.ToString().Split(':')[1];if(!Μ.Any(Ū=>Ū.Θ==ΐ&&Ū.Ɇ!=Δ.Source)){Μ.First(Ū=>Ū.Ɇ==Δ.Source).Θ=ΐ;Ư.
SendUnicastMessage(Δ.Source,"miners","common-airspace-lock-granted:"+ΐ);Ε(ΐ+" granted to "+Δ.Source);}else{if(!Λ.ContainsKey(ΐ))Λ.Add(ΐ,
new Queue<long>());if(!Λ[ΐ].Contains(Δ.Source))Λ[ΐ].Enqueue(Δ.Source);Ε(
"commonSpaceLockOwner rejected, added to requests queue: "+Δ.Source);}}if(Δ.Data.ToString().Contains("common-airspace-lock-released")){var ΐ=Δ.Data.ToString().Split(':')[1];Ε(
"(Dispatcher) received lock-released notification "+ΐ+" from "+Δ.Source);Μ.Single(Ū=>Ū.Ɇ==Δ.Source).Θ="";if(Λ.ContainsKey(ΐ)&&(Λ[ΐ].Count>0)){var Ȕ=Λ[ΐ].Dequeue();Ư.
SendUnicastMessage(Ȕ,"miners","common-airspace-lock-granted:"+ΐ);Μ.First(Ū=>Ū.Ɇ==Ȕ).Θ=ΐ;Ε(ΐ+" common-airspace-lock-granted to "+Ȕ);}}}}var
ς=Ư.RegisterBroadcastListener("miners.handshake");while(ς.HasPendingMessage){var Δ=ς.AcceptMessage();if(Δ.Data is string)
{var ο=(string)Δ.Data;Ε($"Initiated handshake by {Δ.Source}, group tag: {ο}");Ι ˢ;if(!Μ.Any(Ū=>Ū.Ɇ==Δ.Source)){ˢ=new Ι{Ɇ=
Δ.Source,Ρ=(Μ.Count+1)*Variables.Get<float>("echelon-offset")+10f,Η=ο};Μ.Add(ˢ);ˢ.Ζ=new ɉ(){Ɇ=ˢ.Ɇ,ɇ=Color.White};}else{ˢ=
Μ.Single(Ū=>Ū.Ɇ==Δ.Source);ˢ.Η=ο;}Ư.SendUnicastMessage(Δ.Source,"miners.handshake.reply",Ư.Me);Ư.SendUnicastMessage(Δ.
Source,"miners.echelon",ˢ.Ρ);if(Ǯ.PState.miningPlaneNormal.HasValue){Ư.SendUnicastMessage(Δ.Source,"miners.normal",Ǯ.PState.
miningPlaneNormal.Value);}var ρ=new string[]{"skip-depth","depth-limit","getAbove-altitude"};Ѧ.ϕ.ѥ(500).ў(()=>{foreach(var Æ in ρ){Ε(
$"Propagating set-value:'{Æ}' to {Δ.Source}");Ư.SendUnicastMessage(Δ.Source,"set-value",$"{Æ}:{Variables.Get<float>(Æ)}");}});}}var π=Ư.RegisterBroadcastListener(
"miners.report");while(π.HasPendingMessage){var Δ=π.AcceptMessage();var ο=(MyTuple<long,MatrixD,Vector4,ImmutableArray<MyTuple<string,
string>>>)Δ.Data;var ˈ=Μ.FirstOrDefault(Ū=>Ū.Ɇ==Δ.Source);if(ˈ!=null)ˈ.Ζ.Ʉ(ο);}foreach(var Δ in Β){if(Δ.Tag=="create-task"){
var ο=(MyTuple<float,Vector3D,Vector3D>)Δ.Data;Ε("Got new mining task from agent");var ˈ=Μ.First(Ū=>Ū.Ɇ==Δ.Source);ˈ.Θ=
LOCK_NAME_GeneralSection;ή(ο.Item1,ο.Item2,ο.Item3,Variables.Get<int>("max-generations"),ˈ.Η);ϐ(ˈ.Η);}if(Δ.Tag.Contains("request-new")){if(Δ.Tag
=="shaft-complete-request-new"){ζ((int)Δ.Data);ё.ы($"Shaft {Δ.Data} complete");}Vector3D?Ϊ=Vector3D.Zero;Vector3D?ξ=
Vector3D.Zero;int ν=0;if((ϒ!=null)&&δ(ref Ϊ,ref ξ,ref ν)){Ư.SendUnicastMessage(Δ.Source,"miners.assign-shaft",new MyTuple<int,
Vector3D,Vector3D>(ν,Ϊ.Value,ξ.Value));ё.ы($"AssignNewShaft with id {ν} sent");}else{Ư.SendUnicastMessage(Δ.Source,"command",
"force-finish");}}if(Δ.Tag=="ban-direction"){ε((int)Δ.Data);}}foreach(var Ū in Μ){ё.ѓ(Ū.Ɇ+": echelon = "+Ū.Ρ+" lock: "+Ū.Θ);}}public
void σ(){var Ĭ=Ǯ.PState.CurrentTaskGroup;if(!string.IsNullOrEmpty(Ĭ)){Ε($"Broadcasting task resume for mining group '{Ĭ}'");
foreach(var Ū in Μ.Where(Ç=>Ç.Η==Ĭ)){Ư.SendUnicastMessage(Ū.Ɇ,"miners.resume",Ǯ.PState.miningPlaneNormal.Value);}}}public void
ϑ(){Ε($"Broadcasting global Halt & Clear state");Ư.SendBroadcastMessage("miners.command","command:halt");}public void ϐ(
string Ϗ){Ε($"Preparing start for mining group '{Ϗ}'");Ư.SendBroadcastMessage("miners.command","command:clear-storage-state");
Ѧ.ϕ.љ();Ǯ.PState.LifetimeAcceptedTasks++;Ѧ.ϕ.ѥ(500).ў(()=>{foreach(var Ū in Μ.Where(Ç=>Ç.Η==Ϗ)){Ư.SendUnicastMessage(Ū.Ɇ,
"miners.normal",Ǯ.PState.miningPlaneNormal.Value);}});Ѧ.ϕ.ѥ(1000).ў(()=>{Ε($"Broadcasting start for mining group '{Ϗ}'");foreach(var Ū
in Μ.Where(Ç=>Ç.Η==Ϗ)){Ư.SendUnicastMessage(Ū.Ɇ,"command","mine");}});}public void ώ(){Ư.SendBroadcastMessage(
"miners.command","command:force-finish");Ε($"Broadcasting Recall");}public void ύ(){Ư.SendBroadcastMessage("miners.command",
"command:dispatch");Λ.Clear();Μ.ForEach(Ç=>Ç.Θ="");Ε($"WARNING! Purging Locks, green light for everybody...");}public ό ϒ;public class ό{
public float ϋ{get;private set;}public Vector3D κ{get;private set;}public Vector3D λ{get;private set;}public Vector3D ϊ{get;
private set;}public Vector3D ω{get;private set;}public string ψ{get;private set;}public List<Ψ>χ;public ό(int ι,float φ,
Vector3D υ,Vector3D τ,string θ){ϋ=φ;ψ=θ;κ=τ;λ=υ;ϊ=Vector3D.Normalize(Vector3D.Cross(υ,τ));ω=Vector3D.Cross(ϊ,τ);var μ=ϋ*2f*
0.866f;χ=new List<Ψ>(ι*6+1);χ.Add(new Ψ());int Ȕ=1;for(int Ĭ=1;Ĭ<ι;Ĭ++){for(int A=0;A<Ĭ*6;A++){double ʻ=60f/180f*Math.PI*A/Ĭ;
var ī=new Vector2((float)Math.Cos(ʻ),(float)Math.Sin(ʻ))*μ*Ĭ;χ.Add(new Ψ(){Χ=ī,Ɇ=Ȕ++});}}}public void έ(int Ȕ){var ø=χ.
First(Ç=>Ç.Ɇ==Ȕ).Χ;foreach(var ɯ in χ){if(Vector2.Dot(Vector2.Normalize(ɯ.Χ),Vector2.Normalize(ø))>.8f)ɯ.ƨ=ShaftState.
Cancelled;}}public void ά(int Ȕ,ShaftState ƣ){var ɯ=χ.First(Ç=>Ç.Ɇ==Ȕ);var ō=ɯ.ƨ;if(ō==ShaftState.Cancelled&&ō==ƣ)ƣ=ShaftState.
Planned;ɯ.ƨ=ƣ;}public bool Ϋ(ref Vector3D?Ϊ,ref Vector3D?Ω,ref int Ȕ){var ɯ=χ.FirstOrDefault(Ç=>Ç.ƨ==ShaftState.Planned);if(ɯ!=
null){Ϊ=λ+ϊ*ɯ.Χ.X+ω*ɯ.Χ.Y;Ω=Ϊ.Value-κ*Variables.Get<float>("getAbove-altitude");Ȕ=ɯ.Ɇ;ɯ.ƨ=ShaftState.InProgress;return true;
}return false;}public class Ψ{public ShaftState ƨ=ShaftState.Planned;public Vector2 Χ;public int Ɇ;}}public void ή(float
Î,Vector3D λ,Vector3D κ,int ι,string θ){ϒ=new ό(ι,Î,λ,κ,θ);Κ?.Invoke(ϒ);Ǯ.ClearPersistentState();Ǯ.PState.corePoint=λ;Ǯ.
PState.shaftRadius=Î;Ǯ.PState.miningPlaneNormal=κ;Ǯ.PState.MaxGenerations=ι;Ǯ.PState.ShaftStates=ϒ.χ.Select(Ç=>(byte)Ç.ƨ).
ToList();Ǯ.PState.CurrentTaskGroup=θ;Ε($"Creating task...");Ε(Ѐ.Ѽ("min3r.task.P",λ,Color.Red));Ε(Ѐ.Ѽ("min3r.task.Np",λ-κ,Color
.Red));Ε($"shaftRadius: {Î}");Ε($"maxGenerations: {ι}");Ε($"shafts: {ϒ.χ.Count}");Ε($"groupConstraint: {ϒ.ψ}");Ε(
$"Task created");}public void η(int Ȕ){var Ū=ShaftState.Cancelled;ϒ?.ά(Ȕ,Ū);Ǯ.PState.ShaftStates[Ȕ]=(byte)Ū;Κ?.Invoke(ϒ);}public void ζ
(int Ȕ){var Ū=ShaftState.Complete;ϒ?.ά(Ȕ,ShaftState.Complete);Ǯ.PState.ShaftStates[Ȕ]=(byte)Ū;Κ?.Invoke(ϒ);}public void ε
(int Ȕ){ϒ?.έ(Ȕ);Κ?.Invoke(ϒ);}public bool δ(ref Vector3D?Ϊ,ref Vector3D?Ω,ref int Ȕ){Ε($"CurrentTask.RequestShaft");bool
ȯ=ϒ.Ϋ(ref Ϊ,ref Ω,ref Ȕ);Ǯ.PState.ShaftStates[Ȕ]=(byte)ShaftState.InProgress;Κ?.Invoke(ϒ);return ȯ;}StringBuilder ˢ=new
StringBuilder();public override string ToString(){ˢ.Clear();ˢ.AppendLine($"CircularPattern radius: {Ǯ.PState.shaftRadius:f2}");ˢ.
AppendLine($" ");ˢ.AppendLine($"Total subordinates: {Μ.Count}");ˢ.AppendLine($"Lock queue: {Λ.Count}");ˢ.AppendLine(
$"LifetimeAcceptedTasks: {Ǯ.PState.LifetimeAcceptedTasks}");return ˢ.ToString();}}β γ;class β{public Ν α{get;set;}Ƭ Ɖ;public Ҽ ΰ{get;private set;}public Role ί;public long?Ϝ;
public float?Ρ;public string Θ="";public string Ү="";public bool ҭ;public bool Ҭ;public Vector3D ҫ(){if(!ҩ.miningPlaneNormal.
HasValue){var Ҧ=ǃ.GetNaturalGravity();if(Ҧ==Vector3D.Zero)throw new Exception("Need either natural gravity or miningPlaneNormal"
);else return Vector3D.Normalize(Ҧ);}return ҩ.miningPlaneNormal.Value;}public MinerState Ҫ(){return ҩ.MinerState;}public
PersistentState ҩ{get{return Ǯ.PState;}}Func<string,Ň>Ҩ;StateWrapper Ǯ;public β(Role Ϸ,IMyGridTerminalSystem ơ,
IMyIntergridCommunicationSystem Ơ,StateWrapper Ǯ,Func<string,Ň>Ï,IMyTerminalBlock Ɛ){Ҩ=Ï;this.ί=Ϸ;this.ơ=ơ;Ư=Ơ;this.Ǯ=Ǯ;ҟ=ұ<IMyGyro>(Ď=>Ď.CustomName.
Contains(ForwardGyroTag)&&Ď.IsSameConstructAs(Ɛ));ǃ=ұ<IMyRemoteControl>(Ď=>Ď.IsSameConstructAs(Ɛ));і=ұ<IMyShipConnector>(Ď=>Ď.
IsSameConstructAs(Ɛ));ơ.GetBlocksOfType(Ҟ,Ų=>Ų.IsSameConstructAs(Ɛ));ơ.GetBlocksOfType(Ҡ,Ų=>Ų.IsSameConstructAs(Ɛ)&&Ų.HasInventory&&((Ų
is IMyCargoContainer)||(Ų is IMyShipDrill)||(Ų is IMyShipConnector)));ơ.GetBlocksOfType(ҝ,Ď=>Ď.IsSameConstructAs(Ɛ));ơ.
GetBlocksOfType(Ҝ,Ď=>Ď.IsSameConstructAs(Ɛ));List<IMyTimerBlock>ƫ=new List<IMyTimerBlock>();ơ.GetBlocksOfType(ƫ,Ď=>Ď.IsSameConstructAs(
Ɛ));Ɖ=new Ƭ(ƫ);float ҧ=0;float I=Ɛ.CubeGrid.GridSizeEnum==MyCubeSize.Large?2f:1.5f;foreach(var Ų in Ҟ){var Î=Vector3D.
Reject(Ų.GetPosition()-ҟ.GetPosition(),ҟ.WorldMatrix.Forward).Length();ҧ=(float)Math.Max(Î+I,ҧ);}Variables.Set(
"circular-pattern-shaft-radius",ҧ);var Ŵ=new List<IMyRadioAntenna>();ơ.GetBlocksOfType(Ŵ,Ď=>Ď.IsSameConstructAs(Ɛ));ƿ=Ŵ.FirstOrDefault();var ҵ=new List
<IMyLightingBlock>();ơ.GetBlocksOfType(ҵ,Ď=>Ď.IsSameConstructAs(Ɛ));қ=ҵ.FirstOrDefault();ơ.GetBlocksOfType(Қ,Ď=>Ď.
IsSameConstructAs(Ɛ));}public void Ҵ(IMyProgrammableBlock Ң){this.Ң=Ң;}public void Ҵ(ї ŷ){ҡ=ŷ;}public MinerState ҳ{get;private set;}
public void ū(MinerState Ƣ){Ɖ.ƪ(Ҫ()+".OnExit");Ε("SetState: "+Ҫ()+"=>"+Ƣ);Ɖ.ƪ(Ƣ+".OnEnter");ҳ=ҩ.MinerState;ҩ.MinerState=Ƣ;if((
Ƣ==MinerState.Disabled)||(Ƣ==MinerState.Idle)){Ҟ.ForEach(Ų=>Ų.Enabled=false);Ӧ("command:pillock-mode:Inert",ě=>ě.ū(
ApckState.Inert));}}public void Ҳ(){ӟ(1,1);Ӧ("command:pillock-mode:Disabled",ě=>ě.Ɗ.ū(Ʃ.ƨ.Ƨ));Ҟ.ForEach(Ų=>Ų.Enabled=false);Ǯ.
ClearPersistentState();}public void ŭ(string Ŭ){MinerState Ƣ;if(Enum.TryParse(Ŭ,out Ƣ))ū(Ƣ);}public Ƃ ұ<Ƃ>(Func<IMyTerminalBlock,bool>Ұ)
where Ƃ:class{var ү=new List<IMyTerminalBlock>();ơ.GetBlocksOfType(ү,Ď=>((Ď is Ƃ)&&Ұ(Ď)));return ү.First()as Ƃ;}public void ή
(){var Ҧ=ǃ.GetNaturalGravity();if(Ҧ!=Vector3D.Zero)ҩ.miningPlaneNormal=Vector3D.Normalize(Ҧ);else ҩ.miningPlaneNormal=ҟ.
WorldMatrix.Forward;double á;if(ǃ.TryGetPlanetElevation(MyPlanetElevation.Surface,out á))ҩ.miningEntryPoint=ҟ.WorldMatrix.
Translation+ҩ.miningPlaneNormal.Value*(á-5);else ҩ.miningEntryPoint=ҟ.WorldMatrix.Translation;if(ί==Role.Agent){if(Ϝ.HasValue){Ư.
SendUnicastMessage(Ϝ.Value,"create-task",new MyTuple<float,Vector3D,Vector3D>(Variables.Get<float>("circular-pattern-shaft-radius"),ҩ.
miningEntryPoint.Value,ҩ.miningPlaneNormal.Value));}}else if(ί==Role.Lone){var Ҕ=ҩ.miningEntryPoint.Value;α.ή(Variables.Get<float>(
"circular-pattern-shaft-radius"),Ҕ,ҩ.miningPlaneNormal.Value,Variables.Get<int>("max-generations"),"LocalDispatcher");ҩ.getAbovePt=Ҕ-ҩ.
miningPlaneNormal.Value*Variables.Get<float>("getAbove-altitude");ҩ.miningEntryPoint=Ҕ;}}public void Ť(List<MyIGCMessage>Β){ё.ѓ(ҡ!=null?
"Embedded APck":Ң.CustomName);ҡ?.Ť(Ϣ,ё.ѓ);if((ΰ!=null)&&(!ҭ)){if((ί!=Role.Agent)||(Ϝ.HasValue))ΰ.Ӆ(ҩ.MinerState);}var U=ΰ;var Α=Ư.
RegisterBroadcastListener("miners");foreach(var Δ in Β){if(!Δ.Tag.Contains("set-vectors"))ҥ(Δ,false);if((Δ.Tag=="miners.assign-shaft")&&(Δ.Data
is MyTuple<int,Vector3D,Vector3D>)&&(ί==Role.Agent)){var ο=(MyTuple<int,Vector3D,Vector3D>)Δ.Data;if(U!=null){U.Ӈ(ο.Item1,
ο.Item2,ο.Item3);Ε("Got new ShaftVectors");Ґ();}}if(Δ.Tag=="miners.handshake.reply"){Ε("Received reply from dispatcher "+
Δ.Source);Ϝ=Δ.Source;}if(Δ.Tag=="miners.echelon"){Ε("Was assigned an echelon of "+Δ.Data);Ρ=(float)Δ.Data;}if(Δ.Tag==
"miners.normal"){var τ=(Vector3D)Δ.Data;Ε("Was assigned a normal of "+τ);ҩ.miningPlaneNormal=τ;}if(Δ.Tag=="miners.resume"){var τ=(
Vector3D)Δ.Data;Ε("Received resume command. Clearing state, running MineCommandHandler, assigned a normal of "+τ);Ǯ.
ClearPersistentState();ҩ.miningPlaneNormal=τ;Ҙ();}if(Δ.Tag=="command"){if(Δ.Data.ToString()=="force-finish")ӎ();if(Δ.Data.ToString()=="mine"
)Ҙ();}if(Δ.Tag=="set-value"){var ɴ=((string)Δ.Data).Split(':');Ε($"Set value '{ɴ[0]}' to '{ɴ[1]}'");Variables.Set(ɴ[0],ɴ[
1]);}if(Δ.Data.ToString().Contains("common-airspace-lock-granted")){var ΐ=Δ.Data.ToString().Split(':')[1];if(!string.
IsNullOrEmpty(Θ)&&(Θ!=ΐ)){Ε($"{ΐ} common-airspace-lock hides current ObtainedLock {Θ}!");}Θ=ΐ;Ε(ΐ+" common-airspace-lock-granted");if
(Ү==ΐ)Ґ();}if(Δ.Tag=="report.request"){var с=new ɉ();с.Ɇ=Ư.Me;с.Ɉ=ҟ.WorldMatrix;с.ɇ=қ?.Color??Color.White;ΰ?.т(с,ҩ.
MinerState);Ư.SendBroadcastMessage("miners.report",с.Ƀ());}}while(Α.HasPendingMessage){var Δ=Α.AcceptMessage();ҥ(Δ,false);if(Δ.
Data!=null){if(Δ.Data.ToString().Contains("common-airspace-lock-released")){var ΐ=Δ.Data.ToString().Split(':')[1];if(ί==Role
.Agent){Ε("(Agent) received lock-released notification "+ΐ+" from "+Δ.Source);}}if(ί==Role.Agent){if(Δ.Data.ToString()==
"dispatcher-change"){Ϝ=null;Ѧ.ϕ.ќ(()=>!Ϝ.HasValue).ѥ(1000).ў(()=>ϭ("miners.handshake",Variables.Get<string>("group-constraint")));}}}}}
Queue<Action<β>>ғ=new Queue<Action<β>>();public void Ғ(string ΐ,Action<β>ґ){ҭ=true;if(!string.IsNullOrEmpty(ΐ))Ү=ΐ;ғ.Enqueue(
ґ);Ε("WaitForDispatch section \""+ΐ+"\", callback chain: "+ғ.Count);}public void Ґ(){ҭ=false;Ү="";var ҏ=ғ.Count;if(ҏ>0){Ε
("Dispatching, callback chain: "+ҏ);var ė=ғ.Dequeue();ė.Invoke(this);}else Ε("WARNING: empty Dispatch()");}public void ϭ<
Ƃ>(string Ɩ,Ƃ ο){Ư.SendBroadcastMessage(Ɩ,ο,TransmissionDistance.TransmissionDistanceMax);ҥ(ο,true);}public void Җ<Ƃ>(
string Ɩ,Ƃ ο){if(Ϝ.HasValue)Ư.SendUnicastMessage(Ϝ.Value,Ɩ,ο);}public void Ε(object Δ){ё.ы($"MinerController -> {Δ}");}public
void ҥ(object Δ,bool Ҥ){string ο=Δ.GetType().Name;if(Δ is string)ο=(string)Δ;else if((Δ is ImmutableArray<Vector3D>)||(Δ is
Vector3D))ο="some vector(s)";if(Ϛ.ϕ.Ϩ("log-message")){if(!Ҥ)ё.ы($"MinerController MSG-IN -> {ο}");else ё.ы(
$"MinerController MSG-OUT -> {ο}");}}public Action ң;public IMyProgrammableBlock Ң;ї ҡ;public IMyGridTerminalSystem ơ;public
IMyIntergridCommunicationSystem Ư;public IMyRemoteControl ǃ;public List<IMyTerminalBlock>Ҡ=new List<IMyTerminalBlock>();public IMyTerminalBlock ҟ;
public List<IMyShipDrill>Ҟ=new List<IMyShipDrill>();public IMyShipConnector і;public IMyRadioAntenna ƿ;public List<
IMyBatteryBlock>ҝ=new List<IMyBatteryBlock>();public List<IMyGasTank>Ҝ=new List<IMyGasTank>();public IMyLightingBlock қ;public List<
IMyTerminalBlock>Қ=new List<IMyTerminalBlock>();public void ҙ(){ΰ=new Ҽ(this);ΰ.х=DateTime.Now;}public void Ҙ(){ΰ=new Ҽ(this);ΰ.х=
DateTime.Now;ҩ.LifetimeAcceptedTasks++;ҩ.maxDepth=Variables.Get<float>("depth-limit");ҩ.skipDepth=Variables.Get<float>(
"skip-depth");if(!ӌ()){ΰ.Ҹ();}}public void ҕ(){if(ΰ!=null){ΰ.ӄ();}}public void Ҷ(string[]ͽ){if((ͽ.Length>2)&&(ͽ[2]=="clear"))ҩ.
StaticDockOverride=null;else ҩ.StaticDockOverride=ҟ.WorldMatrix.Translation;}public Vector3D ә(Vector3D ø){if(Ρ.HasValue){return ø-ҫ()*Ρ.
Value;}return ø;}public Vector3D ә(Vector3D ø,Vector3D τ){if(Ρ.HasValue){return ø-τ*Ρ.Value;}return ø;}public bool Ә(bool ӗ){
if(ҩ.StaticDockOverride.HasValue){string Ӗ="command:create-wp:Name=StaticDock,Ng=Forward:"+Ѐ.Ͽ(ҩ.StaticDockOverride.Value)
;if(!WholeAirspaceLocking)Ӡ(LOCK_NAME_GeneralSection);if(Ρ.HasValue){Ӗ=
"command:create-wp:Name=StaticDock.echelon,Ng=Forward:"+Ѐ.Ͽ(ә(ҩ.StaticDockOverride.Value))+":"+Ӗ;}if(ӗ){if(ҩ.getAbovePt.HasValue)Ӧ(
"command:create-wp:Name=StaticDock.getAbovePt,Ng=Forward,SpeedLimit="+Variables.Get<float>("speed-clear")+":"+Ѐ.Ͽ(ә(ҩ.getAbovePt.Value))+":"+Ӗ);else{var ӕ=ҩ.StaticDockOverride.Value;
Vector3D ů;ǃ.TryGetPlanetPosition(out ů);var Ӕ=ӕ-ů;var ӓ=(ҟ.GetPosition()-ů);var җ=Vector3D.Normalize(ӓ);var Ӓ=Ӕ.Length()>ӓ.
Length()?Ӕ:ӓ;var ӑ=ů+җ*(Ӓ.Length()+100f);Ӧ("command:create-wp:Name=StaticDock.approachP,Ng=Forward:"+Ѐ.Ͽ(ӑ)+":"+Ӗ);}}else{Ӧ(Ӗ)
;}return true;}return false;}public void Ӑ(){bool ӏ=Ҫ()==MinerState.ForceFinish;if(ҩ.StaticDockOverride.HasValue){if(Ә(ӏ)
){if(!WholeAirspaceLocking)Ӡ(LOCK_NAME_GeneralSection);if(!ӏ)ū(MinerState.Docking);}}else{if(Ϝ.HasValue){if(!
WholeAirspaceLocking)Ӡ(LOCK_NAME_GeneralSection);ң?.Invoke();Ư.SendUnicastMessage(Ϝ.Value,"apck.docking.request",і.GetPosition());ū(
MinerState.WaitingForDocking);}else{if(!ӏ){ū(MinerState.Docking);Ӧ("command:request-docking");}else{Ӧ(
"[command:create-wp:Name=AutoDock.getAbovePt,Ng=Forward,SpeedLimit="+Variables.Get<float>("speed-clear")+":"+Ѐ.Ͽ(ә(ҩ.getAbovePt.HasValue?ҩ.getAbovePt.Value:(ҟ.GetPosition()+ҟ.WorldMatrix.
Up*50)))+":command:request-docking]");}}}}public void ӎ(){if(і.Status==MyShipConnectorStatus.Connected){ҝ.ForEach(Ď=>Ď.
ChargeMode=ChargeMode.Recharge);Ҝ.ForEach(Ď=>Ď.Stockpile=true);ҩ.lastAPckCommand="";ū(MinerState.Disabled);}else{Ҟ.ForEach(Ӎ=>Ӎ.
Enabled=false);Ү="";ғ.Clear();Ӌ(LOCK_NAME_ForceFinishSection,(Ю)=>{if(ҩ.MinerState==MinerState.ForceFinish||ҩ.MinerState==
MinerState.Docking||і.Status==MyShipConnectorStatus.Connected){ū(MinerState.ForceFinish);Ε(
"Started force-finish callback during docking in progress!");Ӡ(LOCK_NAME_ForceFinishSection);return;}ū(MinerState.ForceFinish);ΰ=ΰ??new Ҽ(this);Ӑ();});}}public bool ӌ(){if(і.
Status==MyShipConnectorStatus.Connected){if(ҩ.getAbovePt.HasValue){ū(MinerState.Docking);return true;}else{if(ί==Role.Agent){Җ
("request-new","");Ғ("",Ю=>{Ю.ū(MinerState.Docking);});return true;}}}return false;}public void Ӌ(string ΐ,Action<β>ţ){if
(ί==Role.Agent){ϭ("miners","common-airspace-ask-for-lock:"+ΐ);Ғ(ΐ,ţ);}else{ţ(this);}}public void Ӡ(string ΐ){if(Θ==ΐ){Θ=
null;if(ί==Role.Agent){ϭ("miners","common-airspace-lock-released:"+ΐ);Ε($"Released lock: {ΐ}");}}else{Ε(
"Tried to release non-owned lock section "+ΐ);}}public Ϥ ӧ;public void Ӧ(string ѝ,Action<ї>ӥ=null){ҩ.lastAPckCommand=ѝ;ё.ы("CommandAutoPillock: "+ѝ);if(ҡ!=null){
if(ӥ!=null){ӥ(ҡ);}else{var Ӥ=ѝ.Split(new[]{"],["},StringSplitOptions.RemoveEmptyEntries).Select(Ū=>Ū.Trim('[',']')).ToList
();foreach(var A in Ӥ){string[]Ϟ=A.Split(new[]{':'},StringSplitOptions.RemoveEmptyEntries);if(Ϟ[0]=="command"){ӧ.ϩ(Ϟ[1],Ϟ
);}}}}else{if(Ư.IsEndpointReachable(Ң.EntityId)){Ư.SendUnicastMessage(Ң.EntityId,"apck.command",ѝ);}else{throw new
Exception($"APck {Ң.EntityId} is not reachable");}}}DateTime ӣ;bool Ӣ(float Ӟ,float ӝ){var ӡ=DateTime.Now;if((ӡ-ӣ).TotalSeconds>
60){ӣ=ӡ;return ӟ(Ӟ,ӝ);}return true;}bool ӟ(float Ӟ,float ӝ){Қ.ForEach(Ç=>Ӄ(Ç,ӊ(Ç),ҳ!=MinerState.ForceFinish));if(Қ.Any(Ď=>
!Ď.IsFunctional)){if(ƿ!=null)ƿ.CustomName=ƿ.CubeGrid.CustomName+"> Damaged. Fix me asap!";Қ.Where(Ď=>!Ď.IsFunctional).
ToList().ForEach(Ď=>ё.ы($"{Ď.CustomName} is damaged or destroyed"));return false;}float Ӝ=0;float ӛ=0;foreach(var Ď in ҝ){ӛ+=Ď
.MaxStoredPower;Ӝ+=Ď.CurrentStoredPower;}double Ӛ=0;foreach(var Ď in Ҝ){Ӛ+=Ď.FilledRatio;}if(Ҝ.Any()&&(Ӛ/Ҝ.Count<ӝ)){if(ƿ
!=null)ƿ.CustomName=$"{ƿ.CubeGrid.CustomName}> Maintenance. Gas level: {Ӛ/Ҝ.Count:f2}/{ӝ:f2}";return false;}else if(Ӝ/ӛ<Ӟ)
{if(ƿ!=null)ƿ.CustomName=$"{ƿ.CubeGrid.CustomName}> Maintenance. Charge level: {Ӝ/ӛ:f2}/{Ӟ:f2}";return false;}else{return
true;}}float ӊ(IMyTerminalBlock Ӊ){IMySlimBlock ҷ=Ӊ.CubeGrid.GetCubeBlock(Ӊ.Position);if(ҷ!=null)return(ҷ.BuildIntegrity-ҷ.
CurrentDamage)/ҷ.MaxIntegrity;else return 1f;}void Ӄ(IMyTerminalBlock ҽ,float ӂ,bool Ӂ){string Ĺ=ҽ.CustomName;if((ӂ<1f)&&(!Ӂ||!ҽ.
IsFunctional)){if(!(ҽ is IMyRadioAntenna)&&!(ҽ is IMyBeacon)){ҽ.SetValue("ShowOnHUD",true);}string Ӏ;if(Ĺ.Contains("||")){string ҿ=
@"(?<=DAMAGED: )(?<label>\d+)(?=%)";System.Text.RegularExpressions.Regex Î=new System.Text.RegularExpressions.Regex(ҿ);Ӏ=Î.Replace(Ĺ,delegate(System.Text.
RegularExpressions.Match Ȥ){return(ӂ*100).ToString("F0");});}else{Ӏ=string.Format("{0} || DAMAGED: {1}%",Ĺ,ӂ.ToString("F0"));Ε(
$"{Ĺ} was damaged. Showing on HUD.");}ҽ.CustomName=Ӏ;}else{Ҿ(ҽ);}}void Ҿ(IMyTerminalBlock ҽ){if(ҽ.CustomName.Contains("||")){string Ĺ=ҽ.CustomName;ҽ.
CustomName=Ĺ.Split('|')[0].Trim();if(!(ҽ is IMyRadioAntenna)&&!(ҽ is IMyBeacon)){ҽ.SetValue("ShowOnHUD",false);}Ε(
$"{ҽ.CustomName} was fixed.");}}public class Ҽ{protected β D;bool Һ(double ҹ){return(!D.ҩ.currentWp.HasValue||(D.ҩ.currentWp.Value-D.ҟ.WorldMatrix.
Translation).Length()<=ҹ);}public Ҽ(β γ){D=γ;}public void Ҹ(){if(D.ί==Role.Agent){D.Җ("request-new","");D.Ғ("",Ю=>{D.Ӌ(
LOCK_NAME_GeneralSection,Ç=>{Ç.ū(MinerState.ChangingShaft);Ç.Ҟ.ForEach(Ų=>Ų.Enabled=false);var у=-15;var ø=Ç.ә(D.ҩ.miningEntryPoint.Value+D.ҫ()*
у);var һ=$"command:create-wp:Name=ChangingShaft,Ng=Forward,UpNormal=1;0;0,"+$"AimNormal={Ѐ.Ͽ(D.ҫ()).Replace(':',';')}"+
$":{Ѐ.Ͽ(ø)}";D.Ӧ(һ);D.ҩ.currentWp=ø;});});}else if(D.ί==Role.Lone){D.ҩ.maxDepth=Variables.Get<float>("depth-limit");D.ҩ.skipDepth=
Variables.Get<float>("skip-depth");D.ū(MinerState.GoingToEntry);D.ҩ.currentWp=D.ҩ.miningEntryPoint;var һ=
$"command:create-wp:Name=drill entry,Ng=Forward,"+$"AimNormal={Ѐ.Ͽ(D.ҫ()).Replace(':',';')}"+$":{Ѐ.Ͽ(D.ҩ.miningEntryPoint.Value)}";D.Ӧ(һ);}}public void ӄ(){if(D.ҩ.
CurrentJobMaxShaftYield<ж+и-з)D.ҩ.CurrentJobMaxShaftYield=ж+и-з;if(Ϛ.ϕ.Ϩ("adaptive-mining")){if(!о.HasValue||((ж+и-з)/D.ҩ.
CurrentJobMaxShaftYield<0.5f)){if(D.ί==Role.Agent){D.Җ("ban-direction",D.ҩ.CurrentShaftId.Value);}else{D.α.ε(D.ҩ.CurrentShaftId.Value);}}}й();о
=null;var у=-15;var ø=D.ҩ.miningEntryPoint.Value+D.ҫ()*у;if(D.ί==Role.Agent){D.Җ("shaft-complete-request-new",D.ҩ.
CurrentShaftId.Value);D.Ғ("",Ю=>{D.Ӌ(LOCK_NAME_GeneralSection,Ç=>{Ç.ū(MinerState.ChangingShaft);Ç.Ҟ.ForEach(Ų=>Ų.Enabled=false);Ç.Ӧ(
"command:create-wp:Name=ChangingShaft,Ng=Forward:"+Ѐ.Ͽ(ø));D.ҩ.currentWp=ø;});});}else if(D.ί==Role.Lone){int ӈ=0;if(D.α.δ(ref D.ҩ.miningEntryPoint,ref D.ҩ.getAbovePt,ref
ӈ)){D.ū(MinerState.ChangingShaft);D.Ҟ.ForEach(Ų=>Ų.Enabled=false);D.ҩ.CurrentShaftId=ӈ;D.Ӧ(
"command:create-wp:Name=ChangingShaft,Ng=Forward:"+Ѐ.Ͽ(ø));D.ҩ.currentWp=ø;}}}public void Ӈ(int Ȕ,Vector3D Ҕ,Vector3D ӆ){D.ҩ.miningEntryPoint=Ҕ;D.ҩ.getAbovePt=ӆ;D.ҩ.
CurrentShaftId=Ȕ;}public void Ӆ(MinerState ƣ){if(ƣ==MinerState.GoingToEntry){if(Һ(0.5f)){D.Ӡ(LOCK_NAME_GeneralSection);D.Ҟ.ForEach(Ų=>
Ų.Enabled=true);D.ū(MinerState.Drilling);D.Ӧ("command:create-wp:Name=drill,Ng=Forward,PosDirectionOverride=Forward"+
",AimNormal="+Ѐ.Ͽ(D.ҫ()).Replace(':',';')+",UpNormal=1;0;0,SpeedLimit="+Variables.Get<float>("speed-drill")+":0:0:0");}}if(ƣ==
MinerState.Drilling){р=(float)(D.ҟ.WorldMatrix.Translation-D.ҩ.miningEntryPoint.Value).Length();ё.ѓ(
$"Depth: current: {р:f1} skip: {D.ҩ.skipDepth:f1}");if(D.ҩ.maxDepth.HasValue&&(р>D.ҩ.maxDepth.Value)||!D.Ӣ(Variables.Get<float>("battery-low-factor"),Variables.Get<float>
("gas-low-factor"))){ф();}if((!D.ҩ.skipDepth.HasValue)||(р>D.ҩ.skipDepth)){D.Ҟ.ForEach(Ų=>Ų.UseConveyorSystem=true);if(е(
)){о=Math.Max(р,о??0);if((!н.HasValue)||(н>р))н=р;if((!м.HasValue)||(м<р))м=р;if(Ϛ.ϕ.Ϩ("adaptive-mining")){D.ҩ.skipDepth=
н.Value-2f;D.ҩ.maxDepth=м.Value+2f;}}else{if(о.HasValue&&(р-о>2)){ф();}}if(Ј()){ф();}}else{D.Ҟ.ForEach(Ų=>Ų.
UseConveyorSystem=false);}}if((ƣ==MinerState.GettingOutTheShaft)||(ƣ==MinerState.WaitingForLockInShaft)){if(Һ(0.5f)){if(Ј()||!D.ӟ(
Variables.Get<float>("battery-low-factor"),Variables.Get<float>("gas-low-factor"))){D.Ӌ(LOCK_NAME_GeneralSection,Ю=>{Ю.ū(
MinerState.GoingToUnload);Ю.Ҟ.ForEach(Ų=>Ų.Enabled=false);var ø=D.ә(D.ҩ.getAbovePt.Value);Ю.Ӧ(
"command:create-wp:Name=GoingToUnload,Ng=Forward:"+Ѐ.Ͽ(ø));D.ҩ.currentWp=ø;});}else{ӄ();}}}if(ƣ==MinerState.ChangingShaft){if(Һ(0.5f)){var у=-15;var ø=D.ҩ.
miningEntryPoint.Value+D.ҫ()*у;D.ә(ø);D.Ӧ("command:create-wp:Name=GoingToEntry (ChangingShaft),Ng=Forward:"+Ѐ.Ͽ(ø));D.ҩ.currentWp=ø;D.ū(
MinerState.ReturningToShaft);}}if(ƣ==MinerState.ReturningToShaft){if(Һ(1)){D.Ӌ(LOCK_NAME_GeneralSection,Ю=>{Ю.ū(MinerState.
GoingToEntry);D.Ҟ.ForEach(Ų=>Ų.Enabled=true);var Ϊ=$"command:create-wp:Name=drill entry,Ng=Forward,UpNormal=1;0;0,AimNormal="+
$"{Ѐ.Ͽ(D.ҫ()).Replace(':',';')}:";double á;if(Ϛ.ϕ.Ϩ("adjust-entry-by-elevation")&&D.ǃ.TryGetPlanetElevation(MyPlanetElevation.Surface,out á)){Vector3D ů;
D.ǃ.TryGetPlanetPosition(out ů);var җ=Vector3D.Normalize(D.ҩ.miningEntryPoint.Value-ů);var ш=(D.ҟ.WorldMatrix.Translation
-ů).Length()-á+5f;var Џ=ů+җ*ш;Ю.Ӧ(Ϊ+Ѐ.Ͽ(Џ));D.ҩ.currentWp=Џ;}else{Ю.Ӧ(Ϊ+Ѐ.Ͽ(D.ҩ.miningEntryPoint.Value));D.ҩ.currentWp=D.
ҩ.miningEntryPoint;}});}}if(ƣ==MinerState.GoingToUnload){if(Һ(0.5f)){D.Ӑ();}}if(ƣ==MinerState.WaitingForDocking){var в=D.
Ҩ("docking");if(в.ł.HasValue){if(D.ҳ==MinerState.ForceFinish){Vector3D б;if(D.ҩ.getAbovePt.HasValue){б=D.ә(D.ҩ.getAbovePt
.Value);}else{var а=в.ł.Value-D.і.GetPosition();var ƀ=в.Ŀ.Value.Backward;var Я=Vector3D.ProjectOnVector(ref а,ref ƀ);б=D.
ә(D.і.GetPosition()+Я,ƀ);}D.Ӧ("command:create-wp:Name=ForceFinish.getAbovePt,SpeedLimit="+Variables.Get<float>(
"speed-clear")+",Ng=Forward:"+Ѐ.Ͽ(б)+":command:create-wp:Name=ForceFinish.dock-echelon,Ng=Forward,TransformChannel=docking:"+Ѐ.Ͽ(
Vector3D.Transform(D.ә(в.ł.Value,в.Ŀ.Value.Backward)-в.Ŀ.Value.Backward*Variables.Get<float>("getAbove-altitude"),MatrixD.Invert
(в.Ŀ.Value)))+":command:pillock-mode:DockingFinal");D.ū(MinerState.ForceFinish);}else{D.Ӧ(
"command:create-wp:Name=DynamicDock.echelon,Ng=Forward,AimNormal="+Ѐ.Ͽ(D.ҫ()).Replace(':',';')+",TransformChannel=docking:"+Ѐ.Ͽ(Vector3D.Transform(D.ә(в.ł.Value,в.Ŀ.Value.Backward)-в.Ŀ.
Value.Backward*Variables.Get<float>("getAbove-altitude"),MatrixD.Invert(в.Ŀ.Value)))+":command:pillock-mode:DockingFinal");D.
ū(MinerState.Docking);}}}if(ƣ==MinerState.Docking){if(D.і.Status==MyShipConnectorStatus.Connected){if(!D.Ҭ){D.Ҭ=true;ё.ы(
"Regular docking handled");D.Ӧ("command:pillock-mode:Disabled");D.ǃ.DampenersOverride=false;D.ҝ.ForEach(Ď=>Ď.ChargeMode=ChargeMode.Recharge);D.і.
OtherConnector.CustomData="";D.ң?.Invoke();D.Ҝ.ForEach(Ď=>Ď.Stockpile=true);if(D.Θ==LOCK_NAME_GeneralSection)D.Ӡ(
LOCK_NAME_GeneralSection);}ё.ѓ("Docking: Connected");if(!Э()){ё.ѓ("Docking: still have items");}else{if(D.ӟ(Variables.Get<float>(
"battery-low-factor"),Variables.Get<float>("gas-low-factor"))){D.Ӌ(LOCK_NAME_GeneralSection,Ю=>{D.ҝ.ForEach(Ď=>Ď.ChargeMode=ChargeMode.Auto)
;D.Ҝ.ForEach(Ď=>Ď.Stockpile=false);к();Ѕ(D.і.OtherConnector);D.і.Disconnect();D.ū(MinerState.ReturningToShaft);});}else{D
.ū(MinerState.Maintenance);D.ҩ.LifetimeWentToMaintenance++;Ѧ.ϕ.ѥ(10000).ќ(()=>D.Ҫ()==MinerState.Maintenance).ў(()=>{if(D.
ӟ(Variables.Get<float>("battery-full-factor"),0.99f)){D.ū(MinerState.Docking);}});}}}else{if(D.Ҭ)D.Ҭ=false;if(D.ҩ.
StaticDockOverride.HasValue)D.і.Connect();}}if(ƣ==MinerState.Maintenance){if((D.ҳ!=MinerState.Docking)&&(D.і.Status==MyShipConnectorStatus
.Connected)){D.Ӧ("command:pillock-mode:Disabled");Ѧ.ϕ.ѥ(10000).ќ(()=>D.Ҫ()==MinerState.Maintenance).ў(()=>{if(D.ӟ(
Variables.Get<float>("battery-full-factor"),0.99f)){D.ū(MinerState.Docking);}});}}if(ƣ==MinerState.ForceFinish){if(D.і.Status==
MyShipConnectorStatus.Connected){if(!D.Ҭ){D.Ҭ=true;ё.ы("ForceFinish docking handled");D.Ӧ("command:pillock-mode:Disabled");D.ǃ.
DampenersOverride=false;D.ҝ.ForEach(Ď=>Ď.ChargeMode=ChargeMode.Recharge);D.і.OtherConnector.CustomData="";D.ң?.Invoke();D.Ҝ.ForEach(Ď=>Ď.
Stockpile=true);D.Θ=LOCK_NAME_ForceFinishSection;D.Ӡ(LOCK_NAME_ForceFinishSection);D.Θ=LOCK_NAME_GeneralSection;D.Ӡ(
LOCK_NAME_GeneralSection);}if(!Э()){ё.ѓ("ForceFinish: still have items");}else{D.ū(MinerState.Disabled);к();D.ҩ.LifetimeOperationTime+=(int)(
DateTime.Now-х).TotalSeconds;D.Ǯ.Save();D.ΰ=null;}}else{if(D.Ҭ)D.Ҭ=false;if(D.ҩ.StaticDockOverride.HasValue)D.і.Connect();}}}
bool Э(){var Ь=new List<IMyCargoContainer>();D.ơ.GetBlocksOfType(Ь,Ď=>Ď.IsSameConstructAs(D.і.OtherConnector)&&Ď.
HasInventory&&Ď.IsFunctional&&(Ď is IMyCargoContainer));var Ы=D.Ҡ.Select(D=>D.GetInventory()).Where(A=>A.ItemCount>0);if(Ы.Any()){ё.
ѓ("Docking: still have items");foreach(var Ъ in Ы){var Ч=new List<MyInventoryItem>();Ъ.GetItems(Ч);for(int ƀ=0;ƀ<Ч.Count;
ƀ++){var Щ=Ч[ƀ];IMyInventory Ш;var ȣ=Variables.Get<string>("preferred-container");if(!string.IsNullOrEmpty(ȣ))Ш=Ь.Where(Ç
=>Ç.CustomName.Contains(ȣ)).Select(D=>D.GetInventory()).FirstOrDefault();else Ш=Ь.Select(D=>D.GetInventory()).Where(A=>A.
CanItemsBeAdded((MyFixedPoint)(1f),Щ.Type)).OrderBy(A=>(float)A.CurrentVolume).FirstOrDefault();if(Ш!=null){if(!Ъ.TransferItemTo(Ш,Ч[ƀ]
)){ё.ѓ("Docking: failing to transfer from "+(Ъ.Owner as IMyTerminalBlock).CustomName+" to "+(Ш.Owner as IMyTerminalBlock)
.CustomName);}}}}return false;}return true;}void ф(){р=0;if(D.ί==Role.Agent){D.ū(MinerState.WaitingForLockInShaft);var у=
Math.Min(8,(D.ҟ.WorldMatrix.Translation-D.ҩ.miningEntryPoint.Value).Length());var ø=D.ҩ.miningEntryPoint.Value+D.ҫ()*у;D.Ӧ(
"command:create-wp:Name=WaitingForLockInShaft,Ng=Forward"+",AimNormal="+Ѐ.Ͽ(D.ҫ()).Replace(':',';')+",UpNormal=1;0;0,SpeedLimit="+Variables.Get<float>("speed-clear")+":"+Ѐ.Ͽ(ø))
;D.ҩ.currentWp=ø;}else if(D.ί==Role.Lone){D.ū(MinerState.GettingOutTheShaft);D.Ӧ(
"command:create-wp:Name=GettingOutTheShaft,Ng=Forward,UpNormal=1;0;0,SpeedLimit="+Variables.Get<float>("speed-clear")+":"+Ѐ.Ͽ(D.ҩ.miningEntryPoint.Value));D.ҩ.currentWp=D.ҩ.miningEntryPoint;}}public
void т(ɉ с,MinerState ƣ){var Ď=ImmutableArray.CreateBuilder<MyTuple<string,string>>(10);Ď.Add(new MyTuple<string,string>(
"State",ƣ.ToString()));Ď.Add(new MyTuple<string,string>("Adaptive\nmode",Ϛ.ϕ.Ϩ("adaptive-mining")?"Y":"N"));Ď.Add(new MyTuple<
string,string>("Session\nore mined",п.ToString("f2")));Ď.Add(new MyTuple<string,string>("Last found\nore depth",(о??0f).
ToString("f2")));Ď.Add(new MyTuple<string,string>("Cargo\nfullness",Њ.ToString("f2")));Ď.Add(new MyTuple<string,string>(
"Current\ndepth",р.ToString("f2")));Ď.Add(new MyTuple<string,string>("Lock\nrequested",D.Ү));Ď.Add(new MyTuple<string,string>(
"Lock\nowned",D.Θ));с.Ʌ=Ď.ToImmutableArray();}StringBuilder ˢ=new StringBuilder();public override string ToString(){ˢ.Clear();ˢ.
AppendFormat("session uptime: {0}\n",(х==default(DateTime)?"-":(DateTime.Now-х).ToString()));ˢ.AppendFormat(
"session ore mass: {0}\n",п);ˢ.AppendFormat("cargoFullness: {0:f2}\n",Њ);ˢ.AppendFormat("cargoMass: {0:f2}\n",Љ);ˢ.AppendFormat(
"cargoYield: {0:f2}\n",ж);ˢ.AppendFormat("lastFoundOreDepth: {0}\n",о.HasValue?о.Value.ToString("f2"):"-");ˢ.AppendFormat(
"minFoundOreDepth: {0}\n",н.HasValue?н.Value.ToString("f2"):"-");ˢ.AppendFormat("maxFoundOreDepth: {0}\n",м.HasValue?м.Value.ToString("f2"):"-");
ˢ.AppendFormat("shaft id: {0}\n",D.ҩ.CurrentShaftId??-1);return ˢ.ToString();}float р;public float п;public DateTime х;
float?о;float?н{get{return D.ҩ.minFoundOreDepth;}set{D.ҩ.minFoundOreDepth=value;}}float?м{get{return D.ҩ.maxFoundOreDepth;}
set{D.ҩ.maxFoundOreDepth=value;}}public float л(){return ж+и-з;}void к(){п+=Љ;D.ҩ.LifetimeOreAmount+=Љ;D.ҩ.LifetimeYield+=ж
;и+=ж-з;з=0;ж=0;}void й(){з=ж;и=0;}float и=0;float з=0;float ж=0;bool е(){float д=0;for(int A=0;A<D.Ҡ.Count;A++){var ĭ=D.
Ҡ[A].GetInventory(0);if(ĭ==null)continue;List<MyInventoryItem>Ч=new List<MyInventoryItem>();ĭ.GetItems(Ч);Ч.Where(Ц=>Ц.
Type.ToString().Contains("Ore")&&!Ц.Type.ToString().Contains("Stone")).ToList().ForEach(Ç=>д+=(float)Ç.Amount);}bool Ћ=false
;if((ж>0)&&(д>ж)){Ћ=true;}ж=д;return Ћ;}float Њ;float Љ;bool Ј(){float Ї=0;float І=0;Љ=0;for(int A=0;A<D.Ҡ.Count;A++){var
ĭ=D.Ҡ[A].GetInventory(0);if(ĭ==null)continue;Ї+=(float)ĭ.MaxVolume;І+=(float)ĭ.CurrentVolume;Љ+=(float)ĭ.CurrentMass;}Њ=І
/Ї;return Њ>=Variables.Get<float>("cargo-full-factor");}void Ѕ(IMyShipConnector Є){string Ѓ=
"command:create-wp:Name=drill getAbovePt,Ng=Forward,AimNormal="+Ѐ.Ͽ(D.ҫ()).Replace(':',';')+":"+Ѐ.Ͽ(D.ә(D.ҩ.getAbovePt.Value));var Ќ=D.ә(Є.WorldMatrix.Translation,Є.WorldMatrix.
Backward)-Є.WorldMatrix.Backward*Variables.Get<float>("getAbove-altitude");var Ђ=
"[command:pillock-mode:Disabled],[command:create-wp:Name=Dock.Echelon,Ng=Forward:"+Ѐ.Ͽ(Ќ)+":"+Ѓ+"]";D.Ӧ(Ђ);D.ҩ.currentWp=D.ә(D.ҩ.getAbovePt.Value);}}}static class Ѐ{public static string Ͽ(params
Vector3D[]Ͼ){return string.Join(":",Ͼ.Select(Æ=>string.Format("{0}:{1}:{2}",Æ.X,Æ.Y,Æ.Z)));}public static string Ͻ(MatrixD ϼ){
StringBuilder ˢ=new StringBuilder();for(int A=0;A<4;A++){for(int U=0;U<4;U++){ˢ.Append(ϼ[A,U]+":");}}return ˢ.ToString().TrimEnd(':')
;}public static Vector3D ϻ(MatrixD Ϻ,Vector3D Ё,BoundingSphereD Ў){RayD Î=new RayD(Ϻ.Translation,Vector3D.Normalize(Ё-Ϻ.
Translation));double?Х=Î.Intersects(Ў);if(Х.HasValue){var У=Vector3D.Normalize(Ў.Center-Ϻ.Translation);if(Ў.Contains(Ϻ.Translation)
==ContainmentType.Contains)return Ў.Center-У*Ў.Radius;var Т=Vector3D.Cross(Î.Direction,У);Vector3D С;if(Т.Length()<double.
Epsilon)У.CalculatePerpendicularVector(out С);else С=Vector3D.Cross(Т,-У);return Ў.Center+Vector3D.Normalize(С)*Ў.Radius;}
return Ё;}public static Vector3D Р(Vector3D П,MatrixD О,MatrixD Н,Vector3D М,ref Vector3D Л){var Ā=О.Up;var К=Vector3D.
ProjectOnPlane(ref П,ref Ā);var Ф=-(float)Math.Atan2(Vector3D.Dot(Vector3D.Cross(О.Forward,К),Ā),Vector3D.Dot(О.Forward,К));Ā=О.Right;
К=Vector3D.ProjectOnPlane(ref П,ref Ā);var Й=-(float)Math.Atan2(Vector3D.Dot(Vector3D.Cross(О.Forward,К),Ā),Vector3D.Dot(
О.Forward,К));float И=0;if((М!=Vector3D.Zero)&&(Math.Abs(Ф)<.05f)&&(Math.Abs(Й)<.05f)){Ā=О.Forward;К=Vector3D.
ProjectOnPlane(ref М,ref Ā);И=-(float)Math.Atan2(Vector3D.Dot(Vector3D.Cross(О.Down,К),Ā),Vector3D.Dot(О.Up,К));}var З=new Vector3D(Й,
Ф,И*Variables.Get<float>("roll-power-factor"));Л=new Vector3D(Math.Abs(З.X),Math.Abs(З.Y),Math.Abs(З.Z));var Ж=Vector3D.
TransformNormal(З,О);var ė=Vector3D.TransformNormal(Ж,MatrixD.Transpose(Н));ė.X*=-1;return ė;}public static void Е(IMyGyro Д,Vector3 Г,
Vector3D В){float Б=Г.Y;float А=Г.X;float ɘ=Г.Z;var Ѝ=IsLargeGrid?30:60;var ц=new Vector3D(1.92f,1.92f,1.92f);Func<double,double
,double,double>є=(Ç,Æ,ė)=>{var ѵ=Math.Abs(Ç);double Î;if(ѵ>(Æ*Æ*1.7)/(2*ė))Î=Ѝ*Math.Sign(Ç)*Math.Max(Math.Min(ѵ,1),0.002)
;else{Î=-Ѝ*Math.Sign(Ç)*Math.Max(Math.Min(ѵ,1),0.002);}return Î*0.6;};var Ѵ=(float)є(Б,В.Y,ц.Y);var ѳ=(float)є(А,В.X,ц.X)
;var Ѳ=(float)є(ɘ,В.Z,ц.Z);Д.SetValue("Pitch",ѳ);Д.SetValue("Yaw",Ѵ);Д.SetValue("Roll",Ѳ);}public static void Į(IMyGyro Д
,Vector3 Г,Vector3D ѱ,Vector3D В){if(Variables.Get<bool>("amp")){var Ѱ=5f;var Ѯ=2f;Func<double,double,double>ѭ=(Ç,Ų)=>Ç*(
Math.Exp(-Ų*Ѯ)+0.8)*Ѱ/2;ѱ/=Math.PI/180f;if((ѱ.X<2)&&(Г.X>0.017))Г.X=(float)ѭ(Г.X,ѱ.X);if((ѱ.Y<2)&&(Г.Y>0.017))Г.Y=(float)ѭ(Г
.Y,ѱ.Y);if((ѱ.Z<2)&&(Г.Z>0.017))Г.Z=(float)ѭ(Г.Z,ѱ.Z);}Е(Д,Г,В);}public static Vector3D Ѭ(Vector3D ѫ,Vector3D Ѫ,Vector3D
ĉ,Vector3D þ,Vector3D ѩ,bool Ѩ){double ѯ=Vector3D.Dot(Vector3D.Normalize(ĉ-ѫ),ѩ);if(ѯ<30)ѯ=30;return Ѭ(ѫ,Ѫ,ĉ,þ,ѯ,Ѩ);}
public static Vector3D Ѭ(Vector3D ѽ,Vector3D Ҏ,Vector3D ĉ,Vector3D þ,double ѯ,bool Ѩ){double ҍ=Vector3D.Distance(ѽ,ĉ);Vector3D
Ҍ=ĉ-ѽ;Vector3D ҋ=Vector3D.Normalize(Ҍ);Vector3D Ҋ=ĉ;Vector3D ҁ;if(Ѩ){var Ҁ=Vector3D.Reject(Ҏ,ҋ);þ-=Ҁ;}if(þ.Length()>float
.Epsilon){ҁ=Vector3D.Normalize(þ);var ѿ=Math.PI-Math.Acos(Vector3D.Dot(ҋ,ҁ));var ˤ=(þ.Length()*Math.Sin(ѿ))/ѯ;if(Math.Abs
(ˤ)<=1){var Ѿ=Math.Asin(ˤ);var Ū=ҍ*Math.Sin(Ѿ)/Math.Sin(ѿ+Ѿ);Ҋ=ĉ+ҁ*Ū;}}return Ҋ;}public static string Ѽ(string Ĺ,Vector3D
ī,Color D){return$"GPS:{Ĺ}:{ī.X}:{ī.Y}:{ī.Z}:#{D.R:X02}{D.G:X02}{D.B:X02}:";}}StringBuilder ѻ=new StringBuilder();void Ѻ(
string ѹ){if(Ѹ!=null){ѻ.AppendLine(ѹ);}}IMyTextSurface Ѹ;IMyShipController ѷ;void Ѷ(){if(ѻ.Length>0){var Ū=ѻ.ToString();ѻ.Clear(
);Ѹ?.WriteText(Ū);}}string ѧ(float ϣ,string ч=""){string ђ;if(Math.Abs(ϣ)>=1000000){if(!string.IsNullOrEmpty(ч))ђ=string.
Format("{0:0.##} M{1}",ϣ/1000000,ч);else ђ=string.Format("{0:0.##}M",ϣ/1000000);}else if(Math.Abs(ϣ)>=1000){if(!string.
IsNullOrEmpty(ч))ђ=string.Format("{0:0.##} k{1}",ϣ/1000,ч);else ђ=string.Format("{0:0.##}k",ϣ/1000);}else{if(!string.IsNullOrEmpty(ч)
)ђ=string.Format("{0:0.##} {1}",ϣ,ч);else ђ=string.Format("{0:0.##}",ϣ);}return ђ;}static class ё{static string ѐ="";
static Action<string>ÿ;static IMyTextSurface ī;static IMyTextSurface я;public static double Ƃ;public static void ʆ(Action<
string>ñ,IMyGridTerminalSystem Ĭ,IMyProgrammableBlock Ɛ){ÿ=ñ;ī=Ɛ.GetSurface(0);ī.ContentType=ContentType.TEXT_AND_IMAGE;ī.
WriteText("");}public static void ѓ(string Ū){if((ѐ=="")||(Ū.Contains(ѐ)))ÿ(Ū);}static string ю="";public static void э(string Ū)
{ю+=Ū+"\n";}static List<string>ь=new List<string>();public static void ы(string Ū){ī.WriteText($"{Ƃ:f2}: {Ū}\n",true);if(
я!=null){ь.Add(Ū);}}public static void ъ(){я?.WriteText("");ь.Clear();}public static void щ(IMyTextSurface Ū){я=Ū;}public
static void ϝ(){if(!string.IsNullOrEmpty(ю)){var ш=ʇ.Ƙ.Where(Ç=>Ç.IsUnderControl).FirstOrDefault()as IMyTextSurfaceProvider;if
((ш!=null)&&(ш.SurfaceCount>0))ш.GetSurface(0).WriteText(ю);ю="";}if(ь.Any()){if(я!=null){ь.Reverse();var B=string.Join(
"\n",ь)+"\n"+я.GetText();var ě=Variables.Get<int>("logger-char-limit");if(B.Length>ě)B=B.Substring(0,ě-1);я.WriteText(
$"{Ƃ:f2}: {B}");}ь.Clear();}}}class Ѧ{static Ѧ Ϙ=new Ѧ();Ѧ(){}public static Ѧ ϕ{get{Ϙ.Ѡ=0;Ϙ.ћ=null;return Ϙ;}}class Ѥ{public DateTime
ѣ;public Action Ѣ;public Func<bool>ћ;public long ѡ;}Queue<Ѥ>ģ=new Queue<Ѥ>();long Ѡ;Func<bool>ћ;public Ѧ ѥ(int џ){this.Ѡ
+=џ;return this;}public Ѧ ў(Action ѝ){ģ.Enqueue(new Ѥ{ѣ=DateTime.Now.AddMilliseconds(Ѡ),Ѣ=ѝ,ћ=ћ,ѡ=Ѡ});return this;}public
Ѧ ќ(Func<bool>ћ){this.ћ=ћ;return this;}public void њ(){if(ģ.Count>0){ё.ѓ("Scheduled actions count:"+ģ.Count);var D=ģ.Peek
();if(D.ѣ<DateTime.Now){if(D.ћ!=null){if(D.ћ.Invoke()){D.Ѣ.Invoke();D.ѣ=DateTime.Now.AddMilliseconds(D.ѡ);}else{ģ.Dequeue
();}}else{D.Ѣ.Invoke();ģ.Dequeue();}}}}public void љ(){ģ.Clear();Ѡ=0;ћ=null;}}ї ј;class ї{public IMyShipConnector і;
public List<IMyWarhead>ѕ;IMyRadioAntenna ƿ;ź Ͳ;public Ǡ Ə;public Func<string,Ň>ĝ;public IMyGyro Ǝ;public IMyGridTerminalSystem
ƍ;public IMyIntergridCommunicationSystem ƌ;public IMyRemoteControl Ƌ;public Ʃ Ɗ;public Ƭ Ɖ;public IMyProgrammableBlock ƈ;
public IMyProgrammableBlock Ƈ;HashSet<IMyTerminalBlock>Ɔ=new HashSet<IMyTerminalBlock>();Ƃ ƅ<Ƃ>(string Ĺ,List<IMyTerminalBlock
>Ɓ,bool Ƅ=false)where Ƃ:class,IMyTerminalBlock{Ƃ Î;ё.ѓ("Looking for "+Ĺ);var ſ=Ɓ.Where(Ď=>Ď is Ƃ&&Ď.CustomName.Contains(Ĺ
)).Cast<Ƃ>().ToList();Î=Ƅ?ſ.Single():ſ.FirstOrDefault();if(Î!=null)Ɔ.Add(Î);return Î;}List<Ƃ>ƃ<Ƃ>(List<IMyTerminalBlock>Ɓ
,string ƀ=null)where Ƃ:class,IMyTerminalBlock{var ſ=Ɓ.Where(Ď=>Ď is Ƃ&&((ƀ==null)||(Ď.CustomName==ƀ))).Cast<Ƃ>().ToList()
;foreach(var Ď in ſ)Ɔ.Add(Ď);return ſ;}public ї(IMyProgrammableBlock Ɛ,PersistentState ƙ,IMyGridTerminalSystem ơ,
IMyIntergridCommunicationSystem Ơ,Func<string,Ň>Ɵ){ƍ=ơ;ĝ=Ɵ;ƌ=Ơ;Func<IMyTerminalBlock,bool>ſ=Ď=>Ď.IsSameConstructAs(Ɛ);var ƞ=new List<IMyTerminalBlock>(
);ơ.GetBlocks(ƞ);ƞ=ƞ.Where(Ď=>ſ(Ď)).ToList();Ɲ(ƞ);}public void Ɲ(List<IMyTerminalBlock>Ɯ){var ſ=Ɯ;ё.ы("subset: "+Ɯ.Count)
;ƈ=ƅ<IMyProgrammableBlock>("a-thrust-provider",ſ);var ƛ=ƃ<IMyMotorStator>(ſ);var ƚ=new List<IMyProgrammableBlock>();ƍ.
GetBlocksOfType(ƚ,U=>ƛ.Any(Ç=>(Ç.Top!=null)&&Ç.Top.CubeGrid==U.CubeGrid));Ƈ=ƅ<IMyProgrammableBlock>("a-tgp",ſ)??ƚ.FirstOrDefault(Ç=>Ç.
CustomName.Contains("a-tgp"));Ǝ=ƅ<IMyGyro>(ForwardGyroTag,ſ,true);var Ƙ=ƃ<IMyShipController>(ſ);ʇ.ʆ(Ƙ);ƿ=ƃ<IMyRadioAntenna>(ſ).
FirstOrDefault();і=ƃ<IMyShipConnector>(ſ).First();ѕ=ƃ<IMyWarhead>(ſ);Ƌ=ƃ<IMyRemoteControl>(ſ).First();Ƌ.CustomData="";var Ɨ=ƃ<
IMyTimerBlock>(ſ);Ɖ=new Ƭ(Ɨ);Ɣ=new List<IMyTerminalBlock>();Ɣ.AddRange(ƃ<IMyThrust>(ſ));Ɣ.AddRange(ƃ<IMyArtificialMassBlock>(ſ));
string Ɩ=Variables.Get<string>("ggen-tag");if(!string.IsNullOrEmpty(Ɩ)){var Ĭ=new List<IMyGravityGenerator>();var ƕ=ƍ.
GetBlockGroupWithName(Ɩ);if(ƕ!=null)ƕ.GetBlocksOfType(Ĭ,Ď=>ſ.Contains(Ď));foreach(var Ď in Ĭ)Ɔ.Add(Ď);Ɣ.AddRange(Ĭ);}else Ɣ.AddRange(ƃ<
IMyGravityGenerator>(ſ));Ɗ=new Ʃ(Ƌ,Ɖ,ƌ,ƈ,Ǝ,ƿ,Ƒ,this,Ɣ.Count>5);Ͳ=new ź(this,ĝ);ū(ApckState.Standby);Ɗ.ū(Ʃ.ƨ.ƥ);}List<IMyTerminalBlock>Ɣ;Ŏ Ɠ
;int ƒ;public Ŏ Ƒ(){if(Ɠ==null)Ɠ=new Ŏ(Ǝ,Ɣ);else if((ĳ!=ƒ)&&(ĳ%60==0)){ƒ=ĳ;if(Ɣ.Any(Ç=>!Ç.IsFunctional)){Ɣ.RemoveAll(Ç=>!
Ç.IsFunctional);Ɠ=new Ŏ(Ǝ,Ɣ);}}if(Ɣ.Any(Ç=>Ç is IMyThrust&&(Ç as IMyThrust)?.MaxEffectiveThrust!=(Ç as IMyThrust)?.
MaxThrust))Ɠ.Ĕ();return Ɠ;}public Vector3D?Ű;public Vector3D?ů;public bool Ů(){if(Ɗ.ƴ!=null){if(ů==null){Vector3D à;if(Ƌ.
TryGetPlanetPosition(out à)){ů=à;return true;}}return ů.HasValue;}return false;}public void ŭ(string Ŭ){ApckState Ū;if(Enum.TryParse(Ŭ,out Ū
)){ū(Ū);}}public void ū(ApckState Ū){if(Ͳ.ŭ(Ū)){Ə=Ͳ.Ǒ();if(ƿ!=null)ƿ.CustomName=
$"{Ǝ.CubeGrid.CustomName}> {Ͳ.Ǎ().ǉ} / {š?.Value?.ń}";}}public void ũ(ApckState Ŧ,Ǡ Ď){Ͳ.ǒ(Ŧ,Ď);}public Ǡ Ũ(ApckState Ŧ){return Ͳ.ǎ(Ŧ).ƶ;}public void ť(ʃ B){ё.ы("CreateWP "+
B.ń);ž(B);}public void Ť(int ĳ,Action<string>ÿ){this.ĳ=ĳ;ŧ();var ţ=š?.Value;Ǡ å;if((ţ!=null)&&(Ͳ.Ǎ().ǉ==ţ.ʖ))å=ţ.ƶ??Ũ(ţ.ʖ
);else å=Ə;Ɗ.ç(ĳ,ÿ,å);}LinkedList<ʃ>Ţ=new LinkedList<ʃ>();LinkedListNode<ʃ>š;int ĳ;void ŧ(){if(š!=null){var B=š.Value;if(
B.ɮ(ĳ,Ɗ)){ё.ы($"TFin {B.ń}");ż();}}}public ʃ ŵ(){return š?.Value;}public void ž(ʃ B){Ţ.AddFirst(B);ё.ы(
$"Added {B.ń}, total: {Ţ.Count}");š=Ţ.First;if(š.Next==null)š.Value.ʓ=Ͳ.Ǎ().ǉ;B.ʆ(Ɗ,ĳ);ū(B.ʖ);}public void ż(){var Ż=š;var D=Ż.Value;D.ʕ?.Invoke();if(Ż.
Next!=null){D=Ż.Next.Value;š=Ż.Next;D.ʆ(Ɗ,ĳ);Ţ.Remove(Ż);}else{š=null;Ţ.Clear();ū(Ż.Value.ʓ);}}}class ź{ї Ź;Dictionary<
ApckState,Ǌ>Ÿ=new Dictionary<ApckState,Ǌ>();public ź(ї ŷ,Func<string,Ň>Ï){Ź=ŷ;var Ŷ=Ź.Ɗ;var Ž=new Ǡ{ń="Default"};foreach(var Ū in
Enum.GetValues(typeof(ApckState))){Ÿ.Add((ApckState)Ū,new Ǌ((ApckState)Ū,Ž));}Ÿ[ApckState.Standby].ƶ=new Ǡ{ń="Standby"};ǌ=Ÿ[
ApckState.Standby];Ÿ[ApckState.Formation].ƶ=new Ǡ{ń="follow formation",ǟ=false,Ǉ=()=>Ï("wingman"),Ǚ=(ų)=>Ŷ.í.GetPosition()+Ï(
"wingman").Ŀ.Value.Forward*5000,Ǟ=ī=>{var Ŵ=new BoundingSphereD(Ï("wingman").Ŀ.Value.Translation,30);return Ѐ.ϻ(Ŷ.í.WorldMatrix,ī
,Ŵ);},Ǘ=()=>Ŷ.í.GetPosition()};Ÿ[ApckState.Brake].ƶ=new Ǡ{ń="reverse",Ǔ=true,Ǟ=ų=>Ŷ.Ñ(-150),Ǚ=(ų)=>Ŷ.Ñ(1),ǔ=true};Ÿ[
ApckState.DockingAwait].ƶ=new Ǡ{ń="awaiting docking",ǟ=false,Ǔ=true,Ǉ=()=>Ï("wingman"),Ǚ=ų=>Ŷ.í.GetPosition()+Ŷ.í.WorldMatrix.
Forward,Ǟ=ų=>Ï("wingman").ł.HasValue?Ï("wingman").ł.Value:Ŷ.í.GetPosition(),ǜ=(Ų,ű,D,Û,ě)=>{if(Ï("docking").ł.HasValue&&(Ź.і!=
null)){ě.ū(ApckState.DockingFinal);}}};Ÿ[ApckState.DockingFinal].ƶ=new Ǡ{Ǚ=ų=>Ź.і.GetPosition()-Ï("docking").Ŀ.Value.Forward
*10000,Ǟ=ī=>ī+Ï("docking").Ŀ.Value.Forward*(IsLargeGrid?1.25f:0.5f),ǘ=()=>Ź.і.WorldMatrix,Ǘ=()=>Ź.і.GetPosition(),Ǉ=()=>Ï
("docking"),ǟ=false,Ǜ=()=>Ŷ.Ł,ǜ=(Ų,ű,D,Û,ě)=>{if((Ų<20)&&(D.ƹ.Length()<0.8)&&(Ź.і!=null)){Ź.і.Connect();if(Ź.і.Status==
MyShipConnectorStatus.Connected){ě.ū(ApckState.Inert);Ź.і.OtherConnector.CustomData="";D.Ʊ.DampenersOverride=false;}}}};Ÿ[ApckState.Inert].ǐ=
Ū=>ŷ.Ɗ.ū(Ʃ.ƨ.Ʀ);Ÿ[ApckState.Inert].ǈ=Ū=>ŷ.Ɗ.ū(Ʃ.ƨ.ƥ);}public void ǒ(ApckState Ŧ,Ǡ å){Ÿ[Ŧ].ƶ=å;}public Ǡ Ǒ(){return ǌ.ƶ;}
public bool ŭ(ApckState Ŧ){if(Ŧ==ǌ.ǉ)return true;var B=ǎ(Ŧ);if(B!=null){var D=ǋ.FirstOrDefault(Ç=>Ç.ǣ.ǉ==ǌ.ǉ||Ç.Ǣ.ǉ==ǌ.ǉ||Ç.Ǣ.
ǉ==Ŧ||Ç.ǣ.ǉ==Ŧ);if(D!=null){if(!(D.ǣ==ǌ&&D.Ǣ==B)){return false;}}var Ǐ=ǌ;ё.ы($"{Ǐ.ǉ} -> {B.ǉ}");ǌ=B;Ǐ.ǈ?.Invoke(ǌ.ǉ);D?.ǡ
?.Invoke();B.ǐ?.Invoke(B.ǉ);return true;}return false;}public Ǌ ǎ(ApckState Ŧ){return Ÿ[Ŧ];}public Ǌ Ǎ(){return ǌ;}Ǌ ǌ;
List<Ǥ>ǋ=new List<Ǥ>();public class Ǌ{public ApckState ǉ;public Action<ApckState>ǈ;public Action<ApckState>ǐ;public Ǡ ƶ;
public Ǌ(ApckState Ŧ,Ǡ Ď,Action<ApckState>Ǧ=null,Action<ApckState>ǥ=null){ƶ=Ď;ǉ=Ŧ;ǈ=Ǧ;ǐ=ǥ;}}public class Ǥ{public Ǌ ǣ;public Ǌ
Ǣ;public Action ǡ;}}class Ǡ{public string ń="Default";public bool ǟ=true;public Func<Vector3D,Vector3D>Ǟ{get;set;}public
Func<Vector3D,Vector3D>ǧ{get;set;}public Func<Vector3D>ǝ{get;set;}public Action<double,double,Ʃ,Ǡ,ї>ǜ{get;set;}public Func<
Vector3D>Ǜ;public bool ǚ=false;public Func<Vector3D,Vector3D>Ǚ=(ų)=>ų;public Func<MatrixD>ǘ;public Func<Vector3D>Ǘ;public bool Þ
;public float?ǖ;public bool Ǖ=false;public bool ǔ=false;public bool Ǔ;public Func<Ň>Ǉ;public static Ǡ ǆ(Vector3D ī,string
Ĺ,Func<Vector3D>ƭ=null){return new Ǡ(){ń=Ĺ,Ǔ=true,Ǟ=Ç=>ī,Ǚ=Ç=>ƭ?.Invoke()??ī};}}class Ƭ{Dictionary<string,IMyTimerBlock>ƫ
=new Dictionary<string,IMyTimerBlock>();List<IMyTimerBlock>Ɠ;public Ƭ(List<IMyTimerBlock>ƫ){Ɠ=ƫ;}public bool ƪ(string Ĺ){
IMyTimerBlock Ď;if(!ƫ.TryGetValue(Ĺ,out Ď)){Ď=Ɠ.FirstOrDefault(D=>D.CustomName.Contains(Ĺ));if(Ď!=null)ƫ.Add(Ĺ,Ď);else return false;}
Ď.GetActionWithName("TriggerNow").Apply(Ď);return true;}}class Ʃ{public enum ƨ{Ƨ=0,Ʀ,ƥ}public bool Ƥ;ƨ ƣ=ƨ.Ƨ;public void
ū(ƨ Ƣ){if(Ƣ==ƨ.ƥ)Ʈ();else if(Ƣ==ƨ.Ʀ)ƺ(false);else if(Ƣ==ƨ.Ƨ)ƺ();ƣ=Ƣ;}public void ŭ(string Ŭ){ƨ Ƣ;if(Enum.TryParse(Ŭ,out Ƣ
))ū(Ƣ);}void Ʈ(){Ʊ.DampenersOverride=false;}void ƺ(bool ǅ=true){ï.GyroOverride=false;ò().Ę();Ʊ.DampenersOverride=ǅ;}
public Ʃ(IMyRemoteControl ǃ,Ƭ ǂ,IMyIntergridCommunicationSystem Ơ,IMyProgrammableBlock ǁ,IMyGyro ǀ,IMyTerminalBlock ƿ,Func<Ŏ>Ɨ
,ї ƾ,bool ƽ){Ʊ=ǃ;Ư=Ơ;ï=ǀ;î=ƿ;ư=ǂ;Š=ǁ;ò=Ɨ;ě=ƾ;Ƥ=ƽ;}Vector3D Ƽ;public string Ǆ;public Vector3D ƻ{get;private set;}public
Vector3D ƹ{get;private set;}Vector3D Ƹ=Vector3D.Zero;public double Ʒ{get;private set;}public Ǡ ƶ{get;private set;}public
Vector3D Ł{get{return Ʊ.GetShipVelocities().LinearVelocity;}}Vector3D?Ƶ;public Vector3D?ƴ{get{return(Ƶ!=Vector3D.Zero)?Ƶ:null;}}
Vector3D Ƴ{get;set;}public Vector3D Ʋ{get;set;}public IMyRemoteControl Ʊ;public Ƭ ư{get;private set;}
IMyIntergridCommunicationSystem Ư;IMyProgrammableBlock Š;Func<Ŏ>ò;ї ě;int ð;IMyGyro ï;IMyTerminalBlock î;public IMyTerminalBlock í{get{return ï;}}
public Vector3D ì;public Vector3D ë;public Vector3D ê;public Vector3D é;public Vector3D è;public void ç(int æ,Action<string>ñ,
Ǡ å){var ã=æ-ð;ð=æ;if(ã>0)Ʋ=(Ł-Ƴ)*60f/ã;Ƴ=Ł;Ƶ=Ʊ.GetNaturalGravity();ƶ=å;MyPlanetElevation â=new MyPlanetElevation();
double á;Ʊ.TryGetPlanetElevation(â,out á);Vector3D à;Ʊ.TryGetPlanetPosition(out à);Func<Vector3D>ß=null;bool Þ=false;float?Ý=
null;Ň Ü=null;switch(ƣ){case ƨ.Ƨ:return;case ƨ.ƥ:try{var Û=å;if(Û==null){ū(ƨ.Ƨ);return;}if(!Ƥ&&!Û.ǚ)return;var Ú=Vector3D.
TransformNormal(Ʊ.GetShipVelocities().AngularVelocity,MatrixD.Transpose(í.WorldMatrix));Ú=new Vector3D(Math.Abs(Ú.X),Math.Abs(Ú.Y),Math
.Abs(Ú.Z));var Ù=(Ú-Ƹ)/Dt;Ƹ=Ú;ß=Û.Ǜ;var ä=Û.Ǚ;Þ=Û.Þ;Ý=Û.ǖ;if(Û.Ǉ!=null)Ü=Û.Ǉ();if(Û.Ǔ||((Ü!=null)&&Ü.ł.HasValue)){
Vector3D Q;Vector3D?þ=null;if((Ü!=null)&&(Ü.ł.HasValue)){Q=Ü.ł.Value;if(þ.IsValid())þ=Ü.Ł;else ё.ы("Ivalid targetVelocity");}
else Q=Vector3D.Zero;if(Û.ǧ!=null)Q=Û.ǧ(Q);var Ċ=(Û.Ǘ!=null)?Û.Ǘ():í.GetPosition();if((ß!=null)&&(þ.HasValue)&&(þ.Value.
Length()>0)){Vector3D ĉ=Q;Vector3D Ĉ=Ѐ.Ѭ(Ċ,Ł,ĉ,þ.Value,ß(),Û.Ǖ);if((Q-Ĉ).Length()<2500){Q=Ĉ;}ë=Ĉ;}ì=Q;if(Û.Ǟ!=null)é=Û.Ǟ(Q);
else é=Q;double ć=(Q-Ċ).Length();double Ć=(é-Ċ).Length();if(DbgIgc!=0)Ǆ=$"origD: {ć:f1}\nshiftD: {Ć:f1}";Û.ǜ?.Invoke(ć,Ć,
this,Û,ě);ï.GyroOverride=true;è=Q;if(ä!=null)è=ä(è);if((Variables.Get<bool>("hold-thrust-on-rotation")&&(Ƽ.Length()>1))||Ϛ.ϕ
.Ϩ("suppress-transition-control")){ё.ѓ($"prev cv: {Ƽ.Length():f2} HOLD");ý(í.WorldMatrix.Translation,í.WorldMatrix.
Translation,false,null,null,false);}else{ё.ѓ($"prev cv: {Ƽ.Length():f2} OK");ý(Ċ,é,Þ,þ,Ý,Û.ǔ);}var ą=(Û.ǘ!=null)?Û.ǘ():í.
WorldMatrix;if(!Ƥ&&(ê!=í.WorldMatrix.Translation))è=ê;Vector3D Ą=Vector3D.Zero;var õ=è-í.WorldMatrix.Translation;if(õ!=Vector3D.
Zero){var ă=Vector3D.Normalize(õ);var Ă=MatrixD.CreateFromDir(ă);Vector3D ā=Vector3D.Zero;var Ā=Û.ǝ?.Invoke()??Vector3D.Zero
;Ą=Ѐ.Р(ă,ą,í.WorldMatrix,Ā,ref ā);ā.Z=0;ƹ=ā;ƻ=ƹ-Ƽ;Ƽ=ƹ;Ʒ=Vector3D.Dot(ă,ą.Forward);}if(!Ϛ.ϕ.Ϩ("suppress-gyro-control"))Ѐ.Į
(ï,Ą,ƻ,Ƹ);}else{ï.GyroOverride=false;if(Ϛ.ϕ.Ϩ("damp-when-idle"))ý(í.WorldMatrix.Translation,í.WorldMatrix.Translation,
false,null,0,false);else ý(í.WorldMatrix.Translation,í.WorldMatrix.Translation,false,null,null,false);}}catch(Exception ex){î
.CustomName+="HC Exception! See remcon cdata or PB screen";var Î=Ʊ;var ÿ=
$"HC EPIC FAIL\nNTV:{Ü?.ń}\nBehavior:{ƶ.ń}\n{ex}";Î.CustomData+=ÿ;ё.ы(ÿ);ū(ƨ.Ƨ);throw ex;}finally{ё.ϝ();}break;}}void ý(Vector3D ü,Vector3D û,bool Þ,Vector3D?ú,float?Ý,
bool ù){ê=û;if(ƣ!=ƨ.ƥ)return;var ø=û;var ö=ï.WorldMatrix;ö.Translation=ü;var õ=û-ö.Translation;var ô=MatrixD.Transpose(ö);
var ó=Vector3D.TransformNormal(Ł,ô);var Ö=ó;if(!Ƥ&&(õ!=Vector3D.Zero)){ò().Ī().Ĥ(1f*Math.Max(0.2f,Ʒ));if(Ł!=Vector3D.Zero)ê
=Vector3D.Normalize(Vector3D.Reflect(Ł,õ))+ü+Vector3D.Normalize(õ)*Ł.Length()*0.5f;return;}float º=Ʊ.CalculateShipMass().
PhysicalMass;BoundingBoxD Í=ò().Ė(º);if(Í.Volume==0)return;Vector3D ª=Vector3D.Zero;if(ƴ!=null){ª=Vector3D.TransformNormal(ƴ.Value,ô
);Í+=-ª;}Vector3D w=Vector3D.Zero;Vector3D Z=Vector3D.Zero;Vector3D Y=new Vector3D();if(õ.Length()>double.Epsilon){
Vector3D X=Vector3D.TransformNormal(õ,ô);RayD W=new RayD(-X*(MaxAccelInProximity?1000:1),Vector3D.Normalize(X));RayD V=new RayD(
X*(MaxBrakeInProximity?1000:1),Vector3D.Normalize(-X));var U=V.Intersects(Í);var A=W.Intersects(Í);if(!U.HasValue||!A.
HasValue)throw new InvalidOperationException("Not enough thrust to compensate for gravity");var S=V.Position+(Vector3D.Normalize
(V.Direction)*U.Value);var Q=W.Position+(Vector3D.Normalize(W.Direction)*A.Value);var P=S.Length();Vector3D O=Vector3D.
Reject(ó,Vector3D.Normalize(X));if(ú.HasValue){var N=Vector3D.TransformNormal(ú.Value,ô);Ö=ó-N;O=Vector3D.Reject(Ö,Vector3D.
Normalize(X));}else{Ö-=O;}var M=Vector3D.Dot(Ö,Vector3D.Normalize(X));bool L=M>0;bool K=true;var J=Math.Pow(Math.Max(0,M),2)/(2*P
*StoppingPowerQuotient);var I=õ.Length()-J;if(DbgIgc!=0){Ǆ+=$"\nSTP: {J:f2}\nRelSP: {M:f2}";}if(L){if(J>õ.Length())K=
false;else if(MoreRejectDampening)O/=Dt;}if(ù||K){if(Ý.HasValue&&(Vector3D.Dot(Vector3D.Normalize(õ),Ł)>=Ý)){Y=S;Y*=(M-Ý.
Value)/P;}else Y=Q;}else Y=S;if(K){var H=Vector3D.Dot(Vector3D.Normalize(õ),Ł);if(H>MAX_SP-0.001){Y=Vector3D.Zero;}}Z=Y;w=O;
if(O.IsValid())Y+=O;}else if(Ý.HasValue&&(Ý==0)){Y+=ó/(MoreRejectDampening?Dt:1);}if(ƴ!=null){Y+=ª;}Y-=ʇ.ʅ(í.WorldMatrix)*
1000;if(Y!=Vector3D.Zero){ê=Vector3D.TransformNormal(Y,ö)+ü;if(DbgIgc!=0){var F=new List<MyTuple<Vector3D,Vector3D,Vector4>>
();var D=Color.SeaGreen;D.A=40;F.Add(new MyTuple<Vector3D,Vector3D,Vector4>(ü,ê,D));var B=new MyTuple<string,Vector2,
Vector3D,Vector3D,float,string>("Circle",Vector2.One*4,ê,Vector3D.Zero,1f,Y.Length().ToString("f2"));Ư.SendUnicastMessage(DbgIgc
,"draw-projection",B);D=Color.Blue;D.A=40;F.Add(new MyTuple<Vector3D,Vector3D,Vector4>(ü,Vector3D.TransformNormal(w,ö)+ü,
D));D=Color.Red;D.A=40;F.Add(new MyTuple<Vector3D,Vector3D,Vector4>(ü,Vector3D.TransformNormal(Z,ö)+ü,D));var µ=new RayD(
Y*1000,Vector3D.Normalize(-Y));var A=µ.Intersects(Í);if(A.HasValue){var À=µ.Position+(Vector3D.Normalize(µ.Direction)*A.
Value);var Ã=Vector3D.TransformNormal(À,ö)+ü;var Ò=new MyTuple<string,Vector2,Vector3D,Vector3D,float,string>("Circle",
Vector2.One*4,Ã,Vector3D.Zero,1f,À.Length().ToString("f2"));Ư.SendUnicastMessage(DbgIgc,"draw-projection",Ò);}var Ô=new RayD(-Y
*1000,Vector3D.Normalize(Y));var Ó=Ô.Intersects(Í);if(Ó.HasValue){var À=Ô.Position+(Vector3D.Normalize(Ô.Direction)*Ó.
Value);var Ã=Vector3D.TransformNormal(À,ö)+ü;var Ò=new MyTuple<string,Vector2,Vector3D,Vector3D,float,string>("Circle",
Vector2.One*4,Ã,Vector3D.Zero,1f,À.Length().ToString("f2"));Ư.SendUnicastMessage(DbgIgc,"draw-projection",Ò);}Ư.
SendUnicastMessage(DbgIgc,"draw-lines",F.ToImmutableArray());}}Y.Y*=-1;ò().Į(Y,º);}public Vector3D Ñ(float Ð){return í.GetPosition()+í.
WorldMatrix.Forward*Ð;}}Ň Ï(string Ê){Ň Î;if(Å.TryGetValue(Ê,out Î))return Î;throw new InvalidOperationException("No TV named "+Ê);
}void Õ(string Ê,Ň Ì){if(!Å.ContainsKey(Ê))Å.Add(Ê,Ì);else Å[Ê]=Ì;Ⱦ.ȼ++;}void Ë(string Ê,MyTuple<MyTuple<string,long,long
,byte,byte>,Vector3D,Vector3D,MatrixD,BoundingBoxD>É){Å[Ê].Ś(É,Ϣ);Ⱦ.ȼ++;}void È(){foreach(var Ç in Å.Values.Where(Æ=>Æ.ł.
HasValue)){ё.ѓ(Ç.ń+((Ç.ł.Value==Vector3D.Zero)?" Zero!":" OK"));Ç.Ķ(Ϣ);}}Dictionary<string,Ň>Å=new Dictionary<string,Ň>();struct
Ä{public Vector3D?Ã;public Vector3D?Â;public MatrixD?Ø;public BoundingBoxD?Á;public MyDetectedEntityType?ċ;}class Ň{
public long Ņ;int Ĳ;public string ń;public long Ń;public Vector3D?ł{get;private set;}public Vector3D?Ł;public Vector3D?ŀ;
public MatrixD?Ŀ;public BoundingBoxD?ľ;public int?Ľ=60;public MyDetectedEntityType?ļ{get;set;}public delegate void ņ();public
event ņ Ļ;public Ň(int Ĳ,string Ĺ){this.Ĳ=Ĳ;ń=Ĺ;}public void ĸ(Vector3D Ã,long ķ){ł=Ã;Ņ=ķ;}public void Ķ(int ĵ){if((Ņ!=0)&&Ľ.
HasValue&&(ĵ-Ņ>Ľ.Value))Ő();}public void Ĵ(int ĳ,int Ĳ){if((Ł.HasValue)&&(Ł.Value.Length()>double.Epsilon)&&(ĳ-Ņ)>0){ł+=Ł*(ĳ-Ņ)*
Ĳ/60;Ⱦ.г++;}}public enum ĺ:byte{ň=1,œ=2,ş=4}bool ŝ(ĺ Ŝ,ĺ ś){return(Ŝ&ś)==ś;}public void Ś(MyTuple<MyTuple<string,long,
long,byte,byte>,Vector3D,Vector3D,MatrixD,BoundingBoxD>ŕ,int Ŕ){var ř=ŕ.Item1;Ń=ř.Item2;ļ=(MyDetectedEntityType)ř.Item4;ĺ Ř=
(ĺ)ř.Item5;ĸ(ŕ.Item2,Ŕ);if(ŝ(Ř,ĺ.ň)){var ŗ=ŕ.Item3;if(!Ł.HasValue)Ł=ŗ;ŀ=(ŗ-Ł.Value)*60/Ĳ;Ł=ŗ;}if(ŝ(Ř,ĺ.œ))Ŀ=ŕ.Item4;if(ŝ(
Ř,ĺ.ş))ľ=ŕ.Item5;Ⱦ.ȼ++;}public static Ň Ŗ(MyTuple<MyTuple<string,long,long,byte,byte>,Vector3D,Vector3D,MatrixD,
BoundingBoxD>ŕ,Func<string[],Ä>Ş,int Ŕ){var B=new Ň(1,ŕ.Item1.Item1);B.Ś(ŕ,Ŕ);return B;}public MyTuple<MyTuple<string,long,long,byte
,byte>,Vector3D,Vector3D,MatrixD,BoundingBoxD>Œ(){var ő=0|(Ł.HasValue?1:0)|(Ŀ.HasValue?2:0)|(ľ.HasValue?4:0);var Ç=new
MyTuple<MyTuple<string,long,long,byte,byte>,Vector3D,Vector3D,MatrixD,BoundingBoxD>(new MyTuple<string,long,long,byte,byte>(ń,Ń
,DateTime.Now.Ticks,(byte)MyDetectedEntityType.LargeGrid,(byte)ő),ł.Value,Ł??Vector3D.Zero,Ŀ??MatrixD.Identity,ľ??new
BoundingBoxD());return Ç;}public void Ő(){ł=null;Ł=null;Ŀ=null;ľ=null;var ŏ=Ļ;if(ŏ!=null)Ļ();Ⱦ.Ȼ++;}}class Ŏ{List<ʊ>ō;List<ʊ>Ō;List<
ʊ>ŋ;List<ʊ>Ŋ;List<ʊ>ŉ;List<ʊ>ı;List<ʊ>İ;public double[]Č=new double[6];bool ę;public void Ę(){if(!ę){Ō.ForEach(ė=>ė.ʈ());
ŋ.ForEach(ė=>ė.ʈ());Ŋ.ForEach(ė=>ė.ʈ());ŉ.ForEach(ė=>ė.ʈ());ı.ForEach(ė=>ė.ʈ());İ.ForEach(ė=>ė.ʈ());ę=true;}}public
BoundingBoxD Ė(float º){Vector3D ĕ=new Vector3D(-Č[5],-Č[3],-Č[1])/º;Vector3D Ě=new Vector3D(Č[4],Č[2],Č[0])/º;return new
BoundingBoxD(ĕ,Ě);}public void Ĕ(){Č[0]=Ī().ġ();Č[1]=ĩ().ġ();Č[2]=Ĩ().ġ();Č[3]=ħ().ġ();Č[4]=ĥ().ġ();Č[5]=Ħ().ġ();}public Ŏ(
IMyTerminalBlock ē,List<IMyTerminalBlock>Ē){MatrixD đ=ē.WorldMatrix;Func<Vector3D,List<ʊ>>Đ=ď=>{var Î=Ē.Where(Ď=>Ď is IMyThrust&&ď==Ď.
WorldMatrix.Forward).Select(Ç=>Ç as IMyThrust).ToList();return Î.Select(B=>new ʌ(B)).Cast<ʊ>().ToList();};Ō=Đ(đ.Backward);ŋ=Đ(đ.
Forward);Ŋ=Đ(đ.Down);ŉ=Đ(đ.Up);ı=Đ(đ.Left);İ=Đ(đ.Right);var č=Ē.Where(Ď=>Ď is IMyArtificialMassBlock).Cast<
IMyArtificialMassBlock>().ToList();var Ĝ=Ē.Where(Ď=>Ď is IMyGravityGenerator).Cast<IMyGravityGenerator>().ToList();Func<Vector3D,bool,List<ʊ>>
į=(ď,ĭ)=>{var Ĭ=Ĝ.Where(Ď=>ď==Ď.WorldMatrix.Up);return Ĭ.Select(ī=>new Ğ(ī,č,ĭ)).Cast<ʊ>().ToList();};Ō.AddRange(į(đ.
Forward,true));ŋ.AddRange(į(đ.Forward,false));Ō.AddRange(į(đ.Backward,false));ŋ.AddRange(į(đ.Backward,true));Ŋ.AddRange(į(đ.Up,
true));ŉ.AddRange(į(đ.Up,false));Ŋ.AddRange(į(đ.Down,false));ŉ.AddRange(į(đ.Down,true));ı.AddRange(į(đ.Right,true));İ.
AddRange(į(đ.Right,false));ı.AddRange(į(đ.Left,false));İ.AddRange(į(đ.Left,true));Ĕ();}public Ŏ Ī(){ō=Ō;return this;}public Ŏ ĩ(
){ō=ŋ;return this;}public Ŏ Ĩ(){ō=Ŋ;return this;}public Ŏ ħ(){ō=ŉ;return this;}public Ŏ Ħ(){ō=ı;return this;}public Ŏ ĥ()
{ō=İ;return this;}public void Į(Vector3D Æ,float º){ę=false;Func<ʊ,bool>Ģ=ė=>!(ė is Ğ);ĩ().Ĥ(-Æ.Z/Č[1]*º);Ī().Ĥ(Æ.Z/Č[0]*
º);ħ().Ĥ(-Æ.Y/Č[3]*º);Ĩ().Ĥ(Æ.Y/Č[2]*º);Ħ().Ĥ(-Æ.X/Č[5]*º);ĥ().Ĥ(Æ.X/Č[4]*º);}public bool Ĥ(double ģ,Func<ʊ,bool>Ģ=null){
if(ō!=null){ģ=Math.Min(1,Math.Abs(ģ))*Math.Sign(ģ);foreach(var ğ in Ģ==null?ō:ō.Where(Ģ)){ğ.Ĥ(ģ);}}ō=null;return true;}
public float ġ(){float Ġ=0;if(ō!=null){foreach(var ğ in ō){Ġ+=ğ.ʉ();}}ō=null;return Ġ;}}class Ğ:ʊ{IMyGravityGenerator Ĭ;List<
IMyArtificialMassBlock>Ǩ;bool ɷ;public Ğ(IMyGravityGenerator Ĭ,List<IMyArtificialMassBlock>Ǩ,bool ɷ){this.Ĭ=Ĭ;this.Ǩ=Ǩ;this.ɷ=ɷ;}public void Ĥ
(double ʋ){if(ʋ>=0)Ĭ.GravityAcceleration=(float)(ɷ?-ʋ:ʋ)*G;}public void ʈ(){Ĭ.GravityAcceleration=0;}public float ʉ(){
return Ǩ.Count*50000*G;}}class ʌ:ʊ{IMyThrust B;public ʌ(IMyThrust B){this.B=B;}public void Ĥ(double ʋ){if(ʋ<=0)B.
ThrustOverride=0.00000001f;else B.ThrustOverride=(float)ʋ*B.MaxThrust;}public void ʈ(){B.ThrustOverride=0;B.Enabled=true;}public float
ʉ(){return B.MaxEffectiveThrust;}}interface ʊ{void Ĥ(double ʋ);float ʉ();void ʈ();}static class ʇ{public static List<
IMyShipController>Ƙ;public static void ʆ(List<IMyShipController>D){if(Ƙ==null)Ƙ=D;}public static Vector3 ʅ(MatrixD ʄ){Vector3 ȯ=new
Vector3();if(Ϛ.ϕ.Ϩ("ignore-user-thruster"))return ȯ;var D=Ƙ.Where(Ç=>Ç.IsUnderControl).FirstOrDefault();if(D!=null&&(D.
MoveIndicator!=Vector3.Zero))return Vector3D.TransformNormal(D.MoveIndicator,ʄ*MatrixD.Transpose(D.WorldMatrix));return ȯ;}}class ʃ{
public string ń;public Vector3D?ʍ;public Func<Vector3D>ʒ;double?ʘ;public int?ʗ;public ApckState ʖ=ApckState.CwpTask;public Ǡ ƶ
;public Action ʕ;int ʔ;public ApckState ʓ;public ʃ(string Ĺ,Ǡ å,int?ʑ=null){ƶ=å;ń=Ĺ;ʗ=ʑ;}public ʃ(string Ĺ,ApckState Ŧ,
int?ʑ=null){ʖ=Ŧ;ń=Ĺ;ʗ=ʑ;}public void ʆ(Ʃ Ɗ,int ĳ){if(ʔ==0)ʔ=ĳ;Ɗ.ư.ƪ(ń+".OnStart");}public static ʃ ʐ(string Ĺ,Vector3D ī,Ǡ
å){var B=new ʃ(Ĺ,å);B.ʘ=0.5;B.ʍ=ī;return B;}public static ʃ ʏ(string Ĺ,Func<Vector3D>ʎ,Ǡ å){var B=new ʃ(Ĺ,å);B.ʘ=0.5;B.ʒ=
ʎ;return B;}public bool ɮ(int ĳ,Ʃ Ɗ){if(ʗ.HasValue&&(ĳ-ʔ>ʗ)){return true;}if(ʘ.HasValue){Vector3D ī;var Ż=ƶ.Ǘ?.Invoke()??
Ɗ.í.GetPosition();if(ʒ!=null)ī=ʒ();else ī=ʍ.Value;if((Ż-ī).Length()<ʘ)return true;}return false;}}ʃ ɵ;void ť(string[]ɴ){ʀ
();var ɳ=ј;var Ŷ=ɳ.Ɗ;var ɲ=Ŷ.í.GetPosition();var ɱ=ɴ[2].Split(',').ToDictionary(Ū=>Ū.Split('=')[0],Ū=>Ū.Split('=')[1]);
var å=new Ǡ(){ń="Deserialized Behavior",Ǔ=true,ǟ=false};ɵ=new ʃ("twp",å);float ŉ=1;var ɰ=ɴ.Take(6).Skip(1).ToArray();var Ã=
new Vector3D(double.Parse(ɰ[2]),double.Parse(ɰ[3]),double.Parse(ɰ[4]));Func<Vector3D,Vector3D>ɯ=ī=>Ã;ɵ.ʍ=Ã;Vector3D?ƀ=null;
if(ɱ.ContainsKey("AimNormal")){var Æ=ɱ["AimNormal"].Split(';');ƀ=new Vector3D(double.Parse(Æ[0]),double.Parse(Æ[1]),double
.Parse(Æ[2]));}if(ɱ.ContainsKey("UpNormal")){var Æ=ɱ["UpNormal"].Split(';');var Ā=Vector3D.Normalize(new Vector3D(double.
Parse(Æ[0]),double.Parse(Æ[1]),double.Parse(Æ[2])));å.ǝ=()=>Ā;}if(ɱ.ContainsKey("Name"))ɵ.ń=ɱ["Name"];if(ɱ.ContainsKey(
"FlyThrough"))å.ǔ=true;if(ɱ.ContainsKey("SpeedLimit"))å.ǖ=float.Parse(ɱ["SpeedLimit"]);if(ɱ.ContainsKey("TriggerDistance"))ŉ=float.
Parse(ɱ["TriggerDistance"]);if(ɱ.ContainsKey("PosDirectionOverride")&&(ɱ["PosDirectionOverride"]=="Forward")){if(ƀ.HasValue){
ɯ=ī=>ɲ+ƀ.Value*((Ŷ.í.GetPosition()-ɲ).Length()+5);}else ɯ=ī=>Ŷ.Ñ(50000);}if(ɴ.Length>6){å.ǜ=(Ų,ɽ,Ɗ,Û,ě)=>{if(ɽ<ŉ){ʀ();γ.ӧ
.ϩ(ɴ[7],ɴ.Skip(6).ToArray());}};}if(ɱ.ContainsKey("Ng")){Func<MatrixD>ď=()=>Ŷ.í.WorldMatrix;if(ɱ["Ng"]=="Down")å.ǘ=()=>
MatrixD.CreateFromDir(Ŷ.í.WorldMatrix.Down,Ŷ.í.WorldMatrix.Forward);if(ɳ.Ů()&&!ɱ.ContainsKey("IgG")){å.Ǚ=ī=>ɳ.ů.Value;å.Ǟ=ī=>
Vector3D.Normalize(ɯ(ī)-ɳ.ů.Value)*(ɲ-ɳ.ů.Value).Length()+ɳ.ů.Value;}else{if(ƀ.HasValue){å.Ǚ=ī=>Ŷ.í.GetPosition()+ƀ.Value*1000;}
else å.Ǚ=ī=>Ŷ.í.GetPosition()+(å.ǘ??ď)().Forward*1000;}}if(ɱ.ContainsKey("TransformChannel")){Func<Vector3D,Vector3D>ʁ=ī=>
Vector3D.Transform(Ã,Ï(ɱ["TransformChannel"]).Ŀ.Value);å.ǧ=ʁ;ɵ.ʒ=()=>Vector3D.Transform(Ã,Ï(ɱ["TransformChannel"]).Ŀ.Value);å.Ǖ=
true;å.Ǉ=()=>Ï(ɱ["TransformChannel"]);å.Ǜ=()=>Ŷ.Ł;å.Ǟ=null;}else å.Ǟ=ɯ;ɵ.ʖ=ApckState.CwpTask;ɳ.ũ(ɵ.ʖ,å);ɳ.ž(ɵ);}void ʀ(){if(
ɵ!=null){if(ј.ŵ()==ɵ)ј.ż();ɵ=null;}}ʂ ɿ;class ʂ{List<IMySensorBlock>ɾ=new List<IMySensorBlock>();List<IMyTextPanel>ɼ=new
List<IMyTextPanel>();IMyTextPanel[,]ɻ;Ν ŉ;public ʂ(IMyBlockGroup ƕ,Ν Ų){ƕ.GetBlocksOfType(ɾ);ƕ.GetBlocksOfType(ɼ);ɾ.ForEach(
Ç=>Ç.DetectPlayers=true);ŉ=Ų;List<IMyTextPanel>ɺ=new List<IMyTextPanel>();var ɹ=ɼ.First();ʺ(ɹ,ref ɺ);var ɸ=ɺ.OrderBy(ī=>
Vector3D.Distance(ɹ.GetPosition(),ī.GetPosition())).Last();ё.ы($"GPS:root:{Ѐ.Ͽ(ɹ.GetPosition())}:");ё.ы(
$"GPS:farthest:{Ѐ.Ͽ(ɸ.GetPosition())}:");Matrix ɶ;ɹ.Orientation.GetMatrix(out ɶ);Matrix ʙ=Matrix.Transpose(ɶ);var ʯ=Vector3.TransformNormal(ɸ.Position-ɹ.
Position,ref ɶ);ɻ=new IMyTextPanel[Math.Abs((int)ʯ.Y)+1,Math.Abs((int)ʯ.X)+1];for(int Ç=0;Ç<=ʯ.X;Ç++){for(int ˤ=0;ˤ<=ʯ.Y;ˤ++){
var ˣ=ɹ.Position+Vector3.TransformNormal(new Vector3(Ç,ˤ,0),ref ʙ);ё.ы("Checking at "+ˣ);var ˢ=ɹ.CubeGrid.GetCubeBlock((
Vector3I)ˣ);if(ˢ!=null&&(ˢ.FatBlock is IMyTextPanel)){ё.ы($"Added at {ˣ}");ɻ[Math.Abs(ˤ),Math.Abs(Ç)]=ˢ.FatBlock as IMyTextPanel
;ˎ.Add(ˢ.FatBlock as IMyTextPanel,new List<MySprite>());}}}ˡ();}void ˡ(){foreach(var Ū in ɻ){if(Ū!=null){var ʫ=Ū as
IMyTextSurface;ʫ.ContentType=ContentType.SCRIPT;ʫ.Script="";ʫ.ScriptBackgroundColor=Color.Transparent;using(var ɓ=ʫ.DrawFrame()){ɓ.Add
(new MySprite());}}}}List<MyDetectedEntityInfo>ˠ=new List<MyDetectedEntityInfo>();public void Ť(){if(ɾ.Any()&&ɼ.Any()){
foreach(var ˑ in ɾ){ˑ.DetectedEntities(ˠ);foreach(var ː in ˠ){if(ː.Type==MyDetectedEntityType.CharacterHuman){var ʪ=ː.Position+
ː.Orientation.Up*0.75f+ː.Orientation.Forward*0.1f;var ȯ=ː.Orientation;ȯ.Translation=ʪ;ˍ(ȯ);continue;}}}}}List<MySprite>ˏ=
new List<MySprite>();Dictionary<IMyTextPanel,List<MySprite>>ˎ=new Dictionary<IMyTextPanel,List<MySprite>>();void ˍ(MatrixD
ˌ){ˏ.Clear();var ˋ=ɻ[0,0];Vector2 ˊ=Vector2.Zero;foreach(var ˉ in ˎ.Values){ˉ.Clear();}foreach(var ˈ in ŉ.Μ){if(ˈ.Ζ!=null
){Vector2 Î;var ˇ=ˮ(ˈ.Ζ.Ɉ.Translation,ˌ.Translation,out Î);if(ˇ!=null){ˎ[ˇ].Add(new MySprite(SpriteType.TEXTURE,
"CircleHollow",Î,size:new Vector2(40f,40f),color:Color.Goldenrod));if(ŉ.ϒ!=null){Vector2 ˆ;if(ˇ==ˮ(ŉ.ϒ.λ,ˌ.Translation,out ˆ)){
MySprite ˀ;ʜ(Î,ˆ,Color.DarkBlue,1f,out ˀ);ˎ[ˇ].Add(ˀ);}}}}}if(ŉ.ϒ!=null)foreach(var ɯ in ŉ.ϒ.χ){Vector2 Î;var ī=ŉ.ϒ.λ+ŉ.ϒ.ϊ*ɯ.Χ.
X+ŉ.ϒ.ω*ɯ.Χ.Y;var ˇ=ˮ(ī,ˌ.Translation,out Î);if(ˇ!=null){ˎ[ˇ].Add(new MySprite(SpriteType.TEXTURE,"Circle",Î,size:new
Vector2(10f,10f),color:Color.DarkSlateBlue));}}var ͱ=ˮ(ˌ.Translation+ˌ.Forward*1000,ˌ.Translation,out ˊ);if(ͱ!=null)ˎ[ͱ].Add(
new MySprite(SpriteType.TEXTURE,"CircleHollow",ˊ,size:new Vector2(40f,40f),color:Color.Red));string Ͱ="";Ͱ+=ˊ.ToString();ˡ(
);foreach(var ˉ in ˎ){using(var ɓ=ˉ.Key.DrawFrame()){ɓ.AddRange(ˉ.Value);ɓ.Add(MySprite.CreateText($"{Ͱ}","Debug",Color.
White));}var ī=ˉ.Key;ī.Script="";ī.ScriptBackgroundColor=Color.Transparent;ī.ContentType=ContentType.TEXT_AND_IMAGE;ī.
ContentType=ContentType.SCRIPT;}}IMyTextPanel ˮ(Vector3D ʬ,Vector3D ʪ,out Vector2 ȯ){var ˋ=ɻ[0,0];var Ã=ʬ;var ʨ=ʪ;var ʧ=ˋ.
WorldMatrix;bool ʮ=ˋ.CubeGrid.GridSizeEnum==MyCubeSize.Large;var ʦ=Vector2.One*ˋ.TextureSize.X/((ʮ?2.5f:0.5f)*0.87f);var ʤ=ʧ.
Translation+ʧ.Forward*(ʮ?2.45f:0.49f)/2f;var ʣ=new PlaneD(ʤ,ʧ.Forward);var ʢ=new RayD(Ã,Vector3D.Normalize(ʨ-Ã));var ʡ=ʢ.Intersects
(ʣ);if(ʡ.HasValue&&(Vector3D.Dot(ʢ.Direction,-ʣ.Normal)>0)){float ʠ=ˋ.TextureSize.X/2f;float ʟ=ˋ.TextureSize.Y/2f;var ʞ=ʢ
.Position+Vector3D.Normalize(ʢ.Direction)*ʡ.Value;var ˬ=ˋ.CubeGrid.WorldToGridInteger(ʞ);Matrix ɶ;ˋ.Orientation.GetMatrix
(out ɶ);var ʯ=Vector3.TransformNormal(ˬ-ˋ.Position,ref ɶ);if(ʯ.Y>=0&&ʯ.Y<ɻ.GetLength(0)&&ʯ.X>=0&&ʯ.X<ɻ.GetLength(1)){var
ˁ=ɻ[(int)ʯ.Y,(int)ʯ.X];if(ˁ!=null){var ʚ=ˁ.WorldMatrix;var ʝ=Vector3D.TransformNormal(ʞ-ʚ.Translation,MatrixD.Transpose(ʚ
));Vector2 D=new Vector2((float)ʝ.X,(float)ʝ.Y);D*=ʦ;ȯ=new Vector2(ʠ+D.X,ʟ-D.Y);return ˁ;}}}ȯ=Vector2.Zero;return null;}
bool ʭ(Vector3D ʬ,IMyTextPanel ʫ,Vector3D ʪ,out Vector2 ȯ,bool ʩ=false){var Ã=ʬ;var ʨ=ʪ;var ʧ=ʫ.WorldMatrix;bool ʮ=ʫ.
CubeGrid.GridSizeEnum==MyCubeSize.Large;var ʦ=Vector2.One*ʫ.TextureSize.X/((ʮ?2.5f:0.5f)*0.87f);var ʤ=ʧ.Translation+ʧ.Forward*(ʮ
?2.45f:0.49f)/2f;var ʣ=new PlaneD(ʤ,ʧ.Forward);var ʢ=new RayD(Ã,Vector3D.Normalize(ʨ-Ã));var ʡ=ʢ.Intersects(ʣ);if(ʡ.
HasValue&&(Vector3D.Dot(ʢ.Direction,-ʣ.Normal)>0)){float ʠ=ʫ.TextureSize.X/2f;float ʟ=ʫ.TextureSize.Y/2f;var ʞ=ʢ.Position+
Vector3D.Normalize(ʢ.Direction)*ʡ.Value;if(ʩ||(ʞ-ʤ).Length()<(ʮ?1.25f:0.25f)*1.41){var ʝ=Vector3D.TransformNormal(ʞ-ʧ.
Translation,MatrixD.Transpose(ʧ));Vector2 D=new Vector2((float)ʝ.X,(float)ʝ.Y);D*=ʦ;ȯ=new Vector2(ʠ+D.X,ʟ-D.Y);return true;}}ȯ=
Vector2.Zero;return false;}void ʜ(Vector2 ʛ,Vector2 ʥ,Color ʰ,float ʷ,out MySprite ˀ){var ʿ=ʛ;var ʾ=ʥ;var ʽ=(ʾ-ʿ);var ʼ=new
Vector2(0,1);float ʻ=(float)(Math.Atan2(ʼ.Y,ʼ.X)-Math.Atan2(ʽ.Y,ʽ.X));ˀ=new MySprite(SpriteType.TEXTURE,"SquareSimple",size:new
Vector2(ʷ,ʽ.Length()),color:ʰ);ˀ.Position=ʿ+ʽ/2;ˀ.RotationOrScale=-ʻ;}void ʺ<Ƃ>(Ƃ ɹ,ref List<Ƃ>Ġ)where Ƃ:class,IMyTerminalBlock
{if(!Ġ.Contains(ɹ))Ġ.Add(ɹ);var ʹ=ʸ<Ƃ>(ɹ);foreach(var ƀ in ʹ){if(!Ġ.Contains(ƀ)&&(ƀ is Ƃ)){Ġ.Add(ƀ);ʺ<Ƃ>(ƀ,ref Ġ);}}}
Vector3I[]ʹ={new Vector3I(1,0,0),new Vector3I(-1,0,0),new Vector3I(0,1,0),new Vector3I(0,-1,0),new Vector3I(0,0,1),new Vector3I(
0,0,-1)};IEnumerable<Ƃ>ʸ<Ƃ>(IMyCubeBlock Ď)where Ƃ:class,IMyTerminalBlock{foreach(var ʶ in ʹ){var D=Ď.CubeGrid.
GetCubeBlock(Ď.Position+ʶ);if(D!=null)yield return D.FatBlock as Ƃ;}}}ʴ ʵ;class ʴ{List<IMyShipConnector>ʳ;Dictionary<
IMyShipConnector,Vector3D>ʲ=new Dictionary<IMyShipConnector,Vector3D>();public ʴ(List<IMyShipConnector>ʱ,PersistentState ƙ,
IMyGridTerminalSystem ơ){ʳ=ʱ;ʳ.ForEach(Ç=>ʲ.Add(Ç,Ç.GetPosition()));}public void Ț(List<IMyTerminalBlock>Ď){foreach(var Ç in Ď){var ș=Ç.
CustomName.Split('/')[1];var Ǹ=ș.ToCharArray();var Ș=new ǻ();Ș.Ǹ=Ǹ;Ș.Ƿ=Ç.Position;Ǽ.Add(Ș);}}void ȗ(ǻ ƀ){var D=string.Concat(ƀ.Ǹ);
ё.ы("checkin "+D);foreach(var Ȗ in Ǽ.Where(Ç=>Ç.Ǻ==null&&Ç.ǹ.Count==0&&(Ç!=ƀ)&&Ç.Ǹ.Any(B=>D.Contains(B)))){ƀ.ǹ.Add(Ȗ);Ȗ.Ǻ
=ƀ;ȗ(Ȗ);}}public void Ť(IMyIntergridCommunicationSystem A,int B){ё.ѓ("Navmesh: "+Ǽ.Count);var F=new List<MyTuple<Vector3D
,Vector3D,Vector4>>();foreach(var ƀ in Ǽ.Where(Ç=>Ç.Ǻ!=null)){var ƕ=ʳ.First().CubeGrid;F.Add(new MyTuple<Vector3D,
Vector3D,Vector4>(ƕ.GridIntegerToWorld(ƀ.Ƿ),ƕ.GridIntegerToWorld(ƀ.Ǻ.Ƿ),Color.SeaGreen.ToVector4()));}A.SendUnicastMessage(
DbgIgc,"draw-lines",F.ToImmutableArray());foreach(var Ū in Ȟ)ё.ѓ(Ū+" awaits docking");foreach(var Ū in ȝ)ё.ѓ(Ū+" awaits dep");
if(Ȟ.Any()){var ȕ=ʳ.FirstOrDefault(Ų=>(string.IsNullOrEmpty(Ų.CustomData)||(Ų.CustomData==Ȟ.Peek().ToString()))&&(Ų.Status
==MyShipConnectorStatus.Unconnected));if(ȕ!=null){var Ȕ=Ȟ.Dequeue();ȕ.CustomData=Ȕ.ToString();var ĭ=MatrixD.Transpose(ȕ.
WorldMatrix);var ė=Ȝ(ȟ[Ȕ]).Reverse().Select(Ç=>Vector3D.TransformNormal(Ç-ȕ.GetPosition(),ĭ)).ToImmutableArray();ё.ы(
$"Sent {ė.Length}-node approach path");A.SendUnicastMessage(Ȕ,"apck.docking.approach",ė);}}if(ȝ.Any()){foreach(var Ū in ȝ){ё.ѓ(Ū+" awaits departure");}var Î=
ȝ.Peek();var ȥ=ʳ.FirstOrDefault(Ų=>Ų.CustomData==Î.ToString());if(ȥ!=null){ȝ.Dequeue();var ĭ=MatrixD.Transpose(ȥ.
WorldMatrix);var ė=Ȝ(ȟ[Î]).Select(Ç=>Vector3D.TransformNormal(Ç-ȥ.GetPosition(),ĭ)).ToImmutableArray();ё.ы(
$"Sent {ė.Length}-node departure path");A.SendUnicastMessage(Î,"apck.depart.approach",ė);}}foreach(var Ų in ʳ.Where(Ų=>!string.IsNullOrEmpty(Ų.CustomData))){
long Ȕ;if(long.TryParse(Ų.CustomData,out Ȕ)){ё.ѓ($"Channeling DV to {Ȕ}");var Ç=new Ň(1,"docking");var Ȥ=Ų.WorldMatrix;Ç.ĸ(Ȥ
.Translation+Ȥ.Forward*(IsLargeGrid?1.25:0.5),B);if(ʲ[Ų]!=Vector3D.Zero)Ç.Ł=(Ų.GetPosition()-ʲ[Ų])/Dt;ʲ[Ų]=Ų.GetPosition(
);Ç.Ŀ=Ȥ;var ȣ=Ç.Œ();A.SendUnicastMessage(Ȕ,"apck.ntv.update",ȣ);}}}public void Ȣ(string Ȕ){ʳ.First(Ç=>Ç.CustomData==Ȕ).
CustomData="";}public void ȡ(long Ȕ,Vector3D Ų,bool Ƞ=false){if(Ƞ){if(!ȝ.Contains(Ȕ))ȝ.Enqueue(Ȕ);}else{if(!Ȟ.Contains(Ȕ))Ȟ.
Enqueue(Ȕ);}ȟ[Ȕ]=Ų;}Dictionary<long,Vector3D>ȟ=new Dictionary<long,Vector3D>();Queue<long>Ȟ=new Queue<long>();Queue<long>ȝ=new
Queue<long>();public IEnumerable<Vector3D>Ȝ(Vector3D ț){var ƕ=ʳ.First().CubeGrid;var ƀ=Ǽ.Where(Ç=>Ç.ǹ.Count==0).OrderBy(Ç=>(ƕ
.GridIntegerToWorld(Ç.Ƿ)-ț).LengthSquared()).FirstOrDefault();if(ƀ!=null){var D=ƀ;do{yield return ƕ.GridIntegerToWorld(D.
Ƿ);D=D.Ǻ;}while(D!=null);}}public Vector3D Ȋ(){return ʳ.First().WorldMatrix.Forward;}public List<IMyShipConnector>ǽ(){
return ʳ;}public List<ǻ>Ǽ=new List<ǻ>();public class ǻ{public ǻ Ǻ;public List<ǻ>ǹ=new List<ǻ>();public char[]Ǹ;public Vector3I
Ƿ;}}ǵ Ƕ;class ǵ{Vector2 Ǵ;List<ȷ>ǳ=new List<ȷ>();Ν ǲ;StateWrapper Ǳ;Vector2 ǰ;public ǵ(IMyTextSurface ī,Ν ǯ,StateWrapper
Ǯ){ǲ=ǯ;Ǳ=Ǯ;ǰ=ī.TextureSize;float ǭ=0.18f;Vector2 Ǭ=new Vector2(85,40);float ǫ=-0.967f;var Ǫ=Ȏ(ī,Ǭ,new Vector2(ǫ+ǭ,0.85f),
"Recall",Color.Black);Ǫ.Ȯ=ǩ=>{ǯ.ώ();};Ȃ(Ǫ,"Finish work (broadcast command:force-finish)");ǳ.Add(Ǫ);var Ǿ=Ȏ(ī,Ǭ,new Vector2(ǫ+ǭ*2
,0.85f),"Resume",Color.Black);Ǿ.Ȯ=ǩ=>{ǯ.σ();};Ȃ(Ǿ,"Resume work (broadcast 'miners.resume' message)");ǳ.Add(Ǿ);var ǿ=Ȏ(ī,Ǭ
,new Vector2(ǫ+ǭ*3,0.85f),"Clear state",Color.Black);ǿ.Ȯ=ǩ=>{Ǯ?.ClearPersistentState();};Ȃ(ǿ,"Clear Dispatcher state");ǳ.
Add(ǿ);var ȑ=Ȏ(ī,Ǭ,new Vector2(ǫ+ǭ*4,0.85f),"Clear log",Color.Black);ȑ.Ȯ=ǩ=>{ё.ъ();};ǳ.Add(ȑ);var Ȑ=Ȏ(ī,Ǭ,new Vector2(ǫ+ǭ*5
,0.85f),"Purge locks",Color.Black);Ȑ.Ȯ=ǩ=>{ǯ.ύ();};Ȃ(Ȑ,"Clear lock ownership. Last resort in case of deadlock");ǳ.Add(Ȑ);
var ȏ=Ȏ(ī,Ǭ,new Vector2(ǫ+ǭ*6,0.85f),"EMRG HALT",Color.Black);ȏ.Ȯ=ǩ=>{ǯ.ϑ();};Ȃ(ȏ,
"Halt all activity, restore overrides, release control, clear states");ǳ.Add(ȏ);ɤ=new MySprite(SpriteType.TEXT,"",new Vector2(ǰ.X/1.2f,ǰ.Y*0.9f),null,Color.White,"Debug",TextAlignment.
CENTER,0.5f);ɣ=new MySprite(SpriteType.TEXT,"",Ǫ.ȶ-Vector2.UnitY*17,null,Color.White,"Debug",TextAlignment.LEFT,0.5f);ɬ=new
MySprite(SpriteType.TEXT,"No active task",new Vector2(ǰ.X/1.2f,ǰ.Y/20f),null,Color.White,"Debug",TextAlignment.CENTER,0.5f);}ȷ Ȏ
(IMyTextSurface ī,Vector2 Ǭ,Vector2 ȍ,string Ȍ,Color?Ȓ=null){var ȋ=ī.TextureSize;var ȉ=new MySprite(SpriteType.TEXTURE,
"SquareSimple",new Vector2(0,0),Ǭ,Color.CornflowerBlue);var Ȉ=Vector2.Zero;if(Ǭ.Y>1)Ȉ.Y=-ī.MeasureStringInPixels(new StringBuilder(Ȍ),
"Debug",0.5f).Y/Ǭ.Y;var ȇ=new MySprite(SpriteType.TEXT,Ȍ,Ȉ,Vector2.One,Color.White,"Debug",TextAlignment.CENTER,0.5f);var Ȇ=new
List<MySprite>(){ȉ,ȇ};var ȅ=new ȷ(Ȇ,Ǭ,ȍ,ȋ);if(Ȓ!=null){ȅ.ȱ=()=>{ȅ.Ⱥ(ȃ=>{var Ȅ=ȃ;Ȅ.Color=Ȓ;Ȅ.Size=Ǭ*1.05f;return ȃ.Type==
SpriteType.TEXTURE?Ȅ:ȃ;});};ȅ.ȹ=()=>{ȅ.Ⱥ(ȃ=>ȃ.Type==SpriteType.TEXTURE?ȉ:ȃ);};}return ȅ;}void Ȃ(ȷ ȁ,string Ȁ){ȁ.ȱ+=()=>ɣ.Data=Ȁ;ȁ.
ȹ+=()=>ɣ.Data="";}bool ȓ;public void Ť(IMyTextPanel Ȧ,IMyShipController ɜ){bool ɚ=true;Vector2 Î=Vector2.Zero;bool ə=
false;if(ɜ.IsUnderControl&&Ϛ.ϕ.Ϩ("cc")){Î=ɜ.RotationIndicator;var ɘ=ɜ.RollIndicator;var ɗ=(ɘ>0);if(!ɗ&&ȓ)ə=true;ȓ=ɗ;}if(Î.
LengthSquared()>0||ə){ɚ=true;Ǵ.X+=Î.Y;Ǵ.Y+=Î.X;Ǵ=Vector2.Clamp(Ǵ,-Ȧ.TextureSize/2,Ȧ.TextureSize/2);}var ɖ=Ǵ+Ȧ.TextureSize/2;if(ɚ){
using(var ɓ=Ȧ.DrawFrame()){ɔ(ɓ);foreach(var ȁ in ǳ.Where(Ç=>Ç.Ȭ).Union(ɦ)){if(ȁ.Ȩ(ɖ)){if(ə)ȁ.Ȯ?.Invoke(ɖ);}}foreach(var ȁ in
ǳ.Where(Ç=>Ç.Ȭ).Union(ɦ)){ɓ.AddRange(ȁ.ɍ());}ɓ.Add(ɤ);ɓ.Add(ɣ);ɓ.Add(ɬ);ɕ(ɓ);var ɛ=new MySprite(SpriteType.TEXTURE,
"Triangle",ɖ,new Vector2(7f,10f),Color.White);ɛ.RotationOrScale=6f;ɓ.Add(ɛ);}if(Î.LengthSquared()>0){Ȧ.ContentType=ContentType.
TEXT_AND_IMAGE;Ȧ.ContentType=ContentType.SCRIPT;}}}void ɕ(MySpriteDrawFrame ɓ){var F=new Vector2(ǰ.X/1.2f,ǰ.Y/2f);foreach(var ɒ in ǲ.Μ
){var Ã=ɒ.Ζ.Ɉ.Translation;var ţ=ǲ.ϒ;if(ţ!=null){var ɑ=Vector3D.Transform(Ã,ɢ);float ɐ=3.5f;var ɏ=F+new Vector2((float)ɑ.Y
,(float)ɑ.X)*ɐ;var Ǭ=Vector2.One*ɐ*ţ.ϋ*2;var ȉ=new MySprite(SpriteType.TEXTURE,"AH_BoreSight",ɏ+new Vector2(0,5),Ǭ*0.8f,ɒ
.Ζ.ɇ);ȉ.RotationOrScale=(float)Math.PI/2f;var Ɏ=new MySprite(SpriteType.TEXTURE,
"Textures\\FactionLogo\\Miners\\MinerIcon_3.dds",ɏ,Ǭ*1.2f,Color.Black);ɓ.Add(Ɏ);ɓ.Add(ȉ);}}}void ɔ(MySpriteDrawFrame ɓ){bool ɡ=false;int ɭ=0,ɫ=30;foreach(var ɪ in ǲ.Μ){
if(!ɪ.Ζ.Ʌ.IsDefault){int ɩ=0,ɨ=100,ǭ=75;if(!ɡ){foreach(var ɧ in ɪ.Ζ.Ʌ){ɓ.Add(new MySprite(SpriteType.TEXTURE,
"SquareSimple",new Vector2(ɨ+ɩ,ɫ),new Vector2(ǭ-5,40),Color.Black));ɓ.Add(new MySprite(SpriteType.TEXT,ɧ.Item1,new Vector2(ɨ+ɩ,ɫ-16),
null,Color.White,"Debug",TextAlignment.CENTER,0.5f));ɩ+=ǭ;}ɡ=true;ɭ+=40;}ɩ=0;foreach(var ɧ in ɪ.Ζ.Ʌ){ɓ.Add(new MySprite(
SpriteType.TEXT,ɧ.Item2,new Vector2(ɨ+ɩ,ɫ+ɭ),null,ɪ.Ζ.ɇ,"Debug",TextAlignment.CENTER,0.5f));ɩ+=ǭ;}ɭ+=40;}}}List<ȷ>ɦ=new List<ȷ>();
public Action<int>ɥ;MySprite ɤ;MySprite ɣ;MySprite ɬ;MatrixD ɢ;internal void ɠ(Ν.ό ɟ){ɢ=MatrixD.Invert(MatrixD.CreateWorld(ɟ.λ
,ɟ.κ,ɟ.ϊ));ɦ=new List<ȷ>();Vector2 ɞ=new Vector2(ǰ.X/1.2f,ǰ.Y/2f);float ɐ=3.5f;Vector2 Ǭ=Vector2.One*ɐ*ɟ.ϋ*1.6f;foreach(
var B in ɟ.χ){var Ã=ɞ+B.Χ*ɐ;Color ɝ=Color.White;if(B.ƨ==ShaftState.Planned)ɝ=Color.CornflowerBlue;else if(B.ƨ==ShaftState.
Complete)ɝ=Color.Darken(Color.CornflowerBlue,0.4f);else if(B.ƨ==ShaftState.InProgress)ɝ=Color.Lighten(Color.CornflowerBlue,0.2f)
;else if(B.ƨ==ShaftState.Cancelled)ɝ=Color.DarkSlateGray;var ȉ=new MySprite(SpriteType.TEXTURE,"Circle",new Vector2(0,0),
Ǭ,ɝ);var Ȇ=new List<MySprite>(){ȉ};var ȅ=new ȷ(Ȇ,Ǭ,Ã,ǰ);var Ȓ=Color.Red;ȅ.Ȱ=ī=>ɤ.Data=$"id: {B.Ɇ}, {B.ƨ}";ȅ.ȱ=()=>{ȅ.Ⱥ(ȃ
=>{var Ȅ=ȃ;Ȅ.Color=Ȓ;Ȅ.Size=Ǭ*1.05f;return ȃ.Type==SpriteType.TEXTURE?Ȅ:ȃ;});};ȅ.ȹ=()=>{ȅ.Ⱥ(ȃ=>ȃ.Type==SpriteType.TEXTURE?
ȉ:ȃ);ɤ.Data="Hover over shaft for more info,\n tap E to cancel it";};ȅ.Ȯ=Ç=>ɥ?.Invoke(B.Ɇ);ɦ.Add(ȅ);}}public void ȸ(Ν Ų){
if(Ų?.ϒ!=null)ɬ.Data=$"Kind: SpiralLayout\nShafts: {Ų.ϒ.χ.Count}\nRadius: {Ų.ϒ.ϋ:f2}\n"+$"Group: {Ų.ϒ.ψ}";}class ȷ{public
Vector2 ȶ,ȵ,ȴ;public List<MySprite>ȳ;public Vector2 Ȳ;public Action ȱ{get;set;}public Action ȹ{get;set;}public Action<Vector2>Ȱ
{get;set;}public Action<Vector2>Ȯ{get;set;}public bool ȭ{get;set;}public bool Ȭ=true;Vector2 ȫ;public ȷ(List<MySprite>Ȇ,
Vector2 Ȫ,Vector2 ȍ,Vector2 ȩ){ȳ=Ȇ;if(Math.Abs(ȍ.X)>1)ȍ.X=ȍ.X/(ȩ.X*0.5f)-1;if(Math.Abs(ȍ.Y)>1)ȍ.Y=1-ȍ.Y/(ȩ.Y*0.5f);ȫ=ȩ;Ȳ=new
Vector2(Ȫ.X>1?Ȫ.X:Ȫ.X*ȫ.X,Ȫ.Y>1?Ȫ.Y:Ȫ.Y*ȫ.Y);ȴ=ȩ/2f*(Vector2.One+ȍ);ȶ=ȴ-Ȳ/2f;ȵ=ȴ+Ȳ/2f;}public bool Ȩ(Vector2 ȧ){bool ȯ=(ȧ.X>ȶ.X
)&&(ȧ.X<ȵ.X)&&(ȧ.Y>ȶ.Y)&&(ȧ.Y<ȵ.Y);if(ȯ){if(!ȭ){ȱ?.Invoke();}ȭ=true;Ȱ?.Invoke(ȧ);}else{if(ȭ){ȹ?.Invoke();}ȭ=false;}return
ȯ;}public void Ⱥ(Func<MySprite,MySprite>ſ){for(int ƀ=0;ƀ<ȳ.Count;ƀ++){ȳ[ƀ]=ſ(ȳ[ƀ]);}}public IEnumerable<MySprite>ɍ(){
foreach(var Ç in ȳ){var Ɍ=Ȳ;var ɋ=Ç;ɋ.Position=ȴ+Ȳ/2f*Ç.Position;var Ɋ=Ç.Size.Value;ɋ.Size=new Vector2(Ɋ.X>1?Ɋ.X:Ɋ.X*Ɍ.X,Ɋ.Y>1?
Ɋ.Y:Ɋ.Y*Ɍ.Y);yield return ɋ;}}}}class ɉ{public MatrixD Ɉ;public Color ɇ;public long Ɇ;public ImmutableArray<MyTuple<
string,string>>Ʌ;public void Ʉ(MyTuple<long,MatrixD,Vector4,ImmutableArray<MyTuple<string,string>>>É){Ɇ=É.Item1;Ɉ=É.Item2;ɇ=É.
Item3;Ʌ=É.Item4;}public MyTuple<long,MatrixD,Vector4,ImmutableArray<MyTuple<string,string>>>Ƀ(){var É=new MyTuple<long,
MatrixD,Vector4,ImmutableArray<MyTuple<string,string>>>();É.Item1=Ɇ;É.Item2=Ɉ;É.Item3=ɇ.ToVector4();É.Item4=Ʌ;return É;}}List<
MyTuple<string,Vector3D,ImmutableArray<string>>>ɂ=new List<MyTuple<string,Vector3D,ImmutableArray<string>>>();void Ɂ(string Ɩ,
Vector3D ī,params string[]Ū){ɂ.Add(new MyTuple<string,Vector3D,ImmutableArray<string>>(Ɩ,ī,Ū.ToImmutableArray()));}void ɀ(long ȿ
){IGC.SendUnicastMessage(ȿ,"hud.apck.proj",ɂ.ToImmutableArray());ɂ.Clear();}static Ƚ Ⱦ;struct Ƚ{public int ȼ;public int г
;public int Ȼ;}