package com.carshift.legacy;
import android.app.Activity;
import android.view.Gravity;
import android.view.MotionEvent;
import android.view.View;
import android.widget.Button;
import android.widget.FrameLayout;
import android.widget.LinearLayout;
import com.unity3d.player.UnityPlayer;
public final class LegacyControls {
 private static FrameLayout overlay;
 private static void send(String action) { UnityPlayer.UnitySendMessage("GameBootstrap", "OnNativeButton", action); }
 public static void install(final Activity activity) {
  activity.runOnUiThread(new Runnable(){public void run(){
   if(overlay!=null)return;
   overlay=new FrameLayout(activity);
   LinearLayout buttons=new LinearLayout(activity);
   buttons.setOrientation(LinearLayout.VERTICAL);
   add(activity,buttons,"GAS");add(activity,buttons,"BRAKE");add(activity,buttons,"PARK");add(activity,buttons,"CAR");
   FrameLayout.LayoutParams p=new FrameLayout.LayoutParams(-2,-2,Gravity.RIGHT|Gravity.BOTTOM);
   overlay.addView(buttons,p);
   activity.addContentView(overlay,new android.view.ViewGroup.LayoutParams(-1,-1));
  }});
 }
 private static void add(Activity activity,LinearLayout parent,final String name){
  Button b=new Button(activity);b.setText(name);
  b.setOnTouchListener(new View.OnTouchListener(){public boolean onTouch(View v,MotionEvent event){
   int a=event.getActionMasked();if(a==MotionEvent.ACTION_DOWN){send(name+":1");return true;}
   if(a==MotionEvent.ACTION_UP||a==MotionEvent.ACTION_CANCEL){send(name+":0");return true;}
   return true;
  }});parent.addView(b);
 }
}