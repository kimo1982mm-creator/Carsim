using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class GameBootstrap : MonoBehaviour {
 Drive car; GameObject carVisual; Camera cam; Text info; int selected=0; float wheel; bool gas,brake; bool park;
 string[] names={"McLaren P1 (prototype)","Hennessey Venom GT (prototype)","Chevrolet New Optra (prototype)"};
 Color[] colors={new Color(1f,.35f,.02f),Color.red,Color.white};
 Font font;
 void Start(){font=Resources.GetBuiltinResource<Font>("Arial.ttf"); BuildWorld();BuildUI(); Select(0); InstallNativeButtons();}
 GameObject Cube(string name,Vector3 pos,Vector3 size,Color color){var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=name;o.transform.position=pos;o.transform.localScale=size;o.GetComponent<Renderer>().material.color=color;return o;}
 void BuildWorld(){
  RenderSettings.ambientLight=new Color(.75f,.75f,.75f); var light=new GameObject("Sun").AddComponent<Light>();light.type=LightType.Directional;light.intensity=1;light.transform.rotation=Quaternion.Euler(45,-30,0);
  Cube("Ground",new Vector3(0,-.2f,0),new Vector3(500,.2f,500),new Color(.35f,.48f,.3f));
  for(int i=-2;i<=2;i++){Cube("Road Z",new Vector3(i*55,-.07f,0),new Vector3(16,.12f,500),Color.gray);Cube("Road X",new Vector3(0,-.06f,i*55),new Vector3(500,.12f,16),Color.gray);}
  for(int x=-4;x<=4;x++)for(int z=-4;z<=4;z++){if(x%2==0||z%2==0)continue;float h=12+Mathf.Abs((x*17+z*11)%18);Cube("Building",new Vector3(x*27.5f,h/2,z*27.5f),new Vector3(15,h,15),new Color(.65f,.63f,.56f));}
  var player=new GameObject("PlayerCar");player.transform.position=new Vector3(0,1,0);var cc=player.AddComponent<CharacterController>();cc.height=1.8f;cc.radius=1.1f;cc.center=new Vector3(0,.8f,0);car=player.AddComponent<Drive>();
  carVisual= new GameObject("Body");carVisual.transform.SetParent(player.transform,false);
  cam=new GameObject("FollowCamera").AddComponent<Camera>();cam.tag="MainCamera";cam.fieldOfView=65;
 }
 void Select(int index){selected=(index+3)%3;foreach(Transform t in carVisual.transform)Destroy(t.gameObject);float len=selected==2?4.6f:4.3f;string[] models={"McLarenP1","VenomGT","NewOptra"}; var asset=Resources.Load<GameObject>(models[selected]); GameObject body=asset!=null?(GameObject)Instantiate(asset):Cube("FallbackBody",Vector3.zero,new Vector3(1.9f,.7f,len),colors[selected]);body.name="CarShell";body.transform.SetParent(carVisual.transform,false);body.transform.localPosition=Vector3.zero; foreach(Renderer rr in body.GetComponentsInChildren<Renderer>())rr.material.color=colors[selected];var top=Cube("Roof",Vector3.zero,new Vector3(1.5f,.55f,1.9f),new Color(.12f,.16f,.2f));top.transform.SetParent(carVisual.transform,false);top.transform.localPosition=new Vector3(0,1.25f,-.2f);for(int s=-1;s<=1;s+=2)for(int f=-1;f<=1;f+=2){var w=GameObject.CreatePrimitive(PrimitiveType.Cylinder);w.name="Wheel";w.transform.SetParent(carVisual.transform,false);w.transform.localPosition=new Vector3(s*1f,.42f,f*1.3f);w.transform.localRotation=Quaternion.Euler(0,0,90);w.transform.localScale=new Vector3(.42f,.16f,.42f);w.GetComponent<Renderer>().material.color=Color.black;}}
 void LateUpdate(){if(!car)return;car.gas=gas?1:0;car.brake=brake?1:0;car.steer=wheel;car.handbrake=park;Vector3 desired=car.transform.TransformPoint(new Vector3(0,5,-10));cam.transform.position=Vector3.Lerp(cam.transform.position,desired,Time.deltaTime*6);cam.transform.LookAt(car.transform.position+Vector3.up);if(info)info.text=names[selected]+"  |  "+Mathf.RoundToInt(Mathf.Abs(car.speed)*3.6f)+" km/h";}

 void InstallNativeButtons(){
 #if UNITY_ANDROID && !UNITY_EDITOR
  try { using(var cls=new AndroidJavaClass("com.carshift.legacy.LegacyControls"))
        using(var unity=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        using(var activity=unity.GetStatic<AndroidJavaObject>("currentActivity")) cls.CallStatic("install",activity);
  } catch(System.Exception e){Debug.LogWarning("Native Java buttons unavailable, using Unity UI: "+e.Message);}
 #endif
 }
 public void OnNativeButton(string message){
  string[] parts=message.Split(':');if(parts.Length!=2)return;bool down=parts[1]=="1";
  switch(parts[0]){case "GAS":gas=down;break;case "BRAKE":brake=down;break;
  case "PARK":if(down)park=!park;break;case "CAR":if(down)Select(selected+1);break;}
 }
 Canvas canvas;
 Text TextUI(string text,Vector2 anchor,Vector2 pos,Vector2 size,int fontSize){var o=new GameObject(text);o.transform.SetParent(canvas.transform,false);var r=o.AddComponent<RectTransform>();r.anchorMin=r.anchorMax=anchor;r.sizeDelta=size;r.anchoredPosition=pos;var t=o.AddComponent<Text>();t.font=font;t.text=text;t.fontSize=fontSize;t.color=Color.white;t.alignment=TextAnchor.MiddleCenter;return t;}
 Button ButtonUI(string label,Vector2 anchor,Vector2 pos,Vector2 size,UnityEngine.Events.UnityAction click){var t=TextUI(label,anchor,pos,size,22);var img=t.gameObject.AddComponent<Image>();img.color=new Color(.1f,.15f,.2f,.75f);var b=t.gameObject.AddComponent<Button>();b.targetGraphic=img;b.onClick.AddListener(click);return b;}
 void Hold(Button b,System.Action<bool> cb){var trigger=b.gameObject.AddComponent<EventTrigger>();foreach(EventTriggerType type in new[]{EventTriggerType.PointerDown,EventTriggerType.PointerUp,EventTriggerType.PointerExit}){var entry=new EventTrigger.Entry();entry.eventID=type;bool down=type==EventTriggerType.PointerDown;entry.callback.AddListener((data)=>cb(down));trigger.triggers.Add(entry);}}
 void BuildUI(){var ev=new GameObject("EventSystem");ev.AddComponent<EventSystem>();ev.AddComponent<StandaloneInputModule>();var go=new GameObject("Canvas");canvas=go.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;var scaler=go.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(960,540);go.AddComponent<GraphicRaycaster>();info=TextUI("",new Vector2(.5f,1),new Vector2(0,-35),new Vector2(650,60),21);
 var b=ButtonUI("GAS",new Vector2(1,0),new Vector2(-85,105),new Vector2(130,90),()=>{});Hold(b,v=>gas=v);
 b=ButtonUI("BRAKE",new Vector2(1,0),new Vector2(-225,70),new Vector2(130,90),()=>{});Hold(b,v=>brake=v);
 ButtonUI("CAR",new Vector2(1,1),new Vector2(-80,-40),new Vector2(125,65),()=>Select(selected+1));ButtonUI("P",new Vector2(1,1),new Vector2(-210,-40),new Vector2(90,65),()=>park=!park);
 var t=TextUI("STEERING",new Vector2(0,0),new Vector2(145,200),new Vector2(220,35),18);
 var steering=ButtonUI("O",new Vector2(0,0),new Vector2(145,105),new Vector2(200,160),()=>{});steering.GetComponentInChildren<Text>().fontSize=90;
 var steerControl=steering.gameObject.AddComponent<SteeringTouch>();steerControl.onValue=v=>wheel=v;
 }
}
