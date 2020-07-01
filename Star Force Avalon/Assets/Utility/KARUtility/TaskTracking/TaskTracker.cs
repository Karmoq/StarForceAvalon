#if UNITY_EDITOR
using UnityEditor;
public class TaskTracker : EditorWindow
{
	#region Singleton
	private static TaskTracker _singleton;
	public static TaskTracker singleton
	{
		get
		{
			if (_singleton == null) _singleton = GetWindow<TaskTracker>();
			return _singleton;
		}
	}
	#endregion

	[MenuItem("Tools/TaskTracker")]
	public static void Open()
	{
		singleton.Show();
	}
	private void OnGUI()
	{

	}
}
#endif